
using System.Reflection;
using Accounting.Domain.Common.Interfaces;
using Accounting.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Accounting.Infrastructure.Persistence.Context;

public sealed class AppDbContextFactory
    : IDesignTimeDbContextFactory<AppDbContext>
{
    private const string UserSecretsId =
        "c34d8430-8243-4d5a-bef3-275667b3a7b3";

    public AppDbContext CreateDbContext(string[] args)
    {
        var apiProjectPath = Path.GetFullPath(
    Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..", "..",
        "..",
        "Api",
        "Accounting.API"));

        var environment =
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? "Development";

        var configuration = new ConfigurationBuilder()
            .SetBasePath(apiProjectPath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile(
                $"appsettings.{environment}.json",
                optional: true)
            .AddUserSecrets(typeof(AppDbContextFactory).Assembly, optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection was not found in API configuration.");
        }

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention()
            .Options;

        var configurations = LoadModuleConfigurations();

        var tenantContext =
            DispatchProxy.Create<ITenantContext, DesignTimeTenantContext>();

        return new AppDbContext(
            options,
            tenantContext,
            configurations);
    }

    private static IEnumerable<IAppDbContextModelConfiguration>
        LoadModuleConfigurations()
    {
        var assemblyNames = new[]
        {
            "Accounting.GeneralLedger.Infrastructure",
            "Accounting.AccountsPayable.Infrastructure",
            "Accounting.AccountsReceivable.Infrastructure",
            "Accounting.CashManagement.Infrastructure",
            "Accounting.FixedAssets.Infrastructure",
            "Accounting.Notifications.Infrastructure"
        };

        var configurations =
            new List<IAppDbContextModelConfiguration>();

        foreach (var assemblyName in assemblyNames)
        {
            var assembly = Assembly.Load(assemblyName);

            var types = assembly.GetTypes()
                .Where(type =>
                    !type.IsAbstract &&
                    !type.IsInterface &&
                    typeof(IAppDbContextModelConfiguration)
                        .IsAssignableFrom(type));

            foreach (var type in types)
            {
                if (Activator.CreateInstance(type)
                    is IAppDbContextModelConfiguration configuration)
                {
                    configurations.Add(configuration);
                }
            }
        }

        return configurations;
    }

    public class DesignTimeTenantContext : DispatchProxy
    {
        protected override object? Invoke(
            MethodInfo? targetMethod,
            object?[]? args)
        {
            if (targetMethod is null)
                return null;

            var returnType = targetMethod.ReturnType;

            return returnType == typeof(void)
                ? null
                : returnType.IsValueType
                    ? Activator.CreateInstance(returnType)
                    : null;
        }
    }
}
