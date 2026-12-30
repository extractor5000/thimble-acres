#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT_DIR"

echo "==> 1. License & trademark check"
if [[ ! -f LICENSE ]] || ! grep -q "hariel1985" LICENSE; then
  echo "ERROR: LICENSE missing or original copyright removed." >&2
  exit 1
fi
if grep -rn --exclude-dir=.git --exclude-dir=.godot --exclude-dir=bin --exclude-dir=obj -i "simcity" godot/src/ 2>/dev/null; then
  echo "ERROR: Forbidden trademark found in godot/src/." >&2
  exit 1
fi

echo "==> 2. Build & test pure C# Sim, City, and xUnit Tests"
dotnet test godot/tests/ThimbleAcres.Tests.csproj -c Debug --nologo

echo "==> 3. Reference web tests (if npm available)"
if command -v npm >/dev/null 2>&1; then
  npm --prefix reference test
else
  echo "SKIP: npm not found in PATH."
fi

echo "==> All checks passed!"
