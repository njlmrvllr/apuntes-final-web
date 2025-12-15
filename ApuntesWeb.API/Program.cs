using ApuntesWeb.API.Operations.Application.Internal.CommandServices;
using ApuntesWeb.API.Operations.Application.Internal.OutboundServices.ACL;
using ApuntesWeb.API.Operations.Domain.Repositories;
using ApuntesWeb.API.Operations.Domain.Services;
using ApuntesWeb.API.Operations.Infrastructure.Persistence.EFC.Repositories;
using ApuntesWeb.API.Products.Application.ACL;
using ApuntesWeb.API.Products.Application.Internal.CommandServices;
using ApuntesWeb.API.Products.Application.Internal.QueryServices;
using ApuntesWeb.API.Products.Domain.Repositories;
using ApuntesWeb.API.Products.Domain.Services;
using ApuntesWeb.API.Products.Infrastructure.Persistence.EFC.Repositories;
using ApuntesWeb.API.Products.Interfaces.ACL;
using ApuntesWeb.API.Shared.Domain.Repositories;
using ApuntesWeb.API.Shared.Infrastructure.Interfaces.ASP.Configuration;
using ApuntesWeb.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using ApuntesWeb.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Add Configuration for Routing
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options =>
{
    options.Conventions.Add(new KebabCaseRouteNamingConvention());
});

// Add Database Connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (connectionString is null)
    throw new InvalidOperationException("Connection string is null");

// Add CORS Policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllPolicy", policy =>
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// Configure Database Context and Logging Levels
builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (builder.Environment.IsDevelopment())
    {
        options.UseMySQL(connectionString)
            .LogTo(Console.WriteLine, LogLevel.Information)
            .EnableDetailedErrors()
            .EnableSensitiveDataLogging();
    }
    else if (builder.Environment.IsProduction())
    {
        options.UseMySQL(connectionString)
            .LogTo(Console.WriteLine, LogLevel.Error)
            .EnableDetailedErrors();
    }
});

// Configure Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.EnableAnnotations();
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Apuntes Web API",
        Version = "v1",
        Description = "Backend RESTful API for Apuntes Web"
    });
});

// === Dependency Injection Configuration ===

// Shared Bounded Context Dependency Injection Configuration
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Dependency Injection for Products Bounded Context
builder.Services.AddScoped<IMedicationRepository, MedicationRepository>();
builder.Services.AddScoped<IMedicationCommandService, MedicationCommandService>();
builder.Services.AddScoped<IMedicationQueryService, MedicationQueryService>();
builder.Services.AddScoped<IProductsContextFacade, ProductsContextFacade>();

// Dependency Injection for Operations Bounded Context
builder.Services.AddScoped<ExternalProductsService>();
builder.Services.AddScoped<IPrescriptionRepository, PrescriptionRepository>();
builder.Services.AddScoped<IPrescriptionCommandService, PrescriptionCommandService>();
builder.Services.AddScoped<IPatientRepository, PatientRepository>();

// =================================

var app = builder.Build();

// Verify Database Objects are Created
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

// Enable Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Enable CORS
app.UseCors("AllowAllPolicy");

// HTTPS Redirection
app.UseHttpsRedirection();

// Map controllers
app.MapControllers();

app.Run();