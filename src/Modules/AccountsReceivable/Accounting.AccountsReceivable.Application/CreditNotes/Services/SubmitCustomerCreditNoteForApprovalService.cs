using Accounting.AccountsReceivable.Domain.CreditNotes.Enums;
using Accounting.AccountsReceivable.Domain.CreditNotes.Interfaces;
using Accounting.Application.Abstractions;

namespace Accounting.AccountsReceivable.Application.CreditNotes.Services;

public class SubmitCustomerCreditNoteForApprovalService
{
    private readonly ICustomerCreditNoteRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public SubmitCustomerCreditNoteForApprovalService(
        ICustomerCreditNoteRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(
        Guid creditNoteId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var creditNote = await _repository.GetForUpdateAsync(
                    creditNoteId,
                    tenantId,
                    companyId,
                    ct);

                if (creditNote is null)
                    throw new InvalidOperationException(
                        "Customer credit note was not found.");

                if (creditNote.Status != CustomerCreditNoteStatus.Draft)
                    throw new InvalidOperationException(
                        "Only draft credit notes can be submitted.");

                creditNote.SubmitForApproval();

                await _repository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }
}