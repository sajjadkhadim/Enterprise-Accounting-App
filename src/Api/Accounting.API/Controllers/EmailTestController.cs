using Accounting.Application.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers;

[ApiController]
[Route("api/email-test")]
[Authorize]
public sealed class EmailTestController : ControllerBase
{
    private readonly IEmailSender _emailSender;

    public EmailTestController(IEmailSender emailSender)
    {
        _emailSender = emailSender;
    }

    [HttpPost]
    public async Task<IActionResult> SendTestEmail(
        [FromQuery] string recipient,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(recipient))
            return BadRequest("Recipient email is required.");

        await _emailSender.SendAsync(
            recipient,
            "Enterprise Accounting - SMTP Test",
            "<h2>Email configuration successful</h2><p>Your Gmail SMTP integration is working.</p>",
            true,
            cancellationToken);

        return Ok(new { message = "Test email sent successfully." });
    }
}