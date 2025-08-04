using Microsoft.EntityFrameworkCore;

namespace BankSystem.EF.Entities
{
    public class BankContext : DbContext
    {
        public BankContext(DbContextOptions<BankContext> options) : base(options)
        {
        }

        public DbSet<AccountOwner> AccountOwners { get; set; }
        public DbSet<BankAccount> Accounts { get; set; }
        public DbSet<CurrencyCode> CurrencyCodes { get; set; }
        public DbSet<AccountCashOperation> AccountCashOperations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ArgumentNullException.ThrowIfNull(modelBuilder);

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AccountOwner>().HasKey(ao => ao.Id);
            modelBuilder.Entity<AccountOwner>().Property(ao => ao.FirstName).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<AccountOwner>().Property(ao => ao.LastName).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<AccountOwner>().Property(ao => ao.Email).IsRequired().HasMaxLength(200);
            modelBuilder.Entity<AccountOwner>().HasIndex(ao => ao.Email).IsUnique();

            modelBuilder.Entity<BankAccount>().HasKey(ba => ba.Id);
            modelBuilder.Entity<BankAccount>().Property(ba => ba.Number).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<BankAccount>().HasIndex(ba => ba.Number).IsUnique();
            modelBuilder.Entity<BankAccount>().Property(ba => ba.Balance).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<BankAccount>().Property(ba => ba.BonusPoints).IsRequired();
            modelBuilder.Entity<BankAccount>().Property(ba => ba.AccountType).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<BankAccount>().Property(ba => ba.Overdraft).HasColumnType("decimal(18,2)");

            modelBuilder.Entity<BankAccount>()
                .HasOne(ba => ba.AccountOwner)
                .WithMany(ao => ao.BankAccounts)
                .HasForeignKey(ba => ba.AccountOwnerId);

            modelBuilder.Entity<BankAccount>()
                .HasOne(ba => ba.CurrencyCode)
                .WithMany(c => c.BankAccounts)
                .HasForeignKey(ba => ba.CurrencyCodeId);

            modelBuilder.Entity<AccountCashOperation>().HasKey(aco => aco.Id);
            modelBuilder.Entity<AccountCashOperation>().Property(aco => aco.Amount).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<AccountCashOperation>().Property(aco => aco.OperationDateTime).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<AccountCashOperation>().Property(aco => aco.Note).HasMaxLength(500);

            modelBuilder.Entity<AccountCashOperation>()
                .HasOne(aco => aco.BankAccount)
                .WithMany(ba => ba.Operations)
                .HasForeignKey(aco => aco.BankAccountId);

            modelBuilder.Entity<CurrencyCode>().HasData(
                new CurrencyCode { Id = 1, CurrenciesCode = "USD", Name = "United States Dollar" },
                new CurrencyCode { Id = 2, CurrenciesCode = "EUR", Name = "Euro" },
                new CurrencyCode { Id = 3, CurrenciesCode = "GBP", Name = "British Pound Sterling" }
            );

            modelBuilder.Entity<CurrencyCode>().Property(cc => cc.CurrenciesCode).IsRequired().HasMaxLength(3);
            modelBuilder.Entity<CurrencyCode>().Property(cc => cc.Name).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<CurrencyCode>().HasIndex(cc => cc.CurrenciesCode).IsUnique();
        }
    }
}
