#!/bin/bash
# Baja las librerías del editor de Unity (unos 6 GB en disco) para usar comprobar_codigo.py en una máquina sin Unity.
# Salen de la imagen pública unityci/editor de Docker Hub. No activa ni ejecuta Unity.
#
# Uso: bajar_librerias_unity.sh <versión, por ejemplo 6000.3.31f1> <carpeta de destino fuera del repositorio>
set -euo pipefail

version=${1:?Falta la versión de Unity}
destino=${2:?Falta la carpeta de destino}/$version
imagen=unityci/editor
registro=https://registry-1.docker.io/v2/$imagen
tipos="application/vnd.oci.image.index.v1+json, application/vnd.oci.image.manifest.v1+json, application/vnd.docker.distribution.manifest.v2+json"

token=$(curl -fsS "https://auth.docker.io/token?service=registry.docker.io&scope=repository:$imagen:pull" \
  | python3 -c 'import json,sys; print(json.load(sys.stdin)["token"])')
pedir() { curl -fsSL -H "Authorization: Bearer $token" -H "Accept: $tipos" "$registro/$1"; }

manifiesto=$(pedir "manifests/ubuntu-$version-base-4" | python3 -c '
import json, sys
m = json.load(sys.stdin)
print(next(x["digest"] for x in m["manifests"] if x["platform"]["architecture"] == "amd64"))')
capa=$(pedir "manifests/$manifiesto" | python3 -c '
import json, sys
print(max(json.load(sys.stdin)["layers"], key=lambda c: c["size"])["digest"])')

mkdir -p "$destino"
pedir "blobs/$capa" | tar xz -C "$destino" --no-same-owner --wildcards \
  --exclude='*/PlaybackEngines/*' --exclude='*/Documentation/*' --exclude='*/il2cpp/*' --exclude='*/Tools/*' \
  '*/Editor/Data/*'
echo "Listo: $destino/opt/unity/Editor/Data"
