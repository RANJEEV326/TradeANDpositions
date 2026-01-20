using TradePositionService.Repositories;
using TradePositionService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

builder.Services.AddScoped<TradeRepository>();
builder.Services.AddScoped<TradeService>();
builder.Services.AddScoped<PositionRepository>();
builder.Services.AddScoped<PositionService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
