
namespace Accounting.CashManagement.Domain.Statements.Enums;

public enum BankStatementStatus
{
    Draft = 1,
    Imported = 2,
    Reconciled = 3,
    PartiallyReconciled = 4,
    Cancelled = 5
}
