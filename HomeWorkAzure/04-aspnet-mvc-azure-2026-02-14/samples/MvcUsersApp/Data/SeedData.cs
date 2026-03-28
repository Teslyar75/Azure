using Microsoft.EntityFrameworkCore;
using MvcUsersApp.Models;

namespace MvcUsersApp.Data;

public static class SeedData
{
    /// <summary>RU: Заповнює таблицю тестовими користувачами лише якщо вона порожня (ідемпотентний сид).</summary>
    public static async Task EnsureSeedAsync(AppDbContext db)
    {
        if (await db.Users.AnyAsync())
            return;

        var utc = DateTime.UtcNow;
        db.Users.AddRange(
            new AppUser
            {
                Nickname = "Neo",
                Status = "Онлайн",
                DateOfBirth = new DateTime(1990, 3, 11, 0, 0, 0, DateTimeKind.Utc),
                RegistrationDate = utc.AddDays(-120),
                LastLogin = utc.AddHours(-2)
            },
            new AppUser
            {
                Nickname = "Morpheus",
                Status = "Отошёл",
                DateOfBirth = new DateTime(1975, 7, 22, 0, 0, 0, DateTimeKind.Utc),
                RegistrationDate = utc.AddDays(-400),
                LastLogin = utc.AddDays(-1)
            },
            new AppUser
            {
                Nickname = "Trinity",
                Status = "Онлайн",
                DateOfBirth = new DateTime(1988, 1, 5, 0, 0, 0, DateTimeKind.Utc),
                RegistrationDate = utc.AddDays(-200),
                LastLogin = utc.AddMinutes(-30)
            },
            new AppUser
            {
                Nickname = "Oracle",
                Status = "Не беспокоить",
                DateOfBirth = new DateTime(1960, 12, 1, 0, 0, 0, DateTimeKind.Utc),
                RegistrationDate = utc.AddDays(-900),
                LastLogin = utc.AddMonths(-2)
            },
            new AppUser
            {
                Nickname = "Agent_Smith",
                Status = "Занят",
                DateOfBirth = new DateTime(1999, 6, 1, 0, 0, 0, DateTimeKind.Utc),
                RegistrationDate = utc.AddDays(-30),
                LastLogin = utc.AddHours(-5)
            });

        await db.SaveChangesAsync();
    }
}
