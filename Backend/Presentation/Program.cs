using Application.Mapping;
using Application.ServiceInterfaces;
using Domain.Entities;
using Domain.ServicesInerface;
using Infrastructure.DatabaseContext;
using Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Presentation.Extensions;

var builder = WebApplication.CreateBuilder(args);

// add identity services
builder.Services.AddIdentity<User, IdentityRole<int>>()
  .AddEntityFrameworkStores<RepositoryContext>()
  .AddDefaultTokenProviders();

builder.Services.ConfigureCors();
builder.Services.ConfigureIISIntegration();
builder.Services.ConfigureLoggerService();
builder.Services.ConfigureRepositoryManager();
builder.Services.ConfigureServiceManager();
builder.Services.ConfigureSqlContext(builder.Configuration);
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));
builder.Services.AddAuthentication();
builder.Services.ConfigureJWT(builder.Configuration);
builder.Services.ConfigureFileStorageService();
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
builder.Services.AddMemoryCache();
builder.Services.ConfigureValidation();
builder.Services.ConfigurePayPalGateway();
builder.Services.ConfigurePaymentOptions(builder.Configuration);
builder.Services.Configure<PaymentOptions>(builder.Configuration.GetSection("Payment"));

var app = builder.Build();
var logger = app.Services.GetRequiredService<ILoggerManager>();
app.ConfigureExceptionHandler(logger);
if (app.Environment.IsProduction())
{
    app.UseHsts();
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var context = services.GetRequiredService<RepositoryContext>();

            if (context.Database.GetPendingMigrations().Any())
            {
                await context.Database.MigrateAsync();
            }
        }
        catch (Exception ex)
        {
            logger.LogError($"An error occurred while migrating the database: {ex.Message}");
        }
    }

}

app.UseHttpsRedirection();
app.UseCors("CorsPolicy");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
