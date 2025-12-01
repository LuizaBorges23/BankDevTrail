using BankDevTrail.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; 
using Microsoft.EntityFrameworkCore;

namespace BankDevTrail.Data
{
    
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

       
        public DbSet<Client> Clients { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); 

            modelBuilder.Entity<Client>()
                .HasIndex(c => c.Cpf)
                .IsUnique();

            modelBuilder.Entity<Account>()
                .HasIndex(a => a.Numero)
                .IsUnique();

            modelBuilder.Entity<Account>()
                .HasDiscriminator<int>("AccountTypeId")
                .HasValue<ContaCorrente>(0)
                .HasValue<ContaPoupanca>(1);

            modelBuilder.Entity<Account>()
                .Property(a => a.Balance)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasColumnType("decimal(18,2)");
        }
    }
}