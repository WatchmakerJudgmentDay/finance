using Microsoft.EntityFrameworkCore;
using Finance.Models;
public record SummaryRow(string Name, int Count, decimal Total);
namespace Finance.Services
{
    public static class SummaryCalculator
    {
        public static async Task<List<SummaryRow>> ByCategoryAsync(IQueryable<Expense> query) =>
            await query
                .GroupBy(x => x.TransCategory!.Name)
                .OrderByDescending(g => g.Sum(x => x.Amount))
                .Select(g => new SummaryRow(g.Key, g.Count(), g.Sum(x => x.Amount)))
                .ToListAsync();

        public static async Task<List<SummaryRow>> ByTransactionAsync(IQueryable<Expense> query) =>
            await query
                .GroupBy(x => x.Transaction)
                .OrderByDescending(g => g.Sum(x => x.Amount))
                .Select(g => new SummaryRow(g.Key.ToString(), g.Count(), g.Sum(x => x.Amount)))
                .ToListAsync();
        public static async Task<List<SummaryRow>> ByPaymentAsync(IQueryable<Expense> query) =>
            await query
                .GroupBy(x => x.Payment!.Name)
                .OrderByDescending(g => g.Sum(x => x.Amount))
                .Select(g => new SummaryRow(g.Key, g.Count(), g.Sum(x => x.Amount)))
                .ToListAsync();
        public static async Task<List<SummaryRow>> ByMonthAsync(IQueryable<Expense> query)
        {
            var raw = await query
                .GroupBy(x => new { x.Time.Year, x.Time.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Count = g.Count(),
                    Total = g.Sum(x => x.Amount)
                })
                .ToListAsync();

            return raw
                .OrderBy(r => r.Year).ThenBy(r => r.Month)
                .Select(r => new SummaryRow($"{r.Month:D2}.{r.Year}", r.Count, r.Total))
                .ToList();
        }
        public static async Task<SummaryRow> TotalAsync(IQueryable<Expense> query) =>
            new SummaryRow(
                "Усього",
                await query.CountAsync(),
                await query.SumAsync(x => x.Amount));
    }
}
