using Microsoft.EntityFrameworkCore;
using CoreBankingApp.Domain.Entities;

namespace CoreBankingApp.Infrastructure.Context;

public class CoreBankingAppDbContext : DbContext
{
    public CoreBankingAppDbContext(DbContextOptions<CoreBankingAppDbContext> options): base(options)
    {

    }

    public DbSet<Account> Accounts { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Transaction> Transactions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>()
            .HasMany(c => c.Accounts)
            .WithOne(a => a.Customer)
            .HasForeignKey(a => a.CustomerId);

        base.OnModelCreating(modelBuilder);
    }
}
