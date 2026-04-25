using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using Microsoft.OpenApi.Models;
using MediatR;
using Polly;
using Serilog;
using ProductService.API.Middleware;
using ProductService.Data.Context;
using ProductService.Data.Repositories;
using ProductService.Service.Interfaces;

// ── Serilog bootstrap logger ──────────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting ProductService.API");

    var builder = WebApplication.CreateBuilder(args);

    // ── Serilog full logger ───────────────────────────────────────────────────
    builder.Host.UseSerilog((ctx, lc) =>
        lc.ReadFrom.Configuration(ctx.Configuration)
          .Enrich.FromLogContext()
          .WriteTo.Console());

    // ── Configuration ─────────────────────────────────────────────────────────
    var configuration = builder.Configuration;

    // ── Azure AD / Microsoft Identity Web ────────────────────────────────────
    var azureAdClientId = configuration["AzureAd:ClientId"];
    if (!string.IsNullOrWhiteSpace(azureAdClientId))
    {
        builder.Services.AddMicrosoftIdentityWebApiAuthentication(configuration, "AzureAd");
    }
    else
    {
        // Development mode: skip real JWT validation — accept any Bearer token
        builder.Services.AddAuthentication("Bearer")
            .AddJwtBearer("Bearer", options =>
            {
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateAudience = false,
                    ValidateIssuer = false,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = false,
                    SignatureValidator = (token, _) =>
                    {
                        // Accept any token in development
                        var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                        return handler.ReadToken(token);
                    }
                };
            });
    }

    builder.Services.AddAuthorization();

    // ── EF Core / Postgres ────────────────────────────────────────────────────
    var connectionString = configuration.GetConnectionString("DefaultConnection")!;
    builder.Services.AddDbContext<ProductDbContext>(opts =>
        opts.UseNpgsql(connectionString, npgsqlOpts =>
            npgsqlOpts.EnableRetryOnFailure(
                maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(5),
                errorCodesToAdd: null)));

    // ── Polly Circuit Breaker ─────────────────────────────────────────────────
    var exceptionsBeforeBreaking = configuration.GetValue<int>("CircuitBreaker:ExceptionsBeforeBreaking", 3);
    var durationOfBreakSeconds = configuration.GetValue<int>("CircuitBreaker:DurationOfBreakInSeconds", 30);

    var circuitBreakerPolicy = Policy
        .Handle<Exception>()
        .CircuitBreaker(
            exceptionsAllowedBeforeBreaking: exceptionsBeforeBreaking,
            durationOfBreak: TimeSpan.FromSeconds(durationOfBreakSeconds),
            onBreak: (ex, duration) =>
                Log.Warning("Circuit breaker opened for {Duration}s due to: {Error}",
                    duration.TotalSeconds, ex.Message),
            onReset: () => Log.Information("Circuit breaker reset."),
            onHalfOpen: () => Log.Information("Circuit breaker half-open — next call is a trial."));

    builder.Services.AddSingleton<Polly.CircuitBreaker.CircuitBreakerPolicy>(circuitBreakerPolicy);

    // ── Repositories ──────────────────────────────────────────────────────────
    builder.Services.AddScoped<IProductRepository, ProductRepository>();

    // ── MediatR ───────────────────────────────────────────────────────────────
    builder.Services.AddMediatR(cfg =>
        cfg.RegisterServicesFromAssembly(typeof(ProductService.Service.Handlers.GetProductByIdQueryHandler).Assembly));

    // ── Controllers ───────────────────────────────────────────────────────────
    builder.Services.AddControllers();

    // ── Swagger / OpenAPI ─────────────────────────────────────────────────────
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Product Service API",
            Version = "v1",
            Description = "E-Commerce Product Management Microservice"
        });

        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter your Azure AD JWT bearer token."
        });

        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                },
                Array.Empty<string>()
            }
        });
    });

    // ── Health Checks ─────────────────────────────────────────────────────────
    builder.Services.AddHealthChecks()
        .AddDbContextCheck<ProductDbContext>("database");

    // ─────────────────────────────────────────────────────────────────────────
    var app = builder.Build();

    // ── Middleware pipeline ───────────────────────────────────────────────────
    app.UseMiddleware<ErrorHandlingMiddleware>();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Product Service API v1");
            c.RoutePrefix = string.Empty;
        });
    }

    app.UseSerilogRequestLogging();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
    app.MapHealthChecks("/health");

    // ── Auto-migrate on startup (dev only) ────────────────────────────────────
    if (app.Environment.IsDevelopment())
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
        db.Database.Migrate();
    }

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
