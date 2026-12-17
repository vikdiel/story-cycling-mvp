#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
version=$(awk '/^m_EditorVersion:/ {print $2}' ProjectSettings/ProjectVersion.txt)
bin="/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/Resources/Scripting/MonoBleedingEdge/bin"
if [[ -x "$bin/mcs" ]]; then export PATH="$bin:$PATH"; fi
tmp=$(mktemp -d)
trap 'rm -f "$tmp/check.exe"; rmdir "$tmp"' EXIT
mcs -langversion:7.2 -out:"$tmp/check.exe" Assets/StoryCycling/Runtime/TrainerOutput.cs scripts/ci/TrainerChecks.cs
mono "$tmp/check.exe"
