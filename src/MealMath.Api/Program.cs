using System.Security.Claims;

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
builder.Services.AddAuthentication().AddJwtBearer(options =>
{
    builder.Configuration.Bind("Authentication", options);
    options.MapInboundClaims = false;
});
builder.Services.AddAuthorizationBuilder().AddPolicy("User", policy => policy
    .RequireAuthenticatedUser()
    .RequireAssertion(context => context.User.FindFirstValue("scp")?.Split(' ').Contains("access_as_user") == true));

var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");

var api = app.MapGroup("/api/v1").RequireAuthorization("User");

api.MapGet("/me", (ClaimsPrincipal user) => new
{
    Id = user.FindFirstValue("oid"),
    Name = user.FindFirstValue("name"),
    Email = user.FindFirstValue("email"),
});

app.Run();
