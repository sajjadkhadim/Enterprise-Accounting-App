
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class RejectBankStatementReviewService
{
    private readonly IBankStatementRepository _statementRepository;
    private readonly IBankStatementReviewRepository _reviewRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public RejectBankStatementReviewService(
        IBankStatementRepository statementRepository,
        IBankStatementReviewRepository reviewRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _statementRepository = statementRepository;
        _reviewRepository = reviewRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<BankStatementReviewResponse> ExecuteAsync(
        Guid statementId,
        RejectBankStatementReviewRequest request,
        Guid reviewedByUserId,
        CancellationToken cancellationToken = default)
    {
        if (statementId == Guid.Empty)
            throw new ArgumentException("Bank statement ID is required.");

        if (reviewedByUserId == Guid.Empty)
            throw new ArgumentException("Reviewer user ID is required.");

        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Reason))
            throw new ArgumentException("Rejection reason is required.");

        if (request.Reason.Trim().Length > 500)
            throw new ArgumentException(
                "Rejection reason cannot exceed 500 characters.");

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts are required.");

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var tenantId = _tenantContext.TenantId!.Value;
            var companyId = _companyContext.CompanyId!.Value;

            var statement = await _statementRepository.GetForUpdateAsync(
                statementId,
                tenantId,
                companyId,
                ct);

            if (statement is null)
                throw new KeyNotFoundException("Bank statement was not found.");

            if (statement.Status != BankStatementStatus.Reconciled)
                throw new InvalidOperationException(
                    "Only fully reconciled bank statements can be reviewed.");

            var review = await _reviewRepository.GetForUpdateAsync(
                statementId,
                tenantId,
                companyId,
                ct);

            if (review is null)
                throw new KeyNotFoundException(
                    "Bank statement review assignment was not found.");

            review.Reject(reviewedByUserId, request.Reason);

            var history = new BankStatementReviewHistory(
                tenantId,
                companyId,
                statement.AccountingBookId,
                statement.Id,
                BankStatementReviewAction.Rejected,
                reviewedByUserId,
                reason: request.Reason);

            await _reviewRepository.AddHistoryAsync(history, ct);
            await _reviewRepository.SaveChangesAsync(ct);

            return new BankStatementReviewResponse(
                review.BankStatementId,
                review.AssignedReviewerUserId,
                review.AssignedByUserId,
                review.AssignedAtUtc,
                review.Status,
                review.SubmittedByUserId,
                review.SubmittedAtUtc,
                review.ReviewedByUserId,
                review.ReviewedAtUtc,
                review.RejectionReason);
        }, cancellationToken);
    }
}
