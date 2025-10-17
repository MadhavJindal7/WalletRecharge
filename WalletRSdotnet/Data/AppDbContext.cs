using Microsoft.EntityFrameworkCore;
using WalletRS.Models;

namespace WalletRS.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { } 

    public DbSet<User> Users { get; set; }
    public DbSet<Wallet> Wallets { get; set; }
    public DbSet<Transaction> Transactions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(b => {
            b.HasKey(u => u.Id);
            b.HasIndex(u => u.UserName).IsUnique();
            b.Property(u => u.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        });

        modelBuilder.Entity<Wallet>(b => {
            b.HasKey(w => w.Id);
            b.HasIndex(w => w.UserId).IsUnique();
            b.Property(w => w.Balance).HasColumnType("decimal(18,2)");
            b.Property(w => w.UpdatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            b.HasOne(w => w.User).WithOne(u => u.Wallet).HasForeignKey<Wallet>(w => w.UserId);
        });

        modelBuilder.Entity<Transaction>(b => {
            b.HasKey(t => t.Id);
            b.Property(t => t.Amount).HasColumnType("decimal(18,2)");
            b.Property(t => t.BalanceAfter).HasColumnType("decimal(18,2)");
            b.HasIndex(t => new { t.UserId, t.CreatedAt });
        });
    }
}
