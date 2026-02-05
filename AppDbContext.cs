using MAS_32_Laskowski_Michał_s27642.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MAS_32_Laskowski_Michał_s27642
{
    public class AppDbContext:DbContext
    {
        public DbSet<Accessory> Accessories { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<CardPack> CardPacks { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Exchange> Exchanges { get; set; }
        public DbSet<Newsletter> Newsletters { get; set; }
        public DbSet<NewsletterHistory> NewsletterHistories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductOrder> ProductOrders { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<User> Users { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=MAS;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Exchange>()
                .HasOne(e => e.NewCard)
                .WithMany()
                .HasForeignKey(e => e.NewCardId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Exchange>()
                .HasOne(e => e.CardToExchange)
                .WithMany()
                .HasForeignKey(e => e.CardToExchangeId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
