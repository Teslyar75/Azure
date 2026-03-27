# EfAzureSqlConsole — приклад для лабораторної роботи

## Підготовка

1. Скопіюйте `appsettings.example.json` → `appsettings.json` і вставте **свій** рядок підключення до Azure SQL.

2. Встановіть інструмент EF (один раз на ПК):

```bash
dotnet tool install --global dotnet-ef
```

3. У каталозі проєкту (міграції вже згенеровані — достатньо накатити схему на сервер):

```bash
dotnet restore
dotnet ef database update
dotnet run
```

Після `database update` у Azure SQL з’являться таблиці **Замовники** та **Замовлення** зі зв’язком FK.

Якщо ви змінили моделі й потрібна нова міграція: видаліть папку `Migrations`, виконайте `dotnet ef migrations add InitialCreate`, потім `dotnet ef database update`.

## Якщо `dotnet ef` не знаходить контекст

Команда має виконуватись у папці з `.csproj`. Фабрика `AppDbContextFactory` вже додана.
