#!/usr/bin/env python3
"""Crea los archivos .meta que falten para el código escrito fuera de Unity.

El identificador sale de la ruta, así es siempre el mismo. Nunca modifica un .meta existente.
La carpeta Generado no se toca: esos archivos y sus .meta los crea Unity.
"""
import hashlib
from pathlib import Path

ASSETS = Path(__file__).resolve().parent.parent / "Assets"
RAIZ = ASSETS / "UltimaFuncion"
COMUN = "  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n"
SCRIPT = ("MonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n"
          "  icon: {instanceID: 0}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n")


def contenido(ruta):
    guid = hashlib.md5(("UltimaFuncion:" + ruta.relative_to(ASSETS).as_posix()).encode()).hexdigest()
    cabeza = f"fileFormatVersion: 2\nguid: {guid}\n"
    if ruta.is_dir():
        return cabeza + "folderAsset: yes\nDefaultImporter:\n" + COMUN
    if ruta.suffix == ".cs":
        return cabeza + SCRIPT
    if ruta.suffix == ".asmdef":
        return cabeza + "AssemblyDefinitionImporter:\n" + COMUN
    raise SystemExit(f"No sé crear el .meta de {ruta}")


creados = 0
for ruta in [RAIZ, *sorted(RAIZ.rglob("*"))]:
    meta = ruta.with_name(ruta.name + ".meta")
    if ruta.suffix == ".meta" or meta.exists() or "Generado" in ruta.relative_to(ASSETS).parts:
        continue
    meta.write_text(contenido(ruta), encoding="utf-8", newline="\n")
    creados += 1
print(f"{creados} .meta creados.")
