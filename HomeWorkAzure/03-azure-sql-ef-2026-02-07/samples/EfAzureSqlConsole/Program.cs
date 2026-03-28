// RU: Консольний клієнт до Azure SQL через EF Core: міграції застосовуються окремо (dotnet ef database update),
//     тут — перевірка з’єднання та демо-вставка даних.
using EfAzureSqlConsole.Data;
using EfAzureSqlConsole.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var connectionString = configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection не задано в appsettings.json");

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlServer(connectionString)
    .Options;

await using var db = new AppDbContext(options);

Console.WriteLine("Перевірка підключення до Azure SQL...");
await db.Database.CanConnectAsync();
Console.WriteLine("Підключення успішне.");

// RU: Якщо таблиця порожня — один раз додаємо замовника і замовлення (зв’язок FK CustomerId).
if (!await db.Customers.AnyAsync())
{
    var c = new Customer { Name = "ТОВ «Приклад»" };
    db.Customers.Add(c);
    await db.SaveChangesAsync();

    db.Orders.Add(new Order
    {
        CustomerId = c.Id,
        OrderDate = DateTime.UtcNow
    });
    await db.SaveChangesAsync();
    Console.WriteLine("Додано тестових замовника та замовлення.");
}
else
{
    var count = await db.Orders.CountAsync();
    Console.WriteLine($"У базі вже є дані. Кількість замовлень: {count}");
}

Console.WriteLine("Готово.");
