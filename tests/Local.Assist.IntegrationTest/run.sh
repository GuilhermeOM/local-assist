#!/bin/sh
set -eu

mkdir -p /root/piper-voices /models
fetch() {
    if ! printf '%s  %s\n' "$3" "$2" | sha256sum --check --status; then
        echo "Downloading $2"
        rm -f "$2.part"
        curl --fail --location --retry 3 --output "$2.part" "$1"
        printf '%s  %s\n' "$3" "$2.part" | sha256sum --check
        mv "$2.part" "$2"
    fi
}
voice_url=https://huggingface.co/rhasspy/piper-voices/resolve/v1.0.0/pt/pt_BR/faber/medium
fetch "$voice_url/pt_BR-faber-medium.onnx" /root/piper-voices/pt_BR-faber-medium.onnx 858555e3a064209c57088fe6bd70c4c3dc54d03eaa00c45d5ecaf43a33f95aa7
fetch "$voice_url/pt_BR-faber-medium.onnx.json" /root/piper-voices/pt_BR-faber-medium.onnx.json 7e694de195ae3fc36dd732c445eb04fb49b649854893cb5506b978f0d50a1d6f
fetch https://huggingface.co/ggerganov/whisper.cpp/resolve/fb5ed9369c26eaf08392504d8446da431e0fffb9/ggml-base.bin /models/ggml-base.bin 60ed5bc3dd14eea856493d334349b405782ddcaf0028d4b5df4088345fba2efe

exec dotnet test tests/Local.Assist.IntegrationTest/Local.Assist.IntegrationTest.csproj --no-build --logger 'console;verbosity=normal'
