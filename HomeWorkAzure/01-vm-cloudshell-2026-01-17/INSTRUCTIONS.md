# Задание Azure: VM (Linux + Windows) и Cloud Shell

**Дата:** 17.01.2026  

**Концепції та як це працює:** [HOW_IT_WORKS.md](HOW_IT_WORKS.md)

## Що потрібно здати (скріншоти)

1. **Частина 1:** власна група ресурсів, дві VM (Linux і Windows), підключення до обох (термінал SSH / RDP або підтвердження в порталі).
2. **Частина 2:** створення VM через **Cloud Shell** (скріншот процесу/результату).

---

## Передумови

- Активна підписка Azure ([portal.azure.com](https://portal.azure.com)).
- Для Linux: SSH-ключ або пароль (нижче — варіант з ключем).
- Для Windows: ім’я користувача та **надійний пароль** (вимоги Azure: велика/мала літера, цифра, спецсимвол, довжина 12+).

---

## Частина 1. Група ресурсів + Linux VM + Windows VM

### Крок 1. Створити групу ресурсів

У **Cloud Shell** (іконка `>_` у верхній панелі порталу) оберіть **Bash**, потім:

```bash
RESOURCE_GROUP="rg-lab-vm-$(whoami)"
LOCATION="westeurope"

az group create --name "$RESOURCE_GROUP" --location "$LOCATION"
az group show --name "$RESOURCE_GROUP" --output table
```

Збережіть ім’я групи (наприклад `rg-lab-vm-...`).

### Крок 2. Linux VM (Ubuntu)

```bash
VM_LINUX="vm-linux-01"

az vm create \
  --resource-group "$RESOURCE_GROUP" \
  --name "$VM_LINUX" \
  --image Ubuntu2204 \
  --size Standard_B1s \
  --admin-username azureuser \
  --generate-ssh-keys \
  --public-ip-sku Standard
```

Після створення з’явиться JSON; зверніть увагу на **publicIpAddress**.

**Підключення по SSH** (з Cloud Shell або з локального ПК, якщо є `ssh`):

```bash
az vm show -d -g "$RESOURCE_GROUP" -n "$VM_LINUX" --query publicIps -o tsv
ssh azureuser@$(az vm show -d -g "$RESOURCE_GROUP" -n "$VM_LINUX" --query publicIps -o tsv)
```

Усередині сесії можна виконати `uname -a` і зробити **скріншот** терміналу з підключенням.

### Крок 3. Windows VM

```bash
VM_WIN="vm-win-01"
ADMIN_USER="azureuser"
# Замініть на свій надійний пароль:
ADMIN_PASS='YourStr0ng!Pass'

az vm create \
  --resource-group "$RESOURCE_GROUP" \
  --name "$VM_WIN" \
  --image Win2022Datacenter \
  --size Standard_B2s \
  --admin-username "$ADMIN_USER" \
  --admin-password "$ADMIN_PASS" \
  --public-ip-sku Standard
```

Відкрити RDP (порт 3389) у NSG (часто вже дозволено для Win; якщо ні):

```bash
az vm open-port --resource-group "$RESOURCE_GROUP" --name "$VM_WIN" --port 3389
```

**Підключення:** на локальному Windows — **Remote Desktop Connection** (`mstsc`), IP:

```bash
az vm show -d -g "$RESOURCE_GROUP" -n "$VM_WIN" --query publicIps -o tsv
```

Логін: `azureuser` (або `.\azureuser`), пароль — той, що задали.

**Скріншот:** вікно RDP після входу або екран «Connected» у клієнті RDP.

### Що зняти на скріншотах (частина 1)

| Скріншот | Зміст |
|----------|--------|
| A | Портал: **Resource groups** → ваша група → видно **обидві VM** |
| B | Термінал Cloud Shell або SSH-сесія до **Linux** (`uname -a` або prompt) |
| C | RDP до **Windows** (робочий стіл або вікно підключення з успіхом) |

---

## Частина 2. Інстанс через Cloud Shell

Виконайте створення **ще однієї** VM (наприклад, другий Linux) **тільки з Cloud Shell**, щоб було видно історію команд у скріншоті:

```bash
RESOURCE_GROUP="rg-lab-vm-$(whoami)"
LOCATION="westeurope"
VM_SHELL="vm-from-shell-01"

az vm create \
  --resource-group "$RESOURCE_GROUP" \
  --name "$VM_SHELL" \
  --image Ubuntu2204 \
  --size Standard_B1s \
  --admin-username azureuser \
  --generate-ssh-keys \
  --public-ip-sku Standard
```

Перевірка:

```bash
az vm list -g "$RESOURCE_GROUP" -o table
```

**Скріншот:** вікно **Cloud Shell** з видимими командами `az vm create` та виводом (успішне створення / таблиця VM).

---

## Видалення ресурсів після здачі (щоб не платити)

```bash
az group delete --name "$RESOURCE_GROUP" --yes --no-wait
```

---

## Типові проблеми

- **Немає підписки в Cloud Shell:** `az account list -o table` → `az account set --subscription "<ID>"`.
- **SSH «permission denied»:** переконайтесь, що використовуєте користувача `azureuser` і той самий ключ, що згенерував Cloud Shell.
- **RDP не підключається:** перевірте NSG (порт 3389), що VM **Running**, публічний IP правильний.

---

## Примітка

Скріншоти робите **ви** у браузері Azure Portal / Cloud Shell / RDP; цей файл лише інструкція та команди.

---

## Папка `artifacts` (за бажанням)

Можна класти сюди скріншоти або експорт звіту для зручності.
