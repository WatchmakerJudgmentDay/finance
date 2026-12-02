using Microsoft.EntityFrameworkCore;
using Finance.Models;
namespace Finance.Data
{
    public class FinanceContext : DbContext
    {
        public FinanceContext(DbContextOptions<FinanceContext> options)
       : base(options) { }
        public DbSet<Expense> Expenses => Set<Expense>();
        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Expense>().Property(x => x.Amount).HasConversion<double>();
            b.Entity<Expense>()
    .HasIndex(x => new { x.Title, x.Time, x.Amount })
    .IsUnique();
        }

    }
}
