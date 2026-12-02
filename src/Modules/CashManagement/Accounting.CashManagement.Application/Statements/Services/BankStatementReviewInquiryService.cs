
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class BankStatementReviewInquiryService
{
    private readonly IBankStatementReviewRepository _reviewRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankStatementReviewInquiryService(
        IBankStatementReviewRepository reviewRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _reviewRepository = reviewRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<BankStatementReviewResponse?> GetByStatementIdAsync(
        Guid statementId,
        CancellationToken cancellationToken = default)
    {
        if (statementId == Guid.Empty)
            throw new ArgumentException("Bank statement ID is required.");

        EnsureContext();

        var review = await _reviewRepository.GetByStatementIdAsync(
            statementId,
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            cancellationToken);

        return review is null ? null : Map(review);
    }

    public async Task<IReadOnlyList<BankStatementReviewResponse>>
        GetPendingApprovalAsync(
            Guid accountingBookId,
            Guid? reviewerUserId = null,
            CancellationToken cancellationToken = default)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (reviewerUserId == Guid.Empty)
            throw new ArgumentException("Reviewer user ID is invalid.");

        EnsureContext();

        var reviews = await _reviewRepository.GetPendingApprovalAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            reviewerUserId,
            cancellationToken);

        return reviews.Select(Map).ToList();
    }

    public async Task<IReadOnlyList<BankStatementReviewHistoryResponse>>
        GetHistoryAsync(
            Guid statementId,
            CancellationToken cancellationToken = default)
    {
        if (statementId == Guid.Empty)
            throw new ArgumentException("Bank statement ID is required.");

        EnsureContext();

        var history = await _reviewRepository.GetHistoryAsync(
            statementId,
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            cancellationToken);

        return history.Select(x => new BankStatementReviewHistoryResponse(
            x.Id,
            x.Action,
            x.PreviousReviewerUserId,
            x.NewReviewerUserId,
            x.PerformedByUserId,
            x.PerformedAtUtc,
            x.Reason)).ToList();
    }

    private void EnsureContext()
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts are required.");
    }

    private static BankStatementReviewResponse Map(
        Domain.Statements.Entities.BankStatementReview review)
    {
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
    }
}
