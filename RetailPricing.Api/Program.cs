using Microsoft.EntityFrameworkCore;
using RetailPricing.Infrastructure.Persistence;
using RetailPricing.Application.Interfaces;
using RetailPricing.Infrastructure.Services;
using RetailPricing.Api.ExceptionHandler;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration
    .GetConnectionString("RetailPricingDb")
    ?? throw new InvalidOperationException(
        "RetailPricingDb connection string is missing.");

builder.Services.AddDbContext<RetailPricingDbContext>(options =>
{ 
    options.UseSqlServer(connectionString);
});

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IStoreService, StoreService>();
builder.Services.AddScoped<IStorePriceService, StorePriceService>();
builder.Services.AddScoped<IPriceHistoryService, PriceHistoryService>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
