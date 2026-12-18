
using Accounting.AccountsPayable.Domain.Suppliers.Repositories;
using Accounting.Purchasing.Application.Rfqs.DTOs;
using Accounting.Purchasing.Application.Rfqs.Interfaces;
using Accounting.Purchasing.Domain.Rfqs.Entities;
using Accounting.Purchasing.Domain.Rfqs.Enums;
using Accounting.Purchasing.Domain.Rfqs.Interfaces;

namespace Accounting.Purchasing.Application.Rfqs.Services;

public sealed class RfqSupplierInvitationService
    : IRfqSupplierInvitationService
{
    private readonly IRfqSupplierInvitationRepository _invitationRepository;
    private readonly IRequestForQuotationRepository _rfqRepository;
    private readonly ISupplierRepository _supplierRepository;

    public RfqSupplierInvitationService(
        IRfqSupplierInvitationRepository invitationRepository,
        IRequestForQuotationRepository rfqRepository,
        ISupplierRepository supplierRepository)
    {
        _invitationRepository = invitationRepository;
        _rfqRepository = rfqRepository;
        _supplierRepository = supplierRepository;
    }

    public async Task<RfqSupplierInvitationResponse> InviteAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        InviteSupplierToRfqRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.SupplierId == Guid.Empty)
            throw new ArgumentException("Supplier is required.");

        var rfq = await _rfqRepository.GetByIdAsync(
            tenantId, companyId, rfqId, cancellationToken)
            ?? throw new KeyNotFoundException("RFQ was not found.");

        if (rfq.Status != RfqStatus.Published)
            throw new InvalidOperationException(
                "Suppliers can only be invited to published RFQs.");

        var supplier = await _supplierRepository.GetByIdAsync(
            request.SupplierId, tenantId, companyId, cancellationToken);

        if (supplier is null)
            throw new KeyNotFoundException("Supplier was not found.");

        if (await _invitationRepository.ExistsAsync(
            tenantId, companyId, rfqId, request.SupplierId, cancellationToken))
        {
            throw new InvalidOperationException(
                "This supplier has already been invited to the RFQ.");
        }

        var invitation = new RfqSupplierInvitation(
            tenantId, companyId, rfqId, request.SupplierId);

        await _invitationRepository.AddAsync(invitation, cancellationToken);
        await _invitationRepository.SaveChangesAsync(cancellationToken);

        return Map(invitation);
    }

    public async Task<IReadOnlyList<RfqSupplierInvitationResponse>> GetByRfqAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        CancellationToken cancellationToken = default)
    {
        var rfq = await _rfqRepository.GetByIdAsync(
            tenantId, companyId, rfqId, cancellationToken);

        if (rfq is null)
            throw new KeyNotFoundException("RFQ was not found.");

        var invitations = await _invitationRepository.GetByRfqAsync(
            tenantId, companyId, rfqId, cancellationToken);

        return invitations.Select(Map).ToList();
    }

    public Task<RfqSupplierInvitationResponse> AcceptAsync(
        Guid tenantId,
        Guid companyId,
        Guid invitationId,
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        return UpdateInvitationAsync(
            tenantId, companyId, invitationId,
            invitation => invitation.Accept(notes), cancellationToken);
    }

    public Task<RfqSupplierInvitationResponse> DeclineAsync(
        Guid tenantId,
        Guid companyId,
        Guid invitationId,
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        return UpdateInvitationAsync(
            tenantId, companyId, invitationId,
            invitation => invitation.Decline(notes), cancellationToken);
    }

    public Task<RfqSupplierInvitationResponse> WithdrawAsync(
        Guid tenantId,
        Guid companyId,
        Guid invitationId,
        CancellationToken cancellationToken = default)
    {
        return UpdateInvitationAsync(
            tenantId, companyId, invitationId,
            invitation => invitation.Withdraw(), cancellationToken);
    }

    private async Task<RfqSupplierInvitationResponse> UpdateInvitationAsync(
        Guid tenantId,
        Guid companyId,
        Guid invitationId,
        Action<RfqSupplierInvitation> update,
        CancellationToken cancellationToken)
    {
        var invitation = await _invitationRepository.GetByIdAsync(
            tenantId, companyId, invitationId, cancellationToken)
            ?? throw new KeyNotFoundException("Supplier invitation was not found.");

        update(invitation);

        await _invitationRepository.SaveChangesAsync(cancellationToken);

        return Map(invitation);
    }

    private static RfqSupplierInvitationResponse Map(
        RfqSupplierInvitation invitation)
    {
        return new RfqSupplierInvitationResponse
        {
            Id = invitation.Id,
            CompanyId = invitation.CompanyId,
            RequestForQuotationId = invitation.RequestForQuotationId,
            SupplierId = invitation.SupplierId,
            Status = invitation.Status.ToString(),
            InvitedAtUtc = invitation.InvitedAtUtc,
            RespondedAtUtc = invitation.RespondedAtUtc,
            ResponseNotes = invitation.ResponseNotes
        };
    }
}
