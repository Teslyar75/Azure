# Регистрация приложения в Azure Portal

Это руководство поможет вам зарегистрировать приложение в Azure Active Directory (Azure AD).

## Способ 1: Через Azure Portal (веб-интерфейс)

### Шаги регистрации:

1. **Войдите в Azure Portal**
   - Откройте https://portal.azure.com
   - Войдите с учетной записью Azure

2. **Перейдите в Azure Active Directory**
   - В поиске введите "Azure Active Directory" или "Microsoft Entra ID"
   - Выберите ваш tenant

3. **Создайте регистрацию приложения**
   - В меню слева выберите **"App registrations"** (Регистрации приложений)
   - Нажмите **"+ New registration"** (Новая регистрация)

4. **Заполните форму регистрации**
   - **Name** (Имя): Введите название вашего приложения
   - **Supported account types** (Поддерживаемые типы учетных записей):
     - Accounts in this organizational directory only (Single tenant)
     - Accounts in any organizational directory (Multi-tenant)
     - Accounts in any organizational directory and personal Microsoft accounts
     - Personal Microsoft accounts only
   - **Redirect URI** (URI перенаправления) - опционально:
     - Platform: Web
     - URI: например, `http://localhost:3000` или `https://yourdomain.com`
   - Нажмите **"Register"** (Зарегистрировать)

5. **Сохраните важные данные**
   - **Application (client) ID** - это ваш Client ID
   - **Directory (tenant) ID** - это ваш Tenant ID
   - Эти данные будут показаны на странице Overview

6. **Настройте аутентификацию (опционально)**
   - Перейдите в **"Authentication"** (Аутентификация)
   - Добавьте Redirect URIs для вашего приложения
   - Настройте Implicit grant и hybrid flows при необходимости

7. **Создайте секрет клиента (Client Secret)**
   - Перейдите в **"Certificates & secrets"** (Сертификаты и секреты)
   - Нажмите **"+ New client secret"** (Новый секрет клиента)
   - Добавьте описание и срок действия
   - **ВАЖНО**: Скопируйте значение секрета сразу - оно больше не будет показано!

8. **Настройте API permissions (опционально)**
   - Перейдите в **"API permissions"** (Разрешения API)
   - Добавьте необходимые разрешения (Microsoft Graph, Azure AD и т.д.)
   - Нажмите **"Grant admin consent"** если требуется

## Способ 2: Через Azure CLI (автоматизация)

Используйте скрипт `register-app.ps1` для автоматической регистрации:

```powershell
.\register-app.ps1 -AppName "MyApp" -RedirectUri "http://localhost:3000"
```

## Необходимые данные для подключения

После регистрации вам понадобятся:
- **Tenant ID** (Directory ID)
- **Client ID** (Application ID)
- **Client Secret** (если используется)

Сохраните эти данные в файл `.env` или конфигурационный файл вашего приложения.

## Дополнительные ресурсы

- [Документация Azure AD](https://docs.microsoft.com/azure/active-directory/)
- [Azure Portal](https://portal.azure.com)
- [Azure CLI Documentation](https://docs.microsoft.com/cli/azure/)
