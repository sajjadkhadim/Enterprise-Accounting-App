
using Accounting.AccountsReceivable.Application.Customers.DTOs;
using Accounting.AccountsReceivable.Application.Customers.Services;
using Accounting.AccountsReceivable.Domain.Customers.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.AccountsReceivable;

[ApiController]
[Authorize]
[Route("api/accounts-receivable/customers")]
public sealed class CustomersController : ControllerBase
{
    private readonly CreateCustomerService _createCustomerService;
    private readonly CustomerInquiryService _customerInquiryService;

    public CustomersController(
        CreateCustomerService createCustomerService,
        CustomerInquiryService customerInquiryService)
    {
        _createCustomerService = createCustomerService;
        _customerInquiryService = customerInquiryService;
    }

    [HttpPost]
    public async Task<ActionResult<CustomerResponse>> Create(
        [FromBody] CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createCustomerService.ExecuteAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { customerId = result.Id },
            result);
    }

    [HttpGet("{customerId:guid}")]
    public async Task<ActionResult<CustomerResponse>> GetById(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        var result = await _customerInquiryService.GetByIdAsync(
            customerId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? searchTerm,
        [FromQuery] CustomerStatus? status,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await _customerInquiryService.SearchAsync(
            searchTerm,
            status,
            pageNumber,
            pageSize,
            cancellationToken);

        return Ok(new
        {
            result.TotalCount,
            result.Items
        });
    }
}
