#!/bin/sh
set -eu

cd "$(dirname "$0")"
mkdir -p bin

SOURCES=$(find Domain Application Infrastructure Presentation -type f -name '*.cs' | sort)

mcs -langversion:6 \
    -platform:x86 \
    -target:winexe \
    -win32icon:Assets/Branding/study-organizer-icone.ico \
    -out:bin/StudyOrganizer.exe \
    -r:System.Windows.Forms \
    -r:System.Drawing \
    -r:System.Core \
    -r:System.Data \
    -r:Mono.Data.Sqlite \
    $SOURCES

echo "Compilação concluída: bin/StudyOrganizer.exe"
echo "Para executar no Mono: mono bin/StudyOrganizer.exe"
