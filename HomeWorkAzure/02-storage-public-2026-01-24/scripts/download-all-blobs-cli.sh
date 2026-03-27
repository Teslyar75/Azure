#!/usr/bin/env bash
# Завантаження всіх блобів з контейнера через Azure CLI.
# Потрібно: az CLI, авторизація (az login) АБО змінні AZURE_STORAGE_ACCOUNT + AZURE_STORAGE_KEY.
#
# Використання:
#   ./download-all-blobs-cli.sh <storage_account> <container> [каталог_призначення]
#
# Приклад:
#   ./download-all-blobs-cli.sh stlababc123 public-files ./downloads

set -euo pipefail

STORAGE="${1:?Вкажіть ім'я Storage account}"
CONTAINER="${2:?Вкажіть ім'я контейнера}"
DEST="${3:-./downloads-blobs}"

mkdir -p "$DEST"

echo "Storage account: $STORAGE"
echo "Container:       $CONTAINER"
echo "Destination:     $DEST"
echo ""

if [[ -n "${AZURE_STORAGE_KEY:-}" ]]; then
  az storage blob download-batch \
    --account-name "$STORAGE" \
    --account-key "$AZURE_STORAGE_KEY" \
    --destination "$DEST" \
    --source "$CONTAINER"
else
  az storage blob download-batch \
    --account-name "$STORAGE" \
    --auth-mode login \
    --destination "$DEST" \
    --source "$CONTAINER"
fi

echo ""
echo "Готово. Файли збережено в: $DEST"
ls -la "$DEST"
