#!/usr/bin/env python3
"""Compila el código del juego contra las librerías reales de Unity, sin abrir el editor.

Sirve para encontrar errores de compilación en una máquina que no tiene Unity activado.
NO ejecuta el juego ni reemplaza la prueba dentro de Unity.

Uso:
    comprobar_codigo.py --unity <carpeta Editor/Data de Unity> [--trabajo <carpeta temporal>]

Compila dos veces: como en el editor y como en el celular (sin nada de UnityEditor).
"""
import argparse
import json
import re
import subprocess
import sys
import tarfile
from pathlib import Path

PROYECTO = Path(__file__).resolve().parent.parent
PAQUETES = ["com.unity.ugui", "com.unity.inputsystem"]
# Avisos que Unity también apaga por defecto.
SIN_AVISOS = "0169,0649,0282,1701,1702"


def version_en_partes(texto):
    return tuple(int(n) for n in re.findall(r"\d+", texto)[:3])


def cumple(version, expresion):
    """Evalúa los rangos de versionDefines: '1.0', '[1.0,2.0)'."""
    if not version:
        return False
    v = version_en_partes(version)
    e = expresion.strip()
    if not e or e[0] not in "[(":
        return not e or v >= version_en_partes(e)
    minimo, _, maximo = e[1:-1].partition(",")
    if not maximo and "," not in e:
        return v == version_en_partes(minimo)
    ok = True
    if minimo.strip():
        m = version_en_partes(minimo)
        ok &= v >= m if e[0] == "[" else v > m
    if maximo.strip():
        m = version_en_partes(maximo)
        ok &= v <= m if e[-1] == "]" else v < m
    return ok


