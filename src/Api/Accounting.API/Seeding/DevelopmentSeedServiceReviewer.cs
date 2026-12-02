
using Accounting.Domain.Tenancy.Entities;
using Accounting.Identity.Entities;
using Accounting.Identity.Persistence;
using Accounting.Identity.Seeding;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Accounting.API.Seeding;

public sealed class DevelopmentSeedServiceReviewer : IDevelopmentSeedService
{
    private readonly AppDbContext _appDbContext;
    private readonly IdentityDbContext _identityDbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;

    public DevelopmentSeedServiceReviewer(
        AppDbContext appDbContext,
        IdentityDbContext identityDbContext,
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration)
    {
        _appDbContext = appDbContext;
        _identityDbContext = identityDbContext;
        _userManager = userManager;
        _configuration = configuration;
    }

    public async Task SeedAsync(
        CancellationToken cancellationToken = default)
    {
        var tenantName = _configuration["Seed:TenantName"]
            ?? throw new InvalidOperationException(
                "Seed:TenantName is missing.");

        var tenantCode = _configuration["Seed:TenantCode"]
            ?? throw new InvalidOperationException(
                "Seed:TenantCode is missing.");

        var tenant = await _appDbContext.Tenants
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(
                x => x.Code == tenantCode.ToUpperInvariant(),
                cancellationToken);

        if (tenant is null)
        {
            tenant = new Tenant(tenantName, tenantCode);

            await _appDbContext.Tenants.AddAsync(
                tenant, cancellationToken);

            await _appDbContext.SaveChangesAsync(
                cancellationToken);
        }

        await CreateDevelopmentUserAsync(
            "Seed:UserEmail",
            "Seed:UserPassword",
            "Development",
            "Administrator",
            "TenantAdmin",
            tenant.Id,
            cancellationToken);

        await CreateDevelopmentUserAsync(
            "Seed:ReviewerEmail",
            "Seed:ReviewerPassword",
            "Development",
            "Reviewer",
            "TenantAdmin",
            tenant.Id,
            cancellationToken);
    }

    private async Task CreateDevelopmentUserAsync(
        string emailConfigurationKey,
        string passwordConfigurationKey,
        string firstName,
        string lastName,
        string membershipRole,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var email = _configuration[emailConfigurationKey]
            ?? throw new InvalidOperationException(
                $"{emailConfigurationKey} is missing.");

        var password = _configuration[passwordConfigurationKey]
            ?? throw new InvalidOperationException(
                $"{passwordConfigurationKey} is missing.");

        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = new ApplicationUser(
                email,
                firstName,
                lastName);

            user.LockoutEnabled = true;

            var result = await _userManager.CreateAsync(
                user, password);

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    result.Errors.Select(x => x.Description));

                throw new InvalidOperationException(
                    $"Development user creation failed for {email}: {errors}");
            }
        }

        var membershipExists =
            await _identityDbContext.TenantMemberships
                .AnyAsync(
                    x => x.UserId == user.Id
                         && x.TenantId == tenantId,
                    cancellationToken);

        if (!membershipExists)
        {
            var membership = new TenantMembership(
                user.Id,
                tenantId,
                membershipRole);

            await _identityDbContext.TenantMemberships.AddAsync(
                membership, cancellationToken);

            await _identityDbContext.SaveChangesAsync(
                cancellationToken);
        }
    }
}
