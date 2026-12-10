using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.Notifications.Application.DTOs;
using Accounting.Notifications.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Notifications;

[ApiController]
[Authorize]
[Route("api/notifications")]
public sealed class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;
    private readonly INotificationPreferenceService _preferenceService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public NotificationsController(
        INotificationService notificationService,
        INotificationPreferenceService preferenceService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _notificationService = notificationService;
        _preferenceService = preferenceService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyNotifications(
        [FromQuery] bool unreadOnly = false,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 20,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        var notifications = await _notificationService.GetUserNotificationsAsync(
            tenantId, companyId, userId, unreadOnly, skip, take, cancellationToken);

        return Ok(notifications);
    }

    [HttpPost("{notificationId:guid}/read")]
    public async Task<IActionResult> MarkAsRead(
        Guid notificationId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        try
        {
            await _notificationService.MarkAsReadAsync(
                tenantId, companyId, userId, notificationId, cancellationToken);

            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("preferences")]
    public async Task<IActionResult> UpdatePreference(
    UpdateNotificationPreferenceRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out _, out var userId))
            return Unauthorized();

        await _preferenceService.UpdateAsync(
            tenantId, userId, request, cancellationToken);

        return NoContent();
    }

    private bool TryGetContext(
        out Guid tenantId,
        out Guid companyId,
        out Guid userId)
    {
        tenantId = Guid.Empty;
        companyId = Guid.Empty;
        userId = Guid.Empty;

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return false;

        tenantId = _tenantContext.TenantId!.Value;
        companyId = _companyContext.CompanyId!.Value;

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(userIdClaim, out userId);
    }
}