class Compilador:
    def __init__(self, unity, trabajo, editor):
        self.unity = unity
        self.editor = editor
        self.salida = trabajo / ("editor" if editor else "celular")
        self.salida.mkdir(parents=True, exist_ok=True)
        self.version = self.leer_version()
        self.versiones = {"Unity": self.version}
        self.asmdefs = {}
        self.hechos = {}
        self.fallas = 0
        self.buscar_compilador()
        for nombre in PAQUETES:
            self.sumar_paquete(nombre, trabajo)
        for modulo in (unity / "Resources/PackageManager/BuiltInPackages").glob("com.unity.modules.*/package.json"):
            datos = json.loads(modulo.read_text(encoding="utf-8-sig"))
            self.versiones[datos["name"]] = datos["version"]
        self.indexar(PROYECTO / "Assets", propio=True)

    def leer_version(self):
        for parte in self.unity.parts:
            if re.fullmatch(r"\d+\.\d+\.\d+[abfp]\d+", parte):
                return parte
        return (PROYECTO / "ProjectSettings/ProjectVersion.txt").read_text().split()[1]

    def buscar_compilador(self):
        csc = next(iter(sorted(self.unity.glob("DotNetSdkRoslyn/csc.dll"))
                        + sorted(self.unity.glob("DotNetSdk/sdk/*/Roslyn/bincore/csc.dll"))), None)
        dotnet = next((p for p in (self.unity / "NetCoreRuntime/dotnet", self.unity / "DotNetSdk/dotnet") if p.exists()), None)
        if not csc or not dotnet:
            sys.exit(f"No encuentro el compilador de C# dentro de {self.unity}")
        self.csc = [str(dotnet), str(csc)]

    def sumar_paquete(self, nombre, trabajo):
        gestor = self.unity / "Resources/PackageManager"
        carpeta = gestor / "BuiltInPackages" / nombre
        if not carpeta.exists():
            comprimidos = sorted((gestor / "Editor").glob(f"{nombre}-*.tgz"))
            if not comprimidos:
                sys.exit(f"Esta versión de Unity no trae el paquete {nombre}")
            destino = trabajo / "paquetes" / comprimidos[-1].stem
            if not destino.exists():
                with tarfile.open(comprimidos[-1]) as t:
                    t.extractall(destino, filter="data")
            carpeta = destino / "package"
        self.versiones[nombre] = json.loads((carpeta / "package.json").read_text(encoding="utf-8-sig"))["version"]
        self.indexar(carpeta, propio=False)

    def indexar(self, raiz, propio):
        for ruta in raiz.rglob("*.asmdef"):
            if any(p.endswith("~") for p in ruta.parts):
                continue
            datos = json.loads(ruta.read_text(encoding="utf-8-sig"))
            self.asmdefs[datos["name"]] = (ruta, datos, propio)

    def simbolos(self, datos):
        mayor, menor, parche = version_en_partes(self.version)
        lista = ["ENABLE_INPUT_SYSTEM", "UNITY_INCLUDE_TESTS", f"UNITY_{mayor}", f"UNITY_{mayor}_{menor}",
                 f"UNITY_{mayor}_{menor}_{parche}", "CSHARP_7_3_OR_NEWER", "NET_STANDARD", "NET_STANDARD_2_0",
                 "NET_STANDARD_2_1", "NETSTANDARD", "NETSTANDARD2_1", "ENABLE_MONO", "UNITY_ASSERTIONS"]
        for a, menores in ((2017, 4), (2018, 4), (2019, 4), (2020, 3), (2021, 3), (2022, 3), (2023, 3)):
            lista += [f"UNITY_{a}_{m}_OR_NEWER" for m in range(1, menores + 1)]
        lista += [f"UNITY_{mayor}_{m}_OR_NEWER" for m in range(0, menor + 1)] + ["UNITY_5_3_OR_NEWER"]
        lista += ["DEBUG", "TRACE", "UNITY_EDITOR", "UNITY_EDITOR_64", "UNITY_EDITOR_WIN", "UNITY_STANDALONE_WIN", "UNITY_STANDALONE"] \
            if self.editor else ["UNITY_ANDROID"]
        for regla in datos.get("versionDefines", []):
            if cumple(self.versiones.get(regla["name"]), regla["expression"]):
                lista.append(regla["define"])
        return lista

    def referencias_base(self, solo_editor):
        if solo_editor:
            api = self.unity / "UnityReferenceAssemblies/unity-4.8-api"
            dlls = [d for d in api.glob("*.dll")] + [d for d in (api / "Facades").glob("*.dll")]
        else:
            api = self.unity / "NetStandard"
            dlls = list((api / "ref/2.1.0").glob("*.dll")) + list((api / "compat").rglob("*.dll")) \
                + list((api / "Extensions/2.0.0").glob("*.dll"))
        motor = self.unity / "Managed/UnityEngine"
        for d in motor.glob("*.dll"):
            if self.editor or not d.name.startswith("UnityEditor"):
                dlls.append(d)
        unicos = {}
        for d in dlls:
            unicos.setdefault(d.name.lower(), d)
        return list(unicos.values())

    def compilar(self, nombre):
        if nombre in self.hechos:
            return self.hechos[nombre]
        self.hechos[nombre] = None
        if nombre not in self.asmdefs:
            return None
        ruta, datos, propio = self.asmdefs[nombre]
        solo_editor = datos.get("includePlatforms") == ["Editor"]
        if solo_editor and not self.editor:
            return None
        referencias = []
        for ref in datos.get("references", []):
            dll = self.compilar(ref)
            if dll:
                referencias.append(dll)
            elif propio and not ref.endswith("TestRunner"):
                print(f"  FALLA  {nombre}: no se pudo usar la referencia '{ref}'")
                self.fallas += 1
                return None
        # Unity suma la interfaz (y su parte de editor) a los ensamblados aunque no la pidan.
        if not propio and nombre not in ("UnityEngine.UI", "UnityEditor.UI"):
            referencias += [d for d in map(self.compilar, ("UnityEngine.UI", "UnityEditor.UI")) if d]
        base = self.referencias_base(solo_editor)
        if datos.get("noEngineReferences"):
            base = [d for d in base if not d.name.startswith("Unity")]
        for dll in datos.get("precompiledReferences", []):
            hallado = next((self.unity / "Resources/PackageManager/BuiltInPackages").rglob(dll), None)
            if hallado:
                referencias.append(hallado)

        otros = [r.parent for n, (r, _, _) in self.asmdefs.items() if n != nombre and ruta.parent in r.parent.parents]
        fuentes = [f for f in ruta.parent.rglob("*.cs")
                   if not any(o in f.parents for o in otros) and not any(p.endswith("~") for p in f.parts)]
        fuentes = [f for f in fuentes if not self.cae_en_asmref(f, ruta.parent)]
        if not fuentes:
            return None
        destino = self.salida / f"{nombre}.dll"
        opciones = ["-target:library", "-nostdlib", "-langversion:9.0", "-unsafe+", "-deterministic",
                    "-debug-", f"-nowarn:{SIN_AVISOS}", f"-out:{destino}"]
        opciones += ["-define:" + ";".join(self.simbolos(datos))]
        opciones += [f'-r:"{d}"' for d in base + referencias] + [f'"{f}"' for f in fuentes]
        respuestas = self.salida / f"{nombre}.rsp"
        respuestas.write_text("\n".join(opciones), encoding="utf-8")
        r = subprocess.run(self.csc + ["-nologo", "-noconfig", "-utf8output", f"@{respuestas}"], capture_output=True, text=True, encoding="utf-8")
        mensajes = sorted(set(l for l in r.stdout.splitlines() if re.search(r"\b(error|warning) ", l)))
        errores = [m for m in mensajes if " error " in m or m.startswith("error")]
        if r.returncode != 0:
            self.fallas += 1
            print(f"  FALLA  {nombre} ({len(errores)} errores)")
            for m in (errores or [r.stdout, r.stderr])[:25 if propio else 5]:
                print("     ", m.replace(str(PROYECTO) + "/", ""))
            return None
        if propio:
            avisos = [m for m in mensajes if m not in errores]
            print(f"  OK     {nombre} ({len(fuentes)} archivos, {len(avisos)} avisos)")
            for m in avisos[:25]:
                print("     ", m.replace(str(PROYECTO) + "/", ""))
        self.hechos[nombre] = destino
        return destino

    @staticmethod
    def cae_en_asmref(archivo, raiz):
        carpeta = archivo.parent
        while carpeta != raiz:
            if any(carpeta.glob("*.asmref")):
                return True
            carpeta = carpeta.parent
        return False

    def todo(self):
        print(f"Unity {self.version}, compilado {'del editor' if self.editor else 'para celular'}:")
        for nombre in [n for n, (_, _, propio) in self.asmdefs.items() if propio]:
            self.compilar(nombre)
        return self.fallas


def main():
    p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    p.add_argument("--unity", required=True, type=Path)
    p.add_argument("--trabajo", type=Path, default=Path("/tmp/ultima-funcion-compilado"))
    a = p.parse_args()
    unity = a.unity.resolve()
    trabajo = a.trabajo / unity.as_posix().strip("/").replace("/", "_")[-60:]
    fallas = sum(Compilador(unity, trabajo, editor).todo() for editor in (True, False))
    print("Sin errores de compilación." if not fallas else f"Hay {fallas} ensamblados con errores.")
    return 1 if fallas else 0


if __name__ == "__main__":
    sys.exit(main())
