# Задание Azure (07.02.2026): Azure SQL + Entity Framework (консоль)

**Концепції та як це працює:** [HOW_IT_WORKS.md](HOW_IT_WORKS.md)

## Що потрібно здати

1. **Скріншоти коду** — проєкт консольного застосунку, моделі EF, `DbContext`, `Program.cs` (підключення до БД).
2. **Скріншоти таблиць** — у **веб-консолі** Azure (або SSMS): таблиці **Замовники** та **Замовлення**, зв’язок (FK).
3. **Скріншот консолі** — успішний запуск програми (вивід у терміналі).
4. **Скріншот веб-консолі** — запит у **Query editor (preview)** у порталі Azure до таблиць або перегляд даних.

Приклад коду лежить у папці **[`samples/EfAzureSqlConsole`](samples/EfAzureSqlConsole/)** — можна скопіювати та адаптувати під свій підпис.

---

## Частина 1. Створити Azure SQL

### 1.1. Ресурсна група та сервер

1. [Azure Portal](https://portal.azure.com) → **Create a resource** → **SQL Database** (або пошук «SQL Database»).
2. **Basics:**
   - **Subscription** — ваша підписка.
   - **Resource group** — створіть нову або оберіть існуючу.
   - **Database name** — наприклад `labordersdb`.
   - **Server** → **Create new**:
     - **Server name** — глобально унікальне ім’я, наприклад `sql-lab-yourname`.
     - **Location** — той самий регіон, що й інші ресурси.
     - **Authentication** — **Use SQL authentication** (для лабораторної роботи).
     - **Server admin login** / **Password** — **збережіть** (потрібні для рядка підключення).
3. **Workload** — для навчання достатньо **Development** / **Serverless** або **Provisioned** з мінімальним SKUs (перевірте вимоги викладача).
4. **Review + create** → **Create**.

### 1.2. Мережа: доступ з вашого ПК

Після створення відкрийте **SQL server** (не лише базу) → **Networking** (або **Firewalls and virtual networks**):

- Увімкніть **Allow Azure services and resources to access this server** (якщо потрібно для сервісів у Azure).
- Додайте правило для **вашої поточної IP**: **+ Add client IP** або вручну діапазон IP.
- **Save**.

Без цього підключення з дому/Visual Studio буде відхилятися.

### 1.3. Рядок підключення (ADO.NET)

Відкрийте **SQL Database** → **Connection strings** → **ADO.NET**.

Вигляд:

```text
Server=tcp:sql-lab-yourname.database.windows.net,1433;
Initial Catalog=labordersdb;
Persist Security Info=False;
User ID=ваш_адмін;
Password=ваш_пароль;
MultipleActiveResultSets=False;
Encrypt=True;
TrustServerCertificate=False;
Connection Timeout=30;
```

Скопіюйте в `appsettings.json` проєкту (див. приклад у `samples/EfAzureSqlConsole`).

---

## Частина 2. Консольний застосунок + Entity Framework

### 2.1. Програмне забезпечення

- [.NET SDK 8](https://dotnet.microsoft.com/download) (або 9 — змініть `TargetFramework` у `.csproj`).
- IDE: Visual Studio / VS Code / Rider.

### 2.2. Інструмент EF Core (для міграцій)

У терміналі (один раз):

```bash
dotnet tool install --global dotnet-ef
```

Перевірка: `dotnet ef --version`.

### 2.3. Використання прикладу з репозиторію

```bash
cd samples/EfAzureSqlConsole
```

1. Скопіюйте `appsettings.example.json` → `appsettings.json`.
2. Вставте **свій** рядок підключення в `ConnectionStrings:DefaultConnection`.
3. Застосуйте міграції до Azure SQL (у проєкті вже є папка `Migrations` з таблицями **Замовники** / **Замовлення**):

```bash
dotnet restore
dotnet ef database update
```

Якщо потрібно **згенерувати міграцію з нуля** (наприклад, ви змінили моделі), спочатку видаліть папку `Migrations`, потім:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

4. Запуск:

```bash
dotnet run
```

У консолі має з’явитися повідомлення про успіх і створення тестових записів (або змініть `Program.cs` під свої дії).

### 2.4. Що робить приклад

- Таблиці **Замовники** та **Замовлення** (українські імена через `[Table("...")]`) з **зовнішнім ключем** `Замовлення.CustomerId` → `Замовники.Id`.
- EF Core 8 + `Microsoft.EntityFrameworkCore.SqlServer`.

Якщо викладач вимагає **тільки Code First без міграцій** — можна замінити на `context.Database.EnsureCreated()` (один раз), але для Azure SQL зазвичай зручніше **migrations**.

---

## Частина 3. Що зняти на скріншотах

| Скріншот | Зміст |
|----------|--------|
| **Код** | Файли моделей, `AppDbContext`, фрагмент `Program.cs`, `appsettings.json` (пароль **замазати**). |
| **Таблиці** | Azure Portal → ваша БД → **Query editor** або SSMS: `SELECT` з таблиць або дерево таблиць з колонками та FK. |
| **Консоль** | Вікно терміналу після `dotnet run` — без помилок підключення. |
| **Веб-консоль** | **Query editor (preview)** у порталі: виконаний запит до `Замовники` / `Замовлення` або перегляд схеми. |

У **Query editor** інколи потрібно увійти під SQL-логіном (той самий, що в сервері).

---

## Типові помилки

| Проблема | Що зробити |
|----------|------------|
| `Cannot open server ... firewall` | Додайте IP у **Firewall** на сервері SQL або тимчасово дозвіл для Azure. |
| `Login failed for user` | Перевірте логін/пароль у рядку підключення. |
| `dotnet ef` не знайдено | `dotnet tool install --global dotnet-ef`, перезапустіть термінал. |
| Помилка TLS / certificate | Для Azure SQL залишайте `Encrypt=True` (як у типовому рядку Azure). |

---

## Видалення ресурсів після здачі

```bash
az group delete --name <ваша_група_ресурсів> --yes --no-wait
```

або видалення групи ресурсів у порталі.

---

## Примітка з безпеки

Не публікуйте паролі та повні рядки підключення в репозиторії; у звіті **замазуйте** секрети на скріншотах.

---

## Папка `artifacts`

За бажанням — скріншоти та експорт звіту.
