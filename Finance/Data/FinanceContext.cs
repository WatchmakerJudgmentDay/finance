using Microsoft.EntityFrameworkCore;
using Finance.Models;
namespace Finance.Data
{
    public class FinanceContext : DbContext
    {
        public FinanceContext(DbContextOptions<FinanceContext> options)
       : base(options) { }
        public DbSet<Expense> Expenses => Set<Expense>();
        public DbSet<TransactionCategory> Categories => Set<TransactionCategory>();
        public DbSet<PaymentType> Payments => Set<PaymentType>();
        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Expense>().Property(x => x.Amount).HasConversion<double>();
            b.Entity<Expense>()
            .HasIndex(x => new { x.Title, x.Time, x.Amount })
            .IsUnique();

            b.Entity<Expense>()
                .HasOne(x => x.TransCategory)
                .WithMany()
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            b.Entity<Expense>()
                .HasOne(x => x.Payment)
                .WithMany()
                .HasForeignKey(x => x.PaymentId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
