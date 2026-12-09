using MealMath.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddPersistence(builder.Configuration.GetConnectionString("MealMath"));

var app = builder.Build();

app.MapHealthChecks("/health");

app.Run();
