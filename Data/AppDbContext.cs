using Microsoft.EntityFrameworkCore;
using wt_lab5_5razor_vinnik.Models;

namespace wt_lab5_5razor_vinnik.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Account> Accounts => Set<Account>();
}