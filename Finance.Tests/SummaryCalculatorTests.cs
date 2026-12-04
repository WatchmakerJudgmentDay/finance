using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Finance.Data;
using Finance.Models;
using Finance.Services;

namespace Finance.Tests
{
    public class SummaryCalculatorTests : IDisposable
    {
        private readonly SqliteConnection connection;
        private readonly FinanceContext db;
        public SummaryCalculatorTests()
        {
            connection = new SqliteConnection("Data Source=:memory:");
            connection.Open();
            var options = new DbContextOptionsBuilder<FinanceContext>()
                .UseSqlite(connection)
                .Options;
            db = new FinanceContext(options);
            db.Database.EnsureCreated();
        }
        public void Dispose()
        {
            db.Dispose();
            connection.Dispose();
        }
        [Fact]
        public async Task ByCategoryForEmptySetReturnsNoRows()
        {
            var result = await SummaryCalculator.ByCategoryAsync(db.Expenses);
            Assert.Empty(result);
        }
        [Fact]
        public async Task ExpensesOfOneCategoryMergeIntoSingleRow()
        {
            var category = new TransactionCategory { Name = "Транспорт" };
            var payment = new PaymentType { Name = "Проїзна картка" };
            db.Categories.Add(category);
            db.Payments.Add(payment);
            db.Expenses.AddRange(
                new Expense
                {
                    Title = "Оплата проїзду",
                    TransCategory = category,
                    Time = DateTime.Now,
                    Transaction = Transaction.Витрати,
                    Payment = payment,
                    Amount = -24
                },
                new Expense
                {
                    Title = "Таксі",
                    TransCategory = category,
                    Time = DateTime.Now,
                    Transaction = Transaction.Витрати,
                    Payment = payment,
                    Amount = -190
                 });
        await db.SaveChangesAsync();
        var result = await SummaryCalculator.ByCategoryAsync(db.Expenses);
        var row = Assert.Single(result);
        Assert.Equal(2, row.Count);
        Assert.Equal(-214, row.Total, 2);
}

}
}
