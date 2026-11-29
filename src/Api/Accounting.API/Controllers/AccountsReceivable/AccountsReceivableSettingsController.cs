
using Accounting.AccountsReceivable.Application.Settings.DTOs;
using Accounting.AccountsReceivable.Application.Settings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.AccountsReceivable;

[Authorize]
[ApiController]
[Route("api/accounts-receivable/settings")]
public class AccountsReceivableSettingsController : ControllerBase
{
    private readonly ConfigureAccountsReceivableSettingsService _configureService;
    private readonly AccountsReceivableSettingsInquiryService _inquiryService;

    public AccountsReceivableSettingsController(
        ConfigureAccountsReceivableSettingsService configureService,
        AccountsReceivableSettingsInquiryService inquiryService)
    {
        _configureService = configureService;
        _inquiryService = inquiryService;
    }

    [HttpPost]
    public async Task<IActionResult> Configure(
        [FromBody] ConfigureAccountsReceivableSettingsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _configureService.ExecuteAsync(
            request,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{accountingBookId:guid}")]
    public async Task<IActionResult> Get(
        Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        var result = await _inquiryService.GetAsync(
            accountingBookId,
            cancellationToken);

        return Ok(result);
    }
}
