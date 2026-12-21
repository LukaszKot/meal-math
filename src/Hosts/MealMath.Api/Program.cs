using System.Security.Claims;

using MealMath.Api;
using MealMath.Api.Controllers;
using MealMath.Api.DataProtection;
using MealMath.Catalog.Application.Commands;
using MealMath.Catalog.Contracts;
using MealMath.Catalog.Infrastructure;
using MealMath.SharedKernel;
using MealMath.Tenancy.Application.Commands;
using MealMath.Tenancy.Contracts;
using MealMath.Tenancy.Infrastructure;

using Mediator;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options => options.Filters.Add<TenantResolutionFilter>());
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<UniqueConstraintConflictHandler>();
builder.Services.AddHealthChecks();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddMealMathDataProtection(builder.Configuration, builder.Environment);
builder.Services.AddScoped<TenantContext>();
builder.Services.AddTenancyModule(builder.Configuration);
builder.Services.AddCatalogModule(builder.Configuration);
builder.Services.AddMediator((MediatorOptions options) =>
{
    options.ServiceLifetime = ServiceLifetime.Scoped;
    options.Assemblies = [typeof(EnsureTenantCommand), typeof(EnsureTenantHandler), typeof(CreateIngredientCommand), typeof(CreateIngredientHandler)];
    options.PipelineBehaviors = [typeof(UnitOfWorkBehavior<,>)];
});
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
    .RequireAssertion(context => context.User.FindFirstValue("scp")?.Split(' ').Contains("access_as_user") == true)
    .RequireAssertion(context => Guid.TryParse(context.User.FindFirstValue("oid"), out _)));

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");

app.MapControllers().RequireAuthorization("User");

app.Run();
