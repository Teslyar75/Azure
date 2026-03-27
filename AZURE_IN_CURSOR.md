# Работа с Azure в Cursor

Да, вы можете работать с Azure прямо из Cursor! Вот все доступные способы:

## 🎯 Способы работы с Azure в Cursor

### 1. **Через терминал (Azure CLI)** ⭐ Рекомендуется

Cursor имеет встроенный терминал, где вы можете выполнять команды Azure CLI:

```powershell
# Вход в Azure
az login

# Просмотр подписок
az account list

# Установка подписки по умолчанию
az account set --subscription "Your Subscription Name"

# Создание ресурсов
az group create --name myResourceGroup --location eastus
az vm create --resource-group myResourceGroup --name myVM --image UbuntuLTS
```

**Преимущества:**
- ✅ Полный доступ ко всем возможностям Azure
- ✅ Автоматизация через скрипты
- ✅ Работает прямо в Cursor

### 2. **Через расширения VS Code**

Cursor основан на VS Code, поэтому поддерживает расширения Azure:

#### Установка расширений:
1. Откройте панель расширений (Ctrl+Shift+X)
2. Найдите и установите:
   - **Azure Account** - для входа в Azure
   - **Azure Resources** - для управления ресурсами
   - **Azure App Service** - для работы с App Services
   - **Azure Functions** - для работы с Functions
   - **Azure Storage** - для работы со Storage

#### Использование:
- Панель Azure появится в боковом меню
- Вход через расширение Azure Account
- Управление ресурсами через GUI

### 3. **Через скрипты и автоматизацию**

Вы можете создавать скрипты для автоматизации задач Azure:

**PowerShell скрипты** (Windows):
```powershell
# deploy.ps1
az group create --name myRG --location eastus
az deployment group create --resource-group myRG --template-file template.json
```

**Bash скрипты** (Linux/Mac):
```bash
#!/bin/bash
az login
az group create --name myRG --location eastus
```

### 4. **Через Azure SDK в коде**

Вы можете использовать Azure SDK в ваших приложениях:

**Python:**
```python
from azure.identity import DefaultAzureCredential
from azure.mgmt.resource import ResourceManagementClient

credential = DefaultAzureCredential()
client = ResourceManagementClient(credential, subscription_id)
```

**Node.js:**
```javascript
const { DefaultAzureCredential } = require("@azure/identity");
const { ResourceManagementClient } = require("@azure/arm-resources");
```

**C#:**
```csharp
using Azure.Identity;
using Azure.ResourceManager;

var credential = new DefaultAzureCredential();
var client = new ArmClient(credential);
```

## 🚀 Быстрый старт

### Шаг 1: Установите Azure CLI

**Windows:**
```powershell
# Через winget
winget install -e --id Microsoft.AzureCLI

# Или скачайте с https://aka.ms/installazurecliwindows
```

**Проверка установки:**
```powershell
az --version
```

### Шаг 2: Войдите в Azure

В терминале Cursor выполните:
```powershell
az login
```

Откроется браузер для входа.

### Шаг 3: Начните работу

Теперь вы можете использовать все команды Azure CLI прямо в терминале Cursor!

## 📋 Полезные команды Azure CLI

### Управление подписками
```powershell
# Список подписок
az account list --output table

# Текущая подписка
az account show

# Переключение подписки
az account set --subscription "Subscription Name"
```

### Управление ресурсными группами
```powershell
# Создать группу
az group create --name myRG --location eastus

# Список групп
az group list --output table

# Удалить группу
az group delete --name myRG --yes
```

### Управление приложениями (App Registration)
```powershell
# Создать приложение
az ad app create --display-name "MyApp"

# Список приложений
az ad app list --output table

# Получить детали
az ad app show --id <app-id>
```

### Управление виртуальными машинами
```powershell
# Создать VM
az vm create --resource-group myRG --name myVM --image UbuntuLTS --admin-username azureuser

# Список VM
az vm list --output table

# Остановить VM
az vm stop --resource-group myRG --name myVM
```

## 🔧 Интеграция с проектами

### Использование переменных окружения

Создайте файл `.env`:
```env
AZURE_SUBSCRIPTION_ID=your-subscription-id
AZURE_TENANT_ID=your-tenant-id
AZURE_CLIENT_ID=your-client-id
AZURE_CLIENT_SECRET=your-client-secret
```

### Использование в скриптах

Скрипт `register-app.ps1` уже готов к использованию:
```powershell
.\register-app.ps1 -AppName "MyApp" -RedirectUri "http://localhost:3000"
```

## 🎨 Расширенные возможности

### Terraform в Cursor

Вы можете использовать Terraform для управления Azure:
```hcl
provider "azurerm" {
  features {}
}

resource "azurerm_resource_group" "example" {
  name     = "example-resources"
  location = "West Europe"
}
```

### GitHub Actions для Azure

Создайте workflow для автоматического деплоя:
```yaml
name: Deploy to Azure
on: [push]
jobs:
  deploy:
    runs-on: ubuntu-latest
    steps:
      - uses: azure/login@v1
      - run: az deployment group create ...
```

## 📚 Дополнительные ресурсы

- [Azure CLI Documentation](https://docs.microsoft.com/cli/azure/)
- [Azure SDK Documentation](https://azure.github.io/azure-sdk/)
- [Azure Portal](https://portal.azure.com)
- [Azure PowerShell](https://docs.microsoft.com/powershell/azure/)

## 💡 Советы

1. **Используйте автодополнение**: В терминале Cursor доступно автодополнение команд Azure CLI
2. **Сохраняйте скрипты**: Создавайте переиспользуемые скрипты для частых задач
3. **Используйте JSON вывод**: `--output json` удобен для парсинга в скриптах
4. **Настройте профили**: Используйте `az configure` для настройки по умолчанию

## ❓ Часто задаваемые вопросы

**Q: Нужен ли Azure Portal?**
A: Не обязательно! Большинство задач можно выполнить через CLI или расширения.

**Q: Безопасно ли хранить секреты в проекте?**
A: Нет! Используйте `.env` файлы и добавьте их в `.gitignore`. Используйте Azure Key Vault для продакшена.

**Q: Можно ли работать с несколькими подписками?**
A: Да! Переключайтесь между подписками командой `az account set`.

---

**Готовы начать?** Откройте терминал в Cursor и выполните `az login`! 🚀
