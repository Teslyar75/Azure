# Задание (14.02.2026): ASP.NET MVC + карточки пользователей + Azure Web App + GitHub Actions

**Концепції та як це працює:** [HOW_IT_WORKS.md](HOW_IT_WORKS.md)

## Що зроблено в прикладі (`samples/MvcUsersApp`)

- **ASP.NET Core 8 MVC** (модель проєкту MVC).
- Сторінки: **Головна** (карточки користувачів), **О нас** (`/Home/About`), **Контакти** (`/Home/Contact`).
- Модель **`AppUser`**: нікнейм, статус, дата народження, дата реєстрації, останній вхід.
- **EF Core + SQLite**, файл `Data/app.db` (створюється при запуску).
- **Сид** `SeedData`: при першому запуску, якщо таблиця порожня, додаються тестові користувачі.
- Міграції: `dotnet ef database update` виконується при старті (`MigrateAsync`).

---

## Локальний запуск

```bash
cd samples/MvcUsersApp
dotnet restore
dotnet ef database update   # якщо ще не накатили міграції
dotnet run
```

Папка `Data/` містить код (`AppDbContext` тощо) і файл SQLite `app.db`. Для «чистого» старту можна видалити лише `Data/app.db`, **не** всю папку `Data`.

Відкрийте https://localhost:5xxx або http (див. вивід консолі). Перевірте головну та меню.

---

## Публікація на Azure Web App (App Service)

### 1. Ресурси в Azure

1. [Portal](https://portal.azure.com) → **Create a resource** → **Web App** (або **App Service**).
2. **Subscription**, **Resource group** (нова група, наприклад `rg-lab-mvc-ваше_ім’я`).
3. **Name** — глобально унікальне ім’я сайту (наприклад `mvc-users-yourname`).
4. **Publish**: Code, **Runtime stack**: `.NET 8 (LTS)`, **OS**: Windows або Linux (для цього шаблону підходить обидва).
5. **Region** — ближче до вас.
6. **App Service Plan** — найдешевший SKU для лабораторної (наприклад B1 / Free F1, якщо доступно).
7. **Review + create** → **Create**.

Після створення відкрийте URL `https://<name>.azurewebsites.net` — поки може бути заглушка.

### 2. Отримати publish profile для GitHub

1. У порталі відкрийте **Web App** → **Get publish profile** (завантажиться `.PublishSettings`).
2. Відкрийте файл у текстовому редакторі, **скопіюйте весь XML** вміст одним фрагментом.

### 3. Секрети в GitHub

У репозиторії: **Settings** → **Secrets and variables** → **Actions** → **New repository secret**:

| Secret | Значення |
|--------|----------|
| `AZURE_WEBAPP_NAME` | Ім’я Web App без `.azurewebsites.net` (наприклад `mvc-users-yourname`) |
| `AZURE_WEBAPP_PUBLISH_PROFILE` | Повний вміст файлу publish profile (XML) |

### 4. Workflow

Файл: [`.github/workflows/azure-webapp.yml`](.github/workflows/azure-webapp.yml).

- Якщо **корінь репозиторію** — ця папка `HomeWorkAzure`, шлях `PROJECT_PATH` у workflow залиште як є.
- Якщо репозиторій **тільки** `MvcUsersApp` (проєкт у корені), змініть у workflow:

```yaml
PROJECT_PATH: MvcUsersApp.csproj
```

Закомітьте та запуште в гілку `main` / `master` — у вкладці **Actions** з’явиться збірка та деплой.

### 5. База на Azure

SQLite-файл створюється в каталозі сайту на App Service і **зберігається** між перезапусками для цього типу розгортання. Після першого відкриття сайту виконаються міграції та сид.

Якщо потрібен саме **Azure SQL** — змініть провайдера EF, рядок підключення в **Configuration** → **Connection strings** і оновіть код (окремий крок, не обов’язковий для мінімального здавання).

---

## Що надіслати (скріншоти)

1. **GitHub Actions** — успішний workflow (зелена галочка), крок build/deploy.
2. **Azure** — **Overview** Web App (ім’я, URL, статус **Running**).
3. **Сторінки застосунку** — головна з карточками, **О нас**, **Контакти** (можна три скріншоти або колаж).

---

## Після здачі — прибрати ресурси

Щоб не витрачати кредити:

```bash
az group delete --name <ваша_група_ресурсів> --yes --no-wait
```

або в порталі: **Resource group** → **Delete resource group**.

Також можна видалити **Secrets** у GitHub або залишити порожніми в особистому форку.

---

## Структура папки завдання

```
04-aspnet-mvc-azure-2026-02-14/
  INSTRUCTIONS.md          ← цей файл
  artifacts/               ← за бажанням скріншоти
  .github/workflows/       ← GitHub Actions
  samples/MvcUsersApp/     ← код MVC
```
