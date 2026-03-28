# Задание Azure: Storage Account, публичный доступ, скрипт скачивания

**Дата:** 24.01.2026  

**Концепції та як це працює:** [HOW_IT_WORKS.md](HOW_IT_WORKS.md)

## Що потрібно здати

1. **Скріншоти:** Storage Account, контейнер з файлами, налаштування публічного доступу, завантажені файли в порталі або в Explorer.
2. **Скрипт:** який завантажує **усі** файли з облікового запису (з вказаного контейнера).

Скрипти лежать у підпапці **[`scripts/`](scripts/)** цієї директорії.

---

## Частина 1. Storage Account + файли + публічний доступ

### Варіант A — Azure Portal

1. **Створіть групу ресурсів** (якщо ще немає): *Resource groups* → **Create**.
2. **Storage account** → **Create**:
   - **Resource group** — ваша група.
   - **Storage account name** — глобально унікальне ім’я (латиниця, цифри, 3–24 символи), наприклад `stlabyourname2026`.
   - **Region** — наприклад *West Europe*.
   - **Redundancy** — для лабораторної роботи достатньо **LRS**.
3. **Review + create** → **Create**.
4. Після створення: відкрийте обліковий запис → **Containers** → **+ Container**:
   - **Name** — наприклад `public-files`.
   - **Public access level** — оберіть **Blob (anonymous read access for blobs only)** *або* **Container (anonymous read access for container and its blobs)**.  
     - Для скрипта з **чисто анонімним** переліком файлів через URL зручніше **Container** (див. `scripts/download-all-blobs-anon.sh`).
5. Відкрийте контейнер → **Upload** — завантажте кілька файлів (наприклад `readme.txt`, `photo.jpg`, `notes.md`).

**Увімкнути публічний доступ на рівні акаунта (якщо портал не дає вибрати рівень для контейнера):**

- **Storage account** → **Configuration** → **Allow Blob anonymous access** → **Enabled** → **Save**.

### Варіант B — Azure CLI (Cloud Shell Bash)

Задайте унікальне ім’я сховища (перевірте доступність — ім’я має бути вільним):

```bash
RG="rg-lab-storage"
LOCATION="westeurope"
STORAGE_NAME="stlab$(openssl rand -hex 3)"   # або своє унікальне ім’я латиницею
CONTAINER="public-files"

az group create -n "$RG" -l "$LOCATION"

az storage account create \
  --name "$STORAGE_NAME" \
  --resource-group "$RG" \
  --location "$LOCATION" \
  --sku Standard_LRS \
  --allow-blob-public-access true

az storage container create \
  --account-name "$STORAGE_NAME" \
  --name "$CONTAINER" \
  --public-access container

echo "demo1" > /tmp/f1.txt
echo "demo2" > /tmp/f2.txt
printf "hello" > /tmp/f3.dat

az storage blob upload-batch \
  --destination "$CONTAINER" \
  --account-name "$STORAGE_NAME" \
  --source /tmp \
  --pattern "f[123].*"
```

Збережіть значення `STORAGE_NAME` та `CONTAINER` — вони знадобляться для скріншотів і скрипта.

---

## Частина 2. Скрипти для здачі

| Файл | Призначення |
|------|-------------|
| [`scripts/download-all-blobs-cli.sh`](scripts/download-all-blobs-cli.sh) | Завантажує всі блоби через **Azure CLI** (`az login` або змінні з ключем). Найпростіший варіант для звіту. |
| [`scripts/download-all-blobs-anon.sh`](scripts/download-all-blobs-anon.sh) | Варіант для **публічного** контейнера: список через анонімний REST API + `curl` (без `az login`). |

### Рекомендація для звіту

- Додайте у звіт **один** основний скрипт (зазвичай достатньо `download-all-blobs-cli.sh`).
- Якщо викладач просить саме «публічний доступ без облікового запису Azure», додайте **`download-all-blobs-anon.sh`** і вкажіть, що контейнер має рівень **Container**.

Перед запуском CLI-скрипта:

```bash
cd scripts   # якщо ви в корені папки завдання
chmod +x download-all-blobs-cli.sh
./download-all-blobs-cli.sh <storage_account> <container> ./downloads
```

Або з кореня папки завдання:

```bash
chmod +x scripts/download-all-blobs-cli.sh
./scripts/download-all-blobs-cli.sh <storage_account> <container> ./downloads
```

Авторизація:

```bash
az login
az account set --subscription "<YOUR_SUBSCRIPTION_ID>"
```

Або задайте ключ (з *Storage account* → **Access keys**):

```bash
export AZURE_STORAGE_ACCOUNT="stlabxxxx"
export AZURE_STORAGE_KEY="<key1>"
```

---

## Що зняти на скріншотах

1. Огляд **Storage account** (ім’я, ресурсна група).
2. Контейнер із **списком завантажених файлів**.
3. **Configuration**: **Allow Blob anonymous access** = Enabled (якщо використовували публічний доступ).
4. Властивості контейнера: **Public access level** (Blob або Container).
5. (Опційно) Термінал із успішним запуском скрипта та папкою з завантаженими файлами.

---

## Видалення ресурсів після здачі

```bash
az group delete --name "$RG" --yes --no-wait
```

---

## Примітки з безпеки (для звіту)

- Публічний доступ до контейнера — лише для **навчальних** задач; у продакшені зазвичай використовують приватний доступ + SAS або Azure AD.
- Не публікуйте **ключі** облікового запису в репозиторії; для звіту достатньо замазати ключі на скріншотах.

---

## Папка `artifacts` (за бажанням)

Можна класти сюди скріншоти або експорт звіту.
