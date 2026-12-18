using Accounting.Infrastructure;
using Accounting.Application;
using Accounting.GeneralLedger.Application;
using Accounting.GeneralLedger.Infrastructure;
using Accounting.AccountsPayable.Application;
using Accounting.AccountsPayable.Infrastructure;
using Accounting.API.Middleware;
using Accounting.Identity;
using Accounting.API.Authentication;
using Accounting.Identity.Seeding;
using Accounting.API.Seeding;
using Accounting.Identity.Authorization;
using Accounting.AccountsReceivable.Application;
using Accounting.AccountsReceivable.Infrastructure;
using Accounting.CashManagement.Application.DependencyInjection;
using Accounting.CashManagement.Infrastructure.DependencyInjection;
using Accounting.FixedAssets.Application.DependencyInjection;
using Accounting.FixedAssets.Infrastructure.DependencyInjection;
using Accounting.Inventory.Application;
using Accounting.Inventory.Infrastructure;
using Accounting.Purchasing.Application;
using Accounting.Purchasing.Infrastructure;
using Accounting.Notifications.Infrastructure;
using Accounting.API.Services.CashManagement;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.OperationFilter<Accounting.API.Swagger.CompanyHeaderOperationFilter>();
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.ParameterLocation.Header,
        Description = "Enter your JWT access token."
    });

    options.AddSecurityRequirement(document =>
        new Microsoft.OpenApi.OpenApiSecurityRequirement
        {
            [new Microsoft.OpenApi.OpenApiSecuritySchemeReference(
                "Bearer", document)] = []
        });
});

QuestPDF.Settings.License = LicenseType.Community;


builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddGeneralLedgerApplication();
builder.Services.AddGeneralLedgerInfrastructure();

builder.Services.AddAccountsPayableApplication();
builder.Services.AddAccountsPayableInfrastructure();

builder.Services.AddAccountsReceivableApplication();
builder.Services.AddAccountsReceivableInfrastructure();

builder.Services.AddCashManagementApplication();
builder.Services.AddCashManagementInfrastructure();

builder.Services.AddFixedAssetsApplication();
builder.Services.AddFixedAssetsInfrastructure(builder.Configuration);

builder.Services.AddInventoryApplication();
builder.Services.AddInventoryInfrastructure(builder.Configuration);

builder.Services.AddPurchasingApplication();
builder.Services.AddPurchasingInfrastructure();

builder.Services.AddNotificationsInfrastructure();

builder.Services.AddIdentityModule(builder.Configuration);

builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddScoped<PostMaintenanceVendorInvoiceCashTransactionService>();
// builder.Services.AddScoped<IDevelopmentSeedService, DevelopmentSeedServiceAdmin>();
builder.Services.AddScoped<IDevelopmentSeedService, DevelopmentSeedServiceReviewer>();

builder.Services.AddScoped<
    ITenantStatusService,
    TenantStatusService>();
    
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();


    using var scope = app.Services.CreateScope();

    var seedService = scope.ServiceProvider
        .GetRequiredService<IDevelopmentSeedService>();

    // await seedService.SeedAsync();
}

app.UseHttpsRedirection();
app.UseCors("AngularFrontend");
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
app.UseAuthentication();
app.UseMiddleware<TenantResolutionMiddleware>();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }