
using Accounting.AccountsPayable.Domain.CreditNotes.Interfaces;
using Accounting.Application.Abstractions;

namespace Accounting.AccountsPayable.Application.CreditNotes.Services;

public sealed class SubmitSupplierCreditNoteForApprovalService
{
    private readonly ISupplierCreditNoteRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public SubmitSupplierCreditNoteForApprovalService(
        ISupplierCreditNoteRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid creditNoteId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (creditNoteId == Guid.Empty)
            throw new ArgumentException("Credit note ID is required.");

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var creditNote = await _repository.GetForUpdateAsync(
                creditNoteId,
                tenantId,
                companyId,
                ct);

            if (creditNote is null)
                throw new InvalidOperationException(
                    "Supplier credit note was not found.");

            creditNote.SubmitForApproval();

            await _repository.SaveChangesAsync(ct);

            return true;
        }, cancellationToken);
    }
}
