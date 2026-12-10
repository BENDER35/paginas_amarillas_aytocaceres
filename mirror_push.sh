#!/bin/bash
# Script para empujar a ambos reposoritorios (GitHub y GitLab)
# Uso: ./mirror_push.sh

set -e

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

cd "$SCRIPT_DIR"

# Empujar a GitHub
echo "=== Empujando a GitHub ==="
git push origin master 2>&1 || echo "Nota: No se pudo empujar a GitHub"

# Empujar a GitLab
echo "=== Empujando a GitLab ==="
git push gitlab master 2>&1 || echo "Nota: No se pudo empujar a GitLab"

echo "=== Mirror push completado ==="