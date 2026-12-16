using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Data;

public class WalletDbContext(DbContextOptions<WalletDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Account> Accounts => Set<Account>();

    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.ToTable("users");
            user.HasKey(u => u.Id);
            user.Property(u => u.Id).HasColumnName("id");
            user.Property(u => u.Name).HasColumnName("name").IsRequired();
        });

        modelBuilder.Entity<Account>(account =>
        {
            account.ToTable("accounts");
            account.HasKey(a => a.Id);
            account.Property(a => a.Id).HasColumnName("id");
            account.Property(a => a.UserId).HasColumnName("user_id");
            account.Property(a => a.Currency).HasColumnName("currency").HasColumnType("char(3)").IsRequired();

            account
                .HasOne(a => a.User)
                .WithMany(u => u.Accounts)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Transaction>(transaction =>
        {
            transaction.ToTable("transactions");
            transaction.HasKey(t => t.Id);
            transaction.Property(t => t.Id).HasColumnName("id");
            transaction.Property(t => t.AccountFromId).HasColumnName("account_from");
            transaction.Property(t => t.AccountToId).HasColumnName("account_to");
            transaction.Property(t => t.Amount).HasColumnName("amount").HasPrecision(19, 4);
            transaction.Property(t => t.Status).HasColumnName("status").HasColumnType("transaction_status");
            transaction.Property(t => t.RequestId).HasColumnName("request_id").HasDefaultValue(Guid.Empty);
            transaction.Property(t => t.ParentId).HasColumnName("parent_id");
            transaction.Property(t => t.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz(3)");

            transaction.HasIndex(t => t.AccountFromId).HasDatabaseName("ix_transactions_account_from");
            transaction.HasIndex(t => t.AccountToId).HasDatabaseName("ix_transactions_account_to");
            transaction.HasIndex(t => t.ParentId).HasDatabaseName("ix_transactions_parent_id");
            transaction
                .HasIndex(t => t.RequestId)
                .IsUnique()
                .HasFilter("request_id <> '00000000-0000-0000-0000-000000000000'")
                .HasDatabaseName("ux_transactions_request_id");

            transaction
                .HasOne(t => t.AccountFrom)
                .WithMany(a => a.Outgoing)
                .HasForeignKey(t => t.AccountFromId)
                .OnDelete(DeleteBehavior.SetNull);

            transaction
                .HasOne(t => t.AccountTo)
                .WithMany(a => a.Incoming)
                .HasForeignKey(t => t.AccountToId)
                .OnDelete(DeleteBehavior.SetNull);

            transaction
                .HasOne(t => t.Parent)
                .WithMany(t => t.Children)
                .HasForeignKey(t => t.ParentId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<User>().HasData(SeedData.Users);
        modelBuilder.Entity<Account>().HasData(SeedData.Accounts);
        modelBuilder.Entity<Transaction>().HasData(SeedData.Transactions);
    }
}
