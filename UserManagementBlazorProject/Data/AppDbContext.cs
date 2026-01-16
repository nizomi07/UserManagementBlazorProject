using Microsoft.EntityFrameworkCore;
using UserManagementBlazorProject.Models;

namespace UserManagementBlazorProject.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<User> Users { get; set; }
}