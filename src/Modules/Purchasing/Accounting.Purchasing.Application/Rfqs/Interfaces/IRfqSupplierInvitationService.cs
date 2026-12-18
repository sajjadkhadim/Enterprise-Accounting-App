using Accounting.Purchasing.Application.Rfqs.DTOs;

namespace Accounting.Purchasing.Application.Rfqs.Interfaces;

public interface IRfqSupplierInvitationService
{
    Task<RfqSupplierInvitationResponse> InviteAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        InviteSupplierToRfqRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RfqSupplierInvitationResponse>> GetByRfqAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        CancellationToken cancellationToken = default);

    Task<RfqSupplierInvitationResponse> AcceptAsync(
        Guid tenantId,
        Guid companyId,
        Guid invitationId,
        string? notes = null,
        CancellationToken cancellationToken = default);

    Task<RfqSupplierInvitationResponse> DeclineAsync(
        Guid tenantId,
        Guid companyId,
        Guid invitationId,
        string? notes = null,
        CancellationToken cancellationToken = default);

    Task<RfqSupplierInvitationResponse> WithdrawAsync(
        Guid tenantId,
        Guid companyId,
        Guid invitationId,
        CancellationToken cancellationToken = default);
}