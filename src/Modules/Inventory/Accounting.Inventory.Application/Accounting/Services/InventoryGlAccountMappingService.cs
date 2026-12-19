using Accounting.Domain.ChartOfAccounts.Enums;
using Accounting.GeneralLedger.Domain.Common.Interfaces;
using Accounting.Inventory.Application.Accounting.DTOs;
using Accounting.Inventory.Application.Accounting.Interfaces;
using Accounting.Inventory.Domain.Accounting.Entities;
using Accounting.Inventory.Domain.Accounting.Interfaces;

namespace Accounting.Inventory.Application.Accounting.Services;

public sealed class InventoryGlAccountMappingService
    : IInventoryGlAccountMappingService
{
    private readonly IInventoryGlAccountMappingRepository _mappingRepository;
    private readonly IInventoryAccountingBookRepository _accountingBookRepository;
    private readonly IJournalAccountValidator _accountValidator;

    public InventoryGlAccountMappingService(
        IInventoryGlAccountMappingRepository mappingRepository,
        IInventoryAccountingBookRepository accountingBookRepository,
        IJournalAccountValidator accountValidator)
    {
        _mappingRepository = mappingRepository;
        _accountingBookRepository = accountingBookRepository;
        _accountValidator = accountValidator;
    }

    public async Task<InventoryGlAccountMappingResponse> SaveAsync(
        Guid tenantId,
        Guid companyId,
        SaveInventoryGlAccountMappingRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (tenantId == Guid.Empty || companyId == Guid.Empty)
            throw new ArgumentException("Tenant and company are required.");

        var bookIsValid =
            await _accountingBookRepository.IsActiveForCompanyAsync(
                tenantId, companyId, request.AccountingBookId, cancellationToken);

        if (!bookIsValid)
            throw new InvalidOperationException(
                "The accounting book was not found, is inactive, or does not belong to this company.");

        await ValidateAccountAsync(request.InventoryAssetAccountId,
            AccountCategory.CurrentAsset, "Inventory Asset");

        await ValidateAccountAsync(request.CostOfGoodsSoldAccountId,
            AccountCategory.CostOfSales, "Cost of Goods Sold");

        await ValidateAccountAsync(request.GoodsReceivedNotInvoicedAccountId,
            AccountCategory.CurrentLiability, "Goods Received Not Invoiced");

        await ValidateAccountAsync(request.InventoryAdjustmentGainAccountId,
            AccountCategory.OperatingRevenue, "Inventory Adjustment Gain");

        await ValidateAccountAsync(request.InventoryAdjustmentLossAccountId,
            AccountCategory.OperatingExpense, "Inventory Adjustment Loss");

        await ValidateAccountAsync(request.OpeningBalanceClearingAccountId,
            AccountCategory.Equity, "Opening Balance Clearing");

        await ValidateAccountAsync(request.PurchaseReturnClearingAccountId,
            AccountCategory.CurrentLiability,"Purchase Return Clearing");

        var mapping = await _mappingRepository.GetByAccountingBookAsync(
            tenantId, companyId, request.AccountingBookId, cancellationToken);

        if (mapping is null)
        {
            mapping = new InventoryGlAccountMapping(
                tenantId,
                companyId,
                request.AccountingBookId,
                request.InventoryAssetAccountId,
                request.CostOfGoodsSoldAccountId,
                request.GoodsReceivedNotInvoicedAccountId,
                request.InventoryAdjustmentGainAccountId,
                request.InventoryAdjustmentLossAccountId,
                request.OpeningBalanceClearingAccountId,
                request.PurchaseReturnClearingAccountId);

            await _mappingRepository.AddAsync(mapping, cancellationToken);
        }
        else
        {
            mapping.UpdateAccounts(
                request.InventoryAssetAccountId,
                request.CostOfGoodsSoldAccountId,
                request.GoodsReceivedNotInvoicedAccountId,
                request.InventoryAdjustmentGainAccountId,
                request.InventoryAdjustmentLossAccountId,
                request.OpeningBalanceClearingAccountId,
                request.PurchaseReturnClearingAccountId);

            if (!mapping.IsActive)
                mapping.Activate();
        }

        await _mappingRepository.SaveChangesAsync(cancellationToken);

        return MapResponse(mapping);

        async Task ValidateAccountAsync(
            Guid accountId,
            AccountCategory category,
            string accountName)
        {
            var isValid = await _accountValidator.IsValidPostingAccountOfCategoryAsync(
                tenantId,
                companyId,
                request.AccountingBookId,
                accountId,
                category,
                cancellationToken);

            if (!isValid)
                throw new InvalidOperationException(
                    $"{accountName} must be an active posting account in the selected accounting book with category {category}.");
        }
    }

    public async Task<InventoryGlAccountMappingResponse?> GetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        var mapping = await _mappingRepository.GetByAccountingBookAsync(
            tenantId, companyId, accountingBookId, cancellationToken);

        return mapping is null ? null : MapResponse(mapping);
    }

    public async Task DeactivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        var mapping = await _mappingRepository.GetByAccountingBookAsync(
            tenantId, companyId, accountingBookId, cancellationToken);

        if (mapping is null)
            throw new InvalidOperationException("Inventory GL account mapping was not found.");

        mapping.Deactivate();

        await _mappingRepository.SaveChangesAsync(cancellationToken);
    }

    private static InventoryGlAccountMappingResponse MapResponse(
        InventoryGlAccountMapping mapping)
    {
        return new InventoryGlAccountMappingResponse
        {
            Id = mapping.Id,
            CompanyId = mapping.CompanyId,
            AccountingBookId = mapping.AccountingBookId,
            InventoryAssetAccountId = mapping.InventoryAssetAccountId,
            CostOfGoodsSoldAccountId = mapping.CostOfGoodsSoldAccountId,
            GoodsReceivedNotInvoicedAccountId = mapping.GoodsReceivedNotInvoicedAccountId,
            InventoryAdjustmentGainAccountId = mapping.InventoryAdjustmentGainAccountId,
            InventoryAdjustmentLossAccountId = mapping.InventoryAdjustmentLossAccountId,
            OpeningBalanceClearingAccountId = mapping.OpeningBalanceClearingAccountId,
            PurchaseReturnClearingAccountId = mapping.PurchaseReturnClearingAccountId,
            IsActive = mapping.IsActive,
            CreatedAtUtc = mapping.CreatedAtUtc,
            UpdatedAtUtc = mapping.UpdatedAtUtc
        };
    }
}