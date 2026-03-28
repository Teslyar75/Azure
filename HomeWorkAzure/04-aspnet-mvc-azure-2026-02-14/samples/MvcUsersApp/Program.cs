// RU: Точка входу веб-додатку: реєстрація DbContext (SQLite), міграції та сид при старті.
using Microsoft.EntityFrameworkCore;
using MvcUsersApp.Data;

var builder = WebApplication.CreateBuilder(args);

// RU: Каталог Data гарантовано існує — файл app.db створюється EF у цьому шляху (див. connection string).
var dataDir = Path.Combine(builder.Environment.ContentRootPath, "Data");
Directory.CreateDirectory(dataDir);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// RU: Scope — окремий життєвий цикл DbContext для одноразових операцій при старті (не з HTTP-запиту).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await SeedData.EnsureSeedAsync(db);
}

await app.RunAsync();
