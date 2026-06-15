using Firmeza.Infrastructure.Data;
using Firmeza.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Firmeza.Infrastructure.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFirmezaInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.Configure<EmailOptions>(options =>
        {
            var section = configuration.GetSection("Email");
            options.Host = section["Host"] ?? options.Host;
            options.Port = int.TryParse(section["Port"], out var port) ? port : options.Port;
            options.User = section["User"] ?? options.User;
            options.Password = section["Password"] ?? options.Password;
            options.From = section["From"] ?? options.From;
            options.EnableSsl = bool.TryParse(section["EnableSsl"], out var enableSsl) ? enableSsl : options.EnableSsl;
        });
        services.AddScoped<IEmailSender, SmtpEmailSender>();
        services.AddScoped<IExcelImportService, ExcelImportService>();
        services.AddScoped<IExportService, ExportService>();
        services.AddScoped<IReceiptPdfService, ReceiptPdfService>();

        return services;
    }
}
