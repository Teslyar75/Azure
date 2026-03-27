using Microsoft.EntityFrameworkCore;
using MvcUsersApp.Models;

namespace MvcUsersApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();
}
