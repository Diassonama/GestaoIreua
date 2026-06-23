#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "$0")/.." && pwd)"

export DOTNET_ROOT="${HOME}/.dotnet"
export PATH="${DOTNET_ROOT}:${HOME}/.dotnet/tools:${PATH}"

cd "${ROOT_DIR}/IREUA.Infrastructure"

dotnet ef dbcontext scaffold \
  "Data Source=localhost;Initial Catalog=IREUA;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;" \
  Microsoft.EntityFrameworkCore.SqlServer \
  -o ../IREUA.Domain/Entities/Scaffolded \
  --context IREUADbContext \
  --context-dir Persistence/Legacy \
  --namespace IREUA.Domain.Entities.Scaffolded \
  --context-namespace IREUA.Infrastructure.Persistence.Legacy \
  --no-onconfiguring \
  --force

echo "Scaffold concluido em IREUA.Domain/Entities/Scaffolded e IREUA.Infrastructure/Persistence/Legacy"
