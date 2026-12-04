using Microsoft.AspNetCore.Http.HttpResults;   
using Finance.Api;                           
using Finance.Services;
using Finance.Components;
using Microsoft.EntityFrameworkCore;
using Finance.Data;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

//builder.Services.AddDbContextFactory<FinanceContext>(o => o.UseSqlite("Data Source=finance.db"));
builder.Services.AddDbContextFactory<FinanceContext>(o => o.UseSqlite(builder.Configuration.GetConnectionString("Default")));
    // .LogTo(Console.WriteLine, LogLevel.Information));
builder.Services.AddQuickGridEntityFrameworkAdapter();


//builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())   
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

var factory = app.Services
    .GetRequiredService<IDbContextFactory<FinanceContext>>();
await using (var db = await factory.CreateDbContextAsync())
{
    await db.Database.MigrateAsync();
}

var api = app.MapGroup("/api");

api.MapGet("/expenses", async Task<Ok<List<ExpenseDto>>> (IDbContextFactory<FinanceContext> f) =>
    {
    await using var db = await f.CreateDbContextAsync();
    var data = await db.Expenses
        .Select(x => new ExpenseDto(x.Id, x.Title, x.TransCategory!.Name, x.Payment!.Name, x.Amount))
        .ToListAsync();
    return TypedResults.Ok(data);
    });

api.MapGet("/expenses/{id:int}", async Task<Results<Ok<ExpenseDto>, NotFound>> (int id, IDbContextFactory<FinanceContext> f) =>
    {
    await using var db = await f.CreateDbContextAsync();
    var expense = await db.Expenses
        .Where(x => x.Id == id)
        .Select(x => new ExpenseDto(x.Id, x.Title, x.TransCategory!.Name, x.Payment!.Name, x.Amount))
        .FirstOrDefaultAsync();
    return expense is null
        ? TypedResults.NotFound()
        : TypedResults.Ok(expense);
    });

api.MapGet("/summary", async Task<Ok<List<SummaryRow>>> (IDbContextFactory<FinanceContext> f) =>
    {
        await using var db = await f.CreateDbContextAsync();
        return TypedResults.Ok(await SummaryCalculator.ByCategoryAsync(db.Expenses));
    });


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
   // app.UseMigrationsEndPoint();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
