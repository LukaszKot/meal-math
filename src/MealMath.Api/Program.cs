using MealMath.Infrastructure.DataProtection;
using MealMath.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddMealMathDataProtection(builder.Configuration, builder.Environment);
builder.Services.AddPersistence(builder.Configuration.GetConnectionString("MealMath"));
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

app.UseCors();

app.MapHealthChecks("/health");

app.Run();
