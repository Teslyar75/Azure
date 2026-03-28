#!/usr/bin/env bash
# Анонімне завантаження всіх блобів з ПУБЛІЧНОГО контейнера (рівень доступу: Container).
# Використовує List Blobs REST API + curl. Azure CLI не обов'язковий.
#
# Використання:
#   ./download-all-blobs-anon.sh <storage_account> <container> [каталог_призначення]
#
# Приклад:
#   ./download-all-blobs-anon.sh stlababc123 public-files ./downloads-public

set -euo pipefail

ACCOUNT="${1:?Вкажіть ім'я Storage account}"
CONTAINER="${2:?Вкажіть ім'я контейнера}"
OUT="${3:-./downloads-anon}"

mkdir -p "$OUT"

# RU: REST «List Blobs» — повертає XML з іменами; працює лише для контейнера з публічним рівнем «container».
LIST_URL="https://${ACCOUNT}.blob.core.windows.net/${CONTAINER}?restype=container&comp=list"

echo "Отримання списку блобів (публічний list)..."
XML=$(curl -fsS "$LIST_URL")

# Витягуємо імена <Name>...</Name> (простий парсинг, без Perl-регекспів)
echo "$XML" | grep -oE '<Name>[^<]+</Name>' | sed 's/<Name>//;s/<\/Name>//' | while read -r BLOB_NAME; do
  [[ -z "$BLOB_NAME" ]] && continue
  # RU: Публічний URL блоба — читання без ключа (якщо політика контейнера це дозволяє).
  URL="https://${ACCOUNT}.blob.core.windows.net/${CONTAINER}/${BLOB_NAME}"
  # створюємо підкаталоги, якщо в імені є /
  FILE_PATH="${OUT}/${BLOB_NAME}"
  mkdir -p "$(dirname "$FILE_PATH")"
  echo "Завантаження: $BLOB_NAME"
  curl -fsS -o "$FILE_PATH" "$URL"
done

echo ""
echo "Готово. Каталог: $OUT"
find "$OUT" -type f -print
