# Login
{
  "email": "admin@development.local",
  "password": "DevAdmin2026!StrongPassword",
  "tenantId": "229051b8-dfbd-4286-8de0-7bb9849ffc73"
}
# Source Company
{
  "name": "Demo Trading LLC",
  "code": "DEMO",
  "legalName": "Demo Trading Limited Liability Company",
  "countryCode": "AE",
  "baseCurrencyCode": "AED"
}
{
  "id": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "name": "Demo Trading LLC",
  "code": "DEMO",
  "legalName": "Demo Trading Limited Liability Company",
  "countryCode": "AE",
  "baseCurrencyCode": "AED",
  "isActive": true
}
# Source Accounting Book
{
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "name": "Main Financial Book",
  "code": "MAIN",
  "accountingBasis": "Accrual",
  "currencyCode": "AED"
}
{
  "id": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "name": "Main Financial Book",
  "code": "MAIN",
  "accountingBasis": "Accrual",
  "currencyCode": "AED",
  "isActive": true,
  "createdAtUtc": "2026-11-26T09:05:29.0257904Z"
}
#  Destination Company
{
  "name": "Test Subsidiary",
  "code": "TEST-SUB",
  "legalName": "Test Subsidiary LLC",
  "countryCode": "AE",
  "baseCurrencyCode": "AED"
}
{
  "id": "1142aec1-0efb-4490-b10e-46254761f9b8",
  "name": "Test Subsidiary",
  "code": "TEST-SUB",
  "legalName": "Test Subsidiary LLC",
  "countryCode": "AE",
  "baseCurrencyCode": "AED",
  "isActive": true
}
#  Destination Accounting Book
{
  "companyId": "1142aec1-0efb-4490-b10e-46254761f9b8",
  "name": "Main Financial Book",
  "code": "MAIN",
  "accountingBasis": "Accrual",
  "currencyCode": "AED"
}
{
  "id": "03b220c6-7e93-4bc7-a7eb-9d8c98063a47",
  "companyId": "1142aec1-0efb-4490-b10e-46254761f9b8",
  "name": "Main Financial Book",
  "code": "MAIN",
  "accountingBasis": "Accrual",
  "currencyCode": "AED",
  "isActive": true,
  "createdAtUtc": "2026-12-02T10:42:36.4703793Z"
}
# COA Main for Source Company 
{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "name": "Main Chart of Accounts",
  "code": "COA-MAIN",
  "description": "Primary chart of accounts for Demo Trading LLC"
}
{
  "id": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "name": "Main Chart of Accounts",
  "code": "COA-MAIN",
  "description": "Primary chart of accounts for Demo Trading LLC",
  "isActive": true,
  "createdAtUtc": "2026-11-26T09:06:52.3122197Z"
}
# COA Main for Destination Company
{
  "accountingBookId": "03b220c6-7e93-4bc7-a7eb-9d8c98063a47",
  "name": "Main Chart of Accounts",
  "code": "COA-MAIN",
  "description": "Primary chart of accounts for Test Subsidiary LLC"
}
{
  "id": "0a7dee39-e04e-45c6-beaf-ba3d46c2f6ad",
  "accountingBookId": "03b220c6-7e93-4bc7-a7eb-9d8c98063a47",
  "name": "Main Chart of Accounts",
  "code": "COA-MAIN",
  "description": "Primary chart of accounts for Test Subsidiary LLC",
  "isActive": true,
  "createdAtUtc": "2026-12-03T06:03:05.4306628Z"
}
# Account
{
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "1000",
  "name": "Cash and Cash Equivalents",
  "accountType": 1,
  "accountCategory": 1,
  "level": 1,
  "isPostingAllowed": false
}
{
  "id": "9a8221c2-9abd-4f1e-b7ca-7a2f60bfdb34",
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "1000",
  "name": "Cash and Cash Equivalents",
  "accountType": 1,
  "accountCategory": 1,
  "cashFlowCategory": 4,
  "isCashOrCashEquivalent": false,
  "isPostingAllowed": false,
  "isActive": true,
  "level": 1,
  "createdAtUtc": "2026-11-26T09:08:27.39425Z"
}
# 1001
{
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": "9a8221c2-9abd-4f1e-b7ca-7a2f60bfdb34",
  "code": "1001",
  "name": "Cash on Hand",
  "accountType": 1,
  "accountCategory": 1,
  "level": 2,
  "isPostingAllowed": true
}
{
  "id": "6c910eab-b841-41b5-8b58-450a951ac94e",
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": "9a8221c2-9abd-4f1e-b7ca-7a2f60bfdb34",
  "code": "1001",
  "name": "Cash on Hand",
  "accountType": 1,
  "accountCategory": 1,
  "cashFlowCategory": 4,
  "isCashOrCashEquivalent": false,
  "isPostingAllowed": true,
  "isActive": true,
  "level": 2,
  "createdAtUtc": "2026-11-26T09:11:00.673195Z"
}
# PUT /api/accounts/6c910eab-b841-41b5-8b58-450a951ac94e
{
  "cashFlowCategory": 1,
  "isCashOrCashEquivalent": true
}
{
  "id": "6c910eab-b841-41b5-8b58-450a951ac94e",
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": "9a8221c2-9abd-4f1e-b7ca-7a2f60bfdb34",
  "code": "1001",
  "name": "Cash on Hand",
  "accountType": 1,
  "accountCategory": 1,
  "cashFlowCategory": 1,
  "isCashOrCashEquivalent": true,
  "isPostingAllowed": true,
  "isActive": true,
  "level": 2,
  "createdAtUtc": "2026-11-26T09:11:00.673195Z"
}
# 3000
{
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "3000",
  "name": "Equity",
  "accountType": 3,
  "accountCategory": 5,
  "level": 1,
  "isPostingAllowed": false
}
{
  "id": "5041b501-99dc-42fd-b981-b0e15fd9d7f9",
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "3000",
  "name": "Equity",
  "accountType": 3,
  "accountCategory": 5,
  "cashFlowCategory": 4,
  "isCashOrCashEquivalent": false,
  "isPostingAllowed": false,
  "isActive": true,
  "level": 1,
  "createdAtUtc": "2026-11-26T12:50:38.744478Z"
}
# 3100
{
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": "5041b501-99dc-42fd-b981-b0e15fd9d7f9",
  "code": "3100",
  "name": "Retained Earnings",
  "accountType": 3,
  "accountCategory": 5,
  "level": 2,
  "isPostingAllowed": true
}
{
  "id": "a29b58b2-54f5-4748-866f-582e5aef8d58",
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": "5041b501-99dc-42fd-b981-b0e15fd9d7f9",
  "code": "3100",
  "name": "Retained Earnings",
  "accountType": 3,
  "accountCategory": 5,
  "cashFlowCategory": 4,
  "isCashOrCashEquivalent": false,
  "isPostingAllowed": true,
  "isActive": true,
  "level": 2,
  "createdAtUtc": "2026-11-26T12:52:19.81016Z"
}
# POST /api/general-ledger/fiscal-periods
{
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "name": "FY 2026",
  "startDate": "2026-01-01",
  "endDate": "2026-12-31"
}
{
  "id": "d8b7acbc-9616-4a27-a5dd-508cbaa483bb",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "name": "FY 2026",
  "startDate": "2026-01-01",
  "endDate": "2026-12-31",
  "status": 1
}
# 4000
{
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "4000",
  "name": "Revenue",
  "accountType": 4,
  "accountCategory": 6,
  "level": 1,
  "isPostingAllowed": false
}
{
  "id": "cbe0f234-6c36-46f0-b73a-6f011fca0f48",
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "4000",
  "name": "Revenue",
  "accountType": 4,
  "accountCategory": 6,
  "cashFlowCategory": 4,
  "isCashOrCashEquivalent": false,
  "isPostingAllowed": false,
  "isActive": true,
  "level": 1,
  "createdAtUtc": "2026-11-26T13:26:19.030574Z"
}
# 4100
{
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": "cbe0f234-6c36-46f0-b73a-6f011fca0f48",
  "code": "4100",
  "name": "Sales Revenue",
  "accountType": 4,
  "accountCategory": 6,
  "level": 2,
  "isPostingAllowed": true
}
{
  "id": "241c8e09-f2fc-4375-a4fa-172364139bb9",
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": "cbe0f234-6c36-46f0-b73a-6f011fca0f48",
  "code": "4100",
  "name": "Sales Revenue",
  "accountType": 4,
  "accountCategory": 6,
  "cashFlowCategory": 4,
  "isCashOrCashEquivalent": false,
  "isPostingAllowed": true,
  "isActive": true,
  "level": 2,
  "createdAtUtc": "2026-11-26T13:27:39.851912Z"
}
# 5000
{
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "5000",
  "name": "Expenses",
  "accountType": 5,
  "accountCategory": 9,
  "level": 1,
  "isPostingAllowed": false
}
{
  "id": "3093f477-911f-459c-b930-cd41571534dc",
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "5000",
  "name": "Expenses",
  "accountType": 5,
  "accountCategory": 9,
  "cashFlowCategory": 4,
  "isCashOrCashEquivalent": false,
  "isPostingAllowed": false,
  "isActive": true,
  "level": 1,
  "createdAtUtc": "2026-11-26T13:31:32.752119Z"
}
# 5100
{
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": "3093f477-911f-459c-b930-cd41571534dc",
  "code": "5100",
  "name": "Operating Expenses",
  "accountType": 5,
  "accountCategory": 9,
  "level": 2,
  "isPostingAllowed": true
}
{
  "id": "8839f829-7f51-4e0b-bc0c-a76f57e0ad6b",
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": "3093f477-911f-459c-b930-cd41571534dc",
  "code": "5100",
  "name": "Operating Expenses",
  "accountType": 5,
  "accountCategory": 9,
  "cashFlowCategory": 4,
  "isCashOrCashEquivalent": false,
  "isPostingAllowed": true,
  "isActive": true,
  "level": 2,
  "createdAtUtc": "2026-11-26T13:34:31.875985Z"
}
# 1000 AED - Create Journal
{
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "journalNumber": "TEST-REV-2026-001",
  "description": "Test sales revenue transaction",
  "journalDate": "2026-11-26",
  "journalType": 2,
  "journalSource": 1,
  "lines": [
    {
      "accountId": "6c910eab-b841-41b5-8b58-450a951ac94e",
      "description": "Cash received from sales",
      "debit": 1000,
      "credit": 0,
      "currencyCode": "AED",
      "cashFlowActivity": 1
    },
    {
      "accountId": "241c8e09-f2fc-4375-a4fa-172364139bb9",
      "description": "Sales revenue earned",
      "debit": 0,
      "credit": 1000,
      "currencyCode": "AED",
      "cashFlowActivity": 1
    }
  ]
}
{
  "id": "b591795d-c925-4b19-ad46-81ecaa3c1e89"
}
# 600 AED - Journal Create
{
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "journalNumber": "TEST-EXP-2026-001",
  "description": "Test operating expense payment",
  "journalDate": "2026-11-26",
  "journalType": 1,
  "journalSource": 1,
  "lines": [
    {
      "accountId": "8839f829-7f51-4e0b-bc0c-a76f57e0ad6b",
      "description": "Operating expenses paid",
      "debit": 600,
      "credit": 0,
      "currencyCode": "AED",
      "cashFlowActivity": 1
    },
    {
      "accountId": "6c910eab-b841-41b5-8b58-450a951ac94e",
      "description": "Cash paid for operating expenses",
      "debit": 0,
      "credit": 600,
      "currencyCode": "AED",
      "cashFlowActivity": 1
    }
  ]
}
{
  "id": "3747eeb3-648a-48bf-9f86-b7a31d483ead"
}

# /api/general-ledger/reports/trial-balance?companyId=f5748c06-d9a8-48ab-97bd-0b22d2718ef0&accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775&fiscalPeriodId=d8b7acbc-9616-4a27-a5dd-508cbaa483bb&currencyCode=AED

{
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "fiscalPeriodId": "d8b7acbc-9616-4a27-a5dd-508cbaa483bb",
  "currencyCode": "AED",
  "lines": [
    {
      "accountId": "241c8e09-f2fc-4375-a4fa-172364139bb9",
      "accountCode": "4100",
      "accountName": "Sales Revenue",
      "openingDebit": 0,
      "openingCredit": 0,
      "periodDebit": 0,
      "periodCredit": 1000,
      "closingDebit": 0,
      "closingCredit": 1000,
      "currencyCode": "AED",
      "accountType": "Revenue",
      "accountCategory": "OperatingRevenue"
    },
    {
      "accountId": "6c910eab-b841-41b5-8b58-450a951ac94e",
      "accountCode": "1001",
      "accountName": "Cash on Hand",
      "openingDebit": 0,
      "openingCredit": 0,
      "periodDebit": 1000,
      "periodCredit": 600,
      "closingDebit": 400,
      "closingCredit": 0,
      "currencyCode": "AED",
      "accountType": "Asset",
      "accountCategory": "CurrentAsset"
    },
    {
      "accountId": "8839f829-7f51-4e0b-bc0c-a76f57e0ad6b",
      "accountCode": "5100",
      "accountName": "Operating Expenses",
      "openingDebit": 0,
      "openingCredit": 0,
      "periodDebit": 600,
      "periodCredit": 0,
      "closingDebit": 600,
      "closingCredit": 0,
      "currencyCode": "AED",
      "accountType": "Expense",
      "accountCategory": "OperatingExpense"
    }
  ],
  "totalOpeningDebit": 0,
  "totalOpeningCredit": 0,
  "totalPeriodDebit": 1600,
  "totalPeriodCredit": 1600,
  "totalClosingDebit": 1000,
  "totalClosingCredit": 1000,
  "isOpeningBalanced": true,
  "isPeriodBalanced": true,
  "isClosingBalanced": true
}

# Year-End-Closing
fiscal_id: d8b7acbc-9616-4a27-a5dd-508cbaa483bb
retrival_id: a29b58b2-54f5-4748-866f-582e5aef8d58

{
  "message": "Year-end closing journals generated successfully.",
  "fiscalPeriodId": "d8b7acbc-9616-4a27-a5dd-508cbaa483bb",
  "journalCount": 1,
  "journalEntryIds": [
    "fbdc120b-0e10-4b92-9262-2671c8eba3b3"
  ],
  "status": "Draft"
}

# GET /api/general-ledger/reports/trial-balance
Use:
- companyId: f5748c06-d9a8-48ab-97bd-0b22d2718ef0
- accountingBookId: a58e9953-c92c-4678-bcfd-d427aac0f775
- fiscalPeriodId: d8b7acbc-9616-4a27-a5dd-508cbaa483bb
- currencyCode: AED

{
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "fiscalPeriodId": "d8b7acbc-9616-4a27-a5dd-508cbaa483bb",
  "currencyCode": "AED",
  "lines": [
    {
      "accountId": "241c8e09-f2fc-4375-a4fa-172364139bb9",
      "accountCode": "4100",
      "accountName": "Sales Revenue",
      "openingDebit": 0,
      "openingCredit": 0,
      "periodDebit": 1000,
      "periodCredit": 1000,
      "closingDebit": 0,
      "closingCredit": 0,
      "currencyCode": "AED",
      "accountType": "Revenue",
      "accountCategory": "OperatingRevenue"
    },
    {
      "accountId": "6c910eab-b841-41b5-8b58-450a951ac94e",
      "accountCode": "1001",
      "accountName": "Cash on Hand",
      "openingDebit": 0,
      "openingCredit": 0,
      "periodDebit": 1000,
      "periodCredit": 600,
      "closingDebit": 400,
      "closingCredit": 0,
      "currencyCode": "AED",
      "accountType": "Asset",
      "accountCategory": "CurrentAsset"
    },
    {
      "accountId": "8839f829-7f51-4e0b-bc0c-a76f57e0ad6b",
      "accountCode": "5100",
      "accountName": "Operating Expenses",
      "openingDebit": 0,
      "openingCredit": 0,
      "periodDebit": 600,
      "periodCredit": 600,
      "closingDebit": 0,
      "closingCredit": 0,
      "currencyCode": "AED",
      "accountType": "Expense",
      "accountCategory": "OperatingExpense"
    },
    {
      "accountId": "a29b58b2-54f5-4748-866f-582e5aef8d58",
      "accountCode": "3100",
      "accountName": "Retained Earnings",
      "openingDebit": 0,
      "openingCredit": 0,
      "periodDebit": 0,
      "periodCredit": 400,
      "closingDebit": 0,
      "closingCredit": 400,
      "currencyCode": "AED",
      "accountType": "Equity",
      "accountCategory": "Equity"
    }
  ],
  "totalOpeningDebit": 0,
  "totalOpeningCredit": 0,
  "totalPeriodDebit": 2600,
  "totalPeriodCredit": 2600,
  "totalClosingDebit": 400,
  "totalClosingCredit": 400,
  "isOpeningBalanced": true,
  "isPeriodBalanced": true,
  "isClosingBalanced": true
}

# POST /api/general-ledger/fiscal-periods/{id}/actions/{operation}

Use:
- id: d8b7acbc-9616-4a27-a5dd-508cbaa483bb
- operation: close

204

# POST /api/general-ledger/fiscal-periods
{
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "name": "FY 2027",
  "startDate": "2027-01-01",
  "endDate": "2027-12-31"
}
{
  "id": "1b7d34ee-1f84-4e1c-9541-ffb0d6110249",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "name": "FY 2027",
  "startDate": "2027-01-01",
  "endDate": "2027-12-31",
  "status": 1
}

# POST /api/general-ledger/fiscal-periods/{id}/carry-forward
Use the FY 2027 ID:

id: 1b7d34ee-1f84-4e1c-9541-ffb0d6110249

{
  "message": "Opening balances carried forward successfully.",
  "targetFiscalPeriodId": "1b7d34ee-1f84-4e1c-9541-ffb0d6110249",
  "balancesCarriedForward": 2
}

# POST /api/accounts-payable/suppliers

X-Company-Id : f5748c06-d9a8-48ab-97bd-0b22d2718ef0
{
  "supplierCode": "SUP-001",
  "name": "Gulf Office Supplies",
  "legalName": "Gulf Office Supplies LLC",
  "taxRegistrationNumber": "100123456700003",
  "email": "accounts@gulfoffice.example",
  "phone": "+971501234567",
  "address": "Dubai, UAE",
  "countryCode": "AE",
  "currencyCode": "AED",
  "paymentTermsDays": 30,
  "creditLimit": 50000
}
{
  "id": "53343c5c-a173-4e38-a90c-9eede0b661c6",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "supplierCode": "SUP-001",
  "name": "Gulf Office Supplies",
  "legalName": "Gulf Office Supplies LLC",
  "taxRegistrationNumber": "100123456700003",
  "email": "accounts@gulfoffice.example",
  "phone": "+971501234567",
  "address": "Dubai, UAE",
  "countryCode": "AE",
  "currencyCode": "AED",
  "paymentTermsDays": 30,
  "creditLimit": 50000,
  "status": 1,
  "createdAtUtc": "2026-11-27T10:44:33.69364Z"
}

# POST /api/accounts-payable/payment-terms
X-Company-Id : f5748c06-d9a8-48ab-97bd-0b22d2718ef0
{
  "code": "NET30",
  "name": "Net 30 Days",
  "dueDays": 30,
  "discountDays": null,
  "discountPercentage": null
}
{
  "id": "ab5a0eb0-854a-427e-a933-ca52b1bb7610",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "code": "NET30",
  "name": "Net 30 Days",
  "dueDays": 30,
  "discountDays": null,
  "discountPercentage": null,
  "status": 1,
  "createdAtUtc": "2026-11-27T15:38:28.209211Z"
}
# 2100
{
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "2100",
  "name": "Accounts Payable",
  "accountType": 2,
  "accountCategory": 3,
  "cashFlowCategory": 4,
  "isPostingAllowed": true
}
{
  "id": "a51c6c04-0d6e-402b-a971-e70158505449",
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "2100",
  "name": "Accounts Payable",
  "accountType": 2,
  "accountCategory": 3,
  "cashFlowCategory": 4,
  "isCashOrCashEquivalent": false,
  "isPostingAllowed": true,
  "isActive": true,
  "level": 1,
  "createdAtUtc": "2026-11-27T17:36:42.328842Z"
}
# 1200
{
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "1200",
  "name": "Input VAT Recoverable",
  "accountType": 1,
  "accountCategory": 1,
  "cashFlowCategory": 4,
  "isPostingAllowed": true
}
{
  "id": "6ecd7176-ce72-4d99-be80-a1a78eab2d29",
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "1200",
  "name": "Input VAT Recoverable",
  "accountType": 1,
  "accountCategory": 1,
  "cashFlowCategory": 4,
  "isCashOrCashEquivalent": false,
  "isPostingAllowed": true,
  "isActive": true,
  "level": 1,
  "createdAtUtc": "2026-11-27T17:38:07.957335Z"
}
# PUT /api/accounts-payable/settings
{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "payableControlAccountId": "a51c6c04-0d6e-402b-a971-e70158505449",
  "inputVatAccountId": "6ecd7176-ce72-4d99-be80-a1a78eab2d29"
}
{
  "id": "62838c1b-afda-47de-ad2e-11352f692145",
  "message": "Accounts Payable settings saved successfully."
}

# POST /api/accounts-payable/bills
X-Company-Id : f5748c06-d9a8-48ab-97bd-0b22d2718ef0
{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "supplierId": "53343c5c-a173-4e38-a90c-9eede0b661c6",
  "billNumber": "BILL-TEST-001",
  "supplierInvoiceNumber": "INV-TEST-001",
  "invoiceDate": "2026-11-28",
  "dueDate": "2026-12-28",
  "currencyCode": "AED",
  "lines": [
    {
      "accountId": "a51c6c04-0d6e-402b-a971-e70158505449",
      "description": "Office supplies",
      "quantity": 1,
      "unitPrice": 100,
      "taxRate": 5
    }
  ]
}
{
  "id": "3f0163a0-a41d-4f0e-9a60-a426cc047510",
  "message": "Supplier bill created successfully."
}
# POST /api/accounts-payable/bills/3f0163a0-a41d-4f0e-9a60-a426cc047510/submit
X-Company-Id : f5748c06-d9a8-48ab-97bd-0b22d2718ef0
{
  "message": "Supplier bill submitted for approval."
}
# POST /api/accounts-payable/bills/3f0163a0-a41d-4f0e-9a60-a426cc047510/approve
X-Company-Id : f5748c06-d9a8-48ab-97bd-0b22d2718ef0
{
  "message": "Supplier bill approved."
}
# POST /api/accounts-payable/bills/3f0163a0-a41d-4f0e-9a60-a426cc047510/post
X-Company-Id : f5748c06-d9a8-48ab-97bd-0b22d2718ef0
{
  "message": "Journal entries can only be created in an open fiscal period."
}

# Another Bill
# POST /api/accounts-payable/bills
X-Company-Id : f5748c06-d9a8-48ab-97bd-0b22d2718ef0
{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "supplierId": "53343c5c-a173-4e38-a90c-9eede0b661c6",
  "billNumber": "BILL-TEST-002",
  "supplierInvoiceNumber": "INV-TEST-002",
  "invoiceDate": "2027-01-15",
  "dueDate": "2027-02-14",
  "currencyCode": "AED",
  "lines": [
    {
      "accountId": "a51c6c04-0d6e-402b-a971-e70158505449",
      "description": "Office supplies",
      "quantity": 1,
      "unitPrice": 100,
      "taxRate": 5
    }
  ]
}
{
  "id": "c54fdad5-292e-4a32-9d0f-6c622930b0a4",
  "message": "Supplier bill created successfully."
}

# Another Bill
# POST /api/accounts-payable/bills
{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "supplierId": "53343c5c-a173-4e38-a90c-9eede0b661c6",
  "billNumber": "BILL-TEST-003",
  "supplierInvoiceNumber": "INV-TEST-003",
  "invoiceDate": "2027-01-15",
  "dueDate": "2027-02-14",
  "currencyCode": "AED",
  "lines": [
    {
      "accountId": "8839f829-7f51-4e0b-bc0c-a76f57e0ad6b",
      "description": "Office supplies",
      "quantity": 1,
      "unitPrice": 100,
      "taxRate": 5
    }
  ]
}
{
  "id": "1dcb033b-e541-49d9-922c-21121ed5d4f5",
  "message": "Supplier bill created successfully."
}

# After submit, approve, and post supplier's bill
{
  "message": "Supplier bill posted successfully and General Ledger journal created."
}

# POST /api/accounts-payable/payments
X-Company-Id : f5748c06-d9a8-48ab-97bd-0b22d2718ef0
{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "supplierId": "53343c5c-a173-4e38-a90c-9eede0b661c6",
  "paymentNumber": "PAY-TEST-001",
  "paymentDate": "2027-01-20",
  "currencyCode": "AED",
  "bankAccountId": "6c910eab-b841-41b5-8b58-450a951ac94e",
  "paymentMethod": 2,
  "allocations": [
    {
      "supplierBillId": "1dcb033b-e541-49d9-922c-21121ed5d4f5",
      "amount": 50.00
    }
  ]
}
{
  "id": "2cc94ef9-01f9-444b-93e8-d8196e5bd580",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "supplierId": "53343c5c-a173-4e38-a90c-9eede0b661c6",
  "paymentNumber": "PAY-TEST-001",
  "paymentDate": "2027-01-20",
  "currencyCode": "AED",
  "bankAccountId": "6c910eab-b841-41b5-8b58-450a951ac94e",
  "paymentMethod": 2,
  "status": 1,
  "totalAmount": 50,
  "createdAtUtc": "2026-11-28T10:42:01.2267048Z",
  "allocations": [
    {
      "id": "34c88517-914c-41ef-8494-ac1ae5570cd7",
      "supplierBillId": "1dcb033b-e541-49d9-922c-21121ed5d4f5",
      "amount": 50
    }
  ]
}

# GET /api/accounts-payable/payments/2cc94ef9-01f9-444b-93e8-d8196e5bd580
X-Company-Id : f5748c06-d9a8-48ab-97bd-0b22d2718ef0
{
  "id": "2cc94ef9-01f9-444b-93e8-d8196e5bd580",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "supplierId": "53343c5c-a173-4e38-a90c-9eede0b661c6",
  "paymentNumber": "PAY-TEST-001",
  "paymentDate": "2027-01-20",
  "currencyCode": "AED",
  "bankAccountId": "6c910eab-b841-41b5-8b58-450a951ac94e",
  "paymentMethod": 2,
  "status": 2,
  "totalAmount": 50,
  "createdAtUtc": "2026-11-28T10:42:01.226704Z",
  "allocations": [
    {
      "id": "34c88517-914c-41ef-8494-ac1ae5570cd7",
      "supplierBillId": "1dcb033b-e541-49d9-922c-21121ed5d4f5",
      "amount": 50
    }
  ]
}

# POST /api/accounts-payable/payments to check void payment
X-Company-Id : f5748c06-d9a8-48ab-97bd-0b22d2718ef0
{
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "supplierId": "53343c5c-a173-4e38-a90c-9eede0b661c6",
  "paymentNumber": "PAY-VOID-001",
  "paymentDate": "2027-01-22",
  "currencyCode": "AED",
  "bankAccountId": "6c910eab-b841-41b5-8b58-450a951ac94e",
  "paymentMethod": 2,
  "allocations": [
    {
      "supplierBillId": "1dcb033b-e541-49d9-922c-21121ed5d4f5",
      "amount": 10.00
    }
  ]
}
{
  "id": "ba35fa32-ebde-4a83-865f-8ef38a3d643f",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "supplierId": "53343c5c-a173-4e38-a90c-9eede0b661c6",
  "paymentNumber": "PAY-VOID-001",
  "paymentDate": "2027-01-22",
  "currencyCode": "AED",
  "bankAccountId": "6c910eab-b841-41b5-8b58-450a951ac94e",
  "paymentMethod": 2,
  "status": 1,
  "totalAmount": 10,
  "createdAtUtc": "2026-11-28T15:47:16.0326453Z",
  "allocations": [
    {
      "id": "1813081d-89d9-4581-b375-9226917525e3",
      "supplierBillId": "1dcb033b-e541-49d9-922c-21121ed5d4f5",
      "amount": 10
    }
  ]
}

# VOID Payment
curl -X 'POST' \
  'http://localhost:5030/api/accounts-payable/payments/ba35fa32-ebde-4a83-865f-8ef38a3d643f/void' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9' \
  -d ''

# Credit Notes Inquiry
curl -X 'GET' \
  'http://localhost:5030/api/accounts-payable/credit-notes/b1dea142-214f-47c2-84a8-7bac59cc5c12/applications' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9'

{
  "creditNoteId": "b1dea142-214f-47c2-84a8-7bac59cc5c12",
  "creditNoteNumber": "CN-TEST-001",
  "creditNoteTotal": 21,
  "totalApplied": 21,
  "unappliedAmount": 0,
  "applications": [
    {
      "id": "d536c5b9-d16c-453c-9f7b-fdccf98f6803",
      "supplierCreditNoteId": "b1dea142-214f-47c2-84a8-7bac59cc5c12",
      "supplierBillId": "1dcb033b-e541-49d9-922c-21121ed5d4f5",
      "billNumber": "BILL-TEST-003",
      "amount": 21,
      "appliedAtUtc": "2026-11-28T18:33:18.073209Z"
    }
  ]
}

# Next module: Accounts Receivable

# Accounts Receivable Settings

curl -X 'POST' \
  'http://localhost:5030/api/accounts-receivable/settings' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9' \
  -H 'Content-Type: application/json' \
  -d '{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "receivableControlAccountId": "07b2c9dc-2180-4bae-91cb-6ef00cfc7fec",
  "outputVatAccountId": "534b6025-ffd7-4b00-b669-cc5eb0662e12"
}'

{
  "id": "a04c5a12-ebad-4d0d-9155-85cba81c24af",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "receivableControlAccountId": "07b2c9dc-2180-4bae-91cb-6ef00cfc7fec",
  "outputVatAccountId": "534b6025-ffd7-4b00-b669-cc5eb0662e12"
}

# Customer

curl -X 'POST' \
  'http://localhost:5030/api/accounts-receivable/customers' \
  -H 'accept: text/plain' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9' \
  -H 'Content-Type: application/json' \
  -d '{
  "customerCode": "CUST-001",
  "name": "Gulf Trading LLC",
  "legalName": "Gulf Trading LLC",
  "taxRegistrationNumber": "TRN-100001",
  "email": "accounts@gulftrading.example",
  "phone": "+971501234567",
  "address": "Dubai, UAE",
  "countryCode": "AE",
  "currencyCode": "AED",
  "paymentTermsDays": 30,
  "creditLimit": 50000
}'
{
  "id": "85e082ab-00f3-4206-bbf6-a63e63bad074",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "customerCode": "CUST-001",
  "name": "Gulf Trading LLC",
  "legalName": "Gulf Trading LLC",
  "taxRegistrationNumber": "TRN-100001",
  "email": "accounts@gulftrading.example",
  "phone": "+971501234567",
  "address": "Dubai, UAE",
  "countryCode": "AE",
  "currencyCode": "AED",
  "paymentTermsDays": 30,
  "creditLimit": 50000,
  "status": 1,
  "createdAtUtc": "2026-11-29T08:18:40.0258013Z"
}

# Customer Invoice

curl -X 'POST' \
  'http://localhost:5030/api/accounts-receivable/invoices' \
  -H 'accept: text/plain' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9' \
  -H 'Content-Type: application/json' \
  -d '{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "customerId": "85e082ab-00f3-4206-bbf6-a63e63bad074",
  "invoiceNumber": "AR-INV-001",
  "customerReferenceNumber": "CUSTOMER-REF-001",
  "invoiceDate": "2027-01-20",
  "dueDate": "2027-02-19",
  "currencyCode": "AED",
  "lines": [
    {
      "accountId": "241c8e09-f2fc-4375-a4fa-172364139bb9",
      "description": "Professional Services",
      "quantity": 1,
      "unitPrice": 1000,
      "taxRate": 5
    }
  ]
}'
{
  "id": "92e06220-61c4-4229-b569-25507481fc2d",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "customerId": "85e082ab-00f3-4206-bbf6-a63e63bad074",
  "invoiceNumber": "AR-INV-001",
  "customerReferenceNumber": "CUSTOMER-REF-001",
  "invoiceDate": "2027-01-20",
  "dueDate": "2027-02-19",
  "currencyCode": "AED",
  "status": 1,
  "subtotal": 1000,
  "taxTotal": 50,
  "totalAmount": 1050,
  "journalEntryId": null,
  "createdAtUtc": "2026-11-29T08:21:30.5450278Z",
  "lines": [
    {
      "id": "569f1d62-b91c-4afd-84e1-cd11b3c1358e",
      "accountId": "241c8e09-f2fc-4375-a4fa-172364139bb9",
      "description": "Professional Services",
      "quantity": 1,
      "unitPrice": 1000,
      "taxRate": 5,
      "subtotal": 1000,
      "taxAmount": 50,
      "total": 1050
    }
  ]
}

# Receipt Allocations

curl -X 'POST' \
  'http://localhost:5030/api/accounts-receivable/receipts' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9' \
  -H 'Content-Type: application/json' \
  -d '{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "customerId": "85e082ab-00f3-4206-bbf6-a63e63bad074",
  "receiptNumber": "AR-REC-001",
  "receiptDate": "2027-01-25",
  "currencyCode": "AED",
  "bankAccountId": "6c910eab-b841-41b5-8b58-450a951ac94e",
  "receiptMethod": 1,
  "allocations": [
    {
      "customerInvoiceId": "7dab1432-4f2b-4990-bcbe-b8a2e88e91a0",
      "amount": 500.00
    }
  ]
}'
{
  "id": "d948e942-7008-4272-a006-0d6c89872a7d",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "customerId": "85e082ab-00f3-4206-bbf6-a63e63bad074",
  "receiptNumber": "AR-REC-001",
  "receiptDate": "2027-01-25",
  "currencyCode": "AED",
  "bankAccountId": "6c910eab-b841-41b5-8b58-450a951ac94e",
  "receiptMethod": 1,
  "status": 1,
  "totalAmount": 500,
  "journalEntryId": null,
  "reversalJournalEntryId": null,
  "reversedAtUtc": null,
  "createdAtUtc": "2026-11-29T11:58:50.9638677Z",
  "allocations": [
    {
      "id": "01a2272c-1934-7466-9917-a15c31185051",
      "customerInvoiceId": "7dab1432-4f2b-4990-bcbe-b8a2e88e91a0",
      "amount": 500
    }
  ]
}

# Receipt Reversal

curl -X 'POST' \
  'http://localhost:5030/api/accounts-receivable/receipts/d948e942-7008-4272-a006-0d6c89872a7d/reverse?reversalDate=2027-01-25' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.X1-_owt3VyHkgtOxK-95pW6rq9LkYKqcAlK4Cv-EIQI' \
  -d ''

{
  "message": "Customer receipt reversed successfully.",
  "reversalJournalEntryId": "f1da0fa4-953f-4dd8-bbe7-c71770540a47"
}

# Customer Credit Notes

# Create
curl -X 'POST' \
  'http://localhost:5030/api/accounts-receivable/credit-notes' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIwMWEyMGM5OC0wNmEyLTc1MjUtOTUxYy04ZTk5OTM4Y2Y3NjQiLCJlbWFpbCI6ImFkbWluQGRldmVsb3BtZW50LmxvY2FsIiwidGVuYW50X2lkIjoiMjI5MDUxYjgtZGZiZC00Mjg2LThkZTAtN2JiOTg0OWZmYzczIiwidGVuYW50X3JvbGUiOiJUZW5hbnRBZG1pbiIsImp0aSI6ImQ5Mjg0N2RmLTZkZjktNGIwZi1iMDQxLWM0OGRlNmIyZTQxMCIsIm5iZiI6MTc5NTk2MTk3NSwiZXhwIjoxNzk1OTYyODc1LCJpc3MiOiJFbnRlcnByaXNlQWNjb3VudGluZyIsImF1ZCI6IkVudGVycHJpc2VBY2NvdW50aW5nLkNsaWVudCJ9.x5qwgyn6b2Vgr1JYN9ku0Ur494iULOmooFpaIvcXVns' \
  -H 'Content-Type: application/json' \
  -d '{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "customerId": "85e082ab-00f3-4206-bbf6-a63e63bad074",
  "creditNoteNumber": "AR-CN-001",
  "customerReferenceNumber": "RETURN-001",
  "creditNoteDate": "2027-01-26",
  "currencyCode": "AED",
  "lines": [
    {
      "accountId": "241c8e09-f2fc-4375-a4fa-172364139bb9",
      "description": "Sales return - Professional Services",
      "quantity": 1,
      "unitPrice": 200,
      "taxRate": 5
    }
  ]
}'
{
  "id": "c29fba0e-b84d-4d50-8eec-0927268b41c2",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "customerId": "85e082ab-00f3-4206-bbf6-a63e63bad074",
  "creditNoteNumber": "AR-CN-001",
  "customerReferenceNumber": "RETURN-001",
  "creditNoteDate": "2027-01-26",
  "currencyCode": "AED",
  "status": 1,
  "subtotal": 200,
  "taxTotal": 10,
  "totalAmount": 210,
  "appliedAmount": 0,
  "unappliedAmount": 210,
  "journalEntryId": null,
  "createdAtUtc": "2026-11-29T14:24:36.2457908Z",
  "lines": [
    {
      "id": "b599a342-665b-4500-a085-7a8749991640",
      "accountId": "241c8e09-f2fc-4375-a4fa-172364139bb9",
      "description": "Sales return - Professional Services",
      "quantity": 1,
      "unitPrice": 200,
      "taxRate": 5,
      "subtotal": 200,
      "taxAmount": 10,
      "total": 210
    }
  ],
  "applications": []
}

# submit, approve, post -> verify inquiry credit notes and invoice

# AR Aging and Customer Statements
## Aging

curl -X 'GET' \
  'http://localhost:5030/api/accounts-receivable/reports/aging?accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775&asOfDate=2027-01-31' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9

{
  "asOfDate": "2027-01-31",
  "customers": [
    {
      "customerId": "85e082ab-00f3-4206-bbf6-a63e63bad074",
      "customerCode": "CUST-001",
      "customerName": "Gulf Trading LLC",
      "current": 840,
      "days1To30": 0,
      "days31To60": 0,
      "days61To90": 0,
      "daysOver90": 0,
      "total": 840
    }
  ],
  "current": 840,
  "days1To30": 0,
  "days31To60": 0,
  "days61To90": 0,
  "daysOver90": 0,
  "total": 840
}

## Statement

curl -X 'GET' \
  'http://localhost:5030/api/accounts-receivable/reports/customers/85e082ab-00f3-4206-bbf6-a63e63bad074/statement?accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775&fromDate=2027-01-01&toDate=2027-01-31' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9'

{
  "customerId": "85e082ab-00f3-4206-bbf6-a63e63bad074",
  "customerCode": "CUST-001",
  "customerName": "Gulf Trading LLC",
  "currencyCode": "AED",
  "fromDate": "2027-01-01",
  "toDate": "2027-01-31",
  "openingBalance": 0,
  "transactions": [
    {
      "transactionId": "7dab1432-4f2b-4990-bcbe-b8a2e88e91a0",
      "transactionDate": "2027-01-20",
      "referenceNumber": "AR-INV-002",
      "description": "Customer invoice AR-INV-002",
      "transactionType": "Invoice",
      "debit": 1050,
      "credit": 0,
      "runningBalance": 1050
    },
    {
      "transactionId": "d948e942-7008-4272-a006-0d6c89872a7d",
      "transactionDate": "2027-01-25",
      "referenceNumber": "AR-REC-001",
      "description": "Customer receipt AR-REC-001",
      "transactionType": "Receipt",
      "debit": 0,
      "credit": 500,
      "runningBalance": 550
    },
    {
      "transactionId": "f1da0fa4-953f-4dd8-bbe7-c71770540a47",
      "transactionDate": "2027-01-25",
      "referenceNumber": "AR-REC-001",
      "description": "Reversal of receipt AR-REC-001",
      "transactionType": "Receipt Reversal",
      "debit": 500,
      "credit": 0,
      "runningBalance": 1050
    },
    {
      "transactionId": "c29fba0e-b84d-4d50-8eec-0927268b41c2",
      "transactionDate": "2027-01-26",
      "referenceNumber": "AR-CN-001",
      "description": "Customer credit note AR-CN-001",
      "transactionType": "Credit Note",
      "debit": 0,
      "credit": 210,
      "runningBalance": 840
    }
  ],
  "totalDebits": 1550,
  "totalCredits": 710,
  "closingBalance": 840
}

# Cash and Bank Management

curl -X 'POST' \
  'http://localhost:5030/api/cash-management/bank-accounts' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9' \
  -H 'Content-Type: application/json' \
  -d '{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "generalLedgerAccountId": "6c910eab-b841-41b5-8b58-450a951ac94e",
  "accountName": "Cash on Hand",
  "bankName": null,
  "bankBranch": null,
  "accountNumber": null,
  "iban": null,
  "swiftCode": null,
  "currencyCode": "AED",
  "accountType": 2,
  "openingDate": null,
  "openingBalance": 0
}'
{
  "id": "0a2b8761-205b-4c7a-860a-099c771d1688",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "generalLedgerAccountId": "6c910eab-b841-41b5-8b58-450a951ac94e",
  "accountName": "Cash on Hand",
  "bankName": null,
  "bankBranch": null,
  "accountNumber": null,
  "iban": null,
  "swiftCode": null,
  "currencyCode": "AED",
  "accountType": 2,
  "status": 1,
  "openingDate": null,
  "openingBalance": 0,
  "createdAtUtc": "2026-11-29T16:56:12.7987118Z"
}

## Cash Transaction - Deposit

curl -X 'POST' \
  'http://localhost:5030/api/cash-management/transactions?accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIwMWEyMGM5OC0wNmEyLTc1MjUtOTUxYy04ZTk5OTM4Y2Y3NjQiLCJlbWFpbCI6ImFkbWluQGRldmVsb3BtZW50LmxvY2FsIiwidGVuYW50X2lkIjoiMjI5MDUxYjgtZGZiZC00Mjg2LThkZTAtN2JiOTg0OWZmYzczIiwidGVuYW50X3JvbGUiOiJUZW5hbnRBZG1pbiIsImp0aSI6ImI4MmY1Y2IxLTc4OGQtNDYzZi04NWVlLTRiMmI0MTBmNmRjYiIsIm5iZiI6MTc5NjAxMTI1NiwiZXhwIjoxNzk2MDEyMTU2LCJpc3MiOiJFbnRlcnByaXNlQWNjb3VudGluZyIsImF1ZCI6IkVudGVycHJpc2VBY2NvdW50aW5nLkNsaWVudCJ9.DHMSKmaDczhUU8fU2fy1mqIbQDlp8CWmRyubJ3Bcpfk' \
  -H 'Content-Type: application/json' \
  -d '{
  "bankAccountId": "0a2b8761-205b-4c7a-860a-099c771d1688",
  "counterAccountId": "241c8e09-f2fc-4375-a4fa-172364139bb9",
  "transactionNumber": "CASH-DEP-001",
  "reference": "TEST-DEPOSIT-001",
  "description": "Cash deposit test",
  "transactionDate": "2026-11-30",
  "transactionType": 1,
  "amount": 1000,
  "currencyCode": "AED"
}'
{
  "id": "ed86d994-3c2e-41db-afba-74ce11830a87",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "bankAccountId": "0a2b8761-205b-4c7a-860a-099c771d1688",
  "counterAccountId": "241c8e09-f2fc-4375-a4fa-172364139bb9",
  "transactionNumber": "CASH-DEP-001",
  "reference": "TEST-DEPOSIT-001",
  "description": "Cash deposit test",
  "transactionDate": "2026-11-30",
  "transactionType": 1,
  "status": 1,
  "amount": 1000,
  "currencyCode": "AED",
  "journalEntryId": null,
  "reversalJournalEntryId": null,
  "createdAtUtc": "2026-11-30T04:12:29.817724Z"
}

## Use ID to submit, approve, and post

# Bank Transfers

## Created Bank Account

curl -X 'POST' \
  'http://localhost:5030/api/cash-management/bank-accounts' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIwMWEyMGM5OC0wNmEyLTc1MjUtOTUxYy04ZTk5OTM4Y2Y3NjQiLCJlbWFpbCI6ImFkbWluQGRldmVsb3BtZW50LmxvY2FsIiwidGVuYW50X2lkIjoiMjI5MDUxYjgtZGZiZC00Mjg2LThkZTAtN2JiOTg0OWZmYzczIiwidGVuYW50X3JvbGUiOiJUZW5hbnRBZG1pbiIsImp0aSI6IjY3YzNjOGI5LWFhNjktNDVkYy1iZWU1LWExM2EzNWJlY2FjOSIsIm5iZiI6MTc5NjAxNTkwNiwiZXhwIjoxNzk2MDE2ODA2LCJpc3MiOiJFbnRlcnByaXNlQWNjb3VudGluZyIsImF1ZCI6IkVudGVycHJpc2VBY2NvdW50aW5nLkNsaWVudCJ9.ziMH-uUa-C0ZAQYggFxSrZ8PWtgy2PZH9446LKEyvZ4' \
  -H 'Content-Type: application/json' \
  -d '{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "generalLedgerAccountId": "6c910eab-b841-41b5-8b58-450a951ac94e",
  "accountName": "Main Bank Account",
  "bankName": "Test Bank",
  "bankBranch": "Main Branch",
  "accountNumber": "TEST-BANK-002",
  "iban": null,
  "swiftCode": null,
  "currencyCode": "AED",
  "accountType": 1,
  "openingDate": "2027-01-01",
  "openingBalance": 0
}'
{
  "id": "f0020838-8571-47bb-8de9-f16c55d83f40",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "generalLedgerAccountId": "6c910eab-b841-41b5-8b58-450a951ac94e",
  "accountName": "Main Bank Account",
  "bankName": "Test Bank",
  "bankBranch": "Main Branch",
  "accountNumber": "TEST-BANK-002",
  "iban": null,
  "swiftCode": null,
  "currencyCode": "AED",
  "accountType": 1,
  "status": 1,
  "openingDate": "2027-01-01",
  "openingBalance": 0,
  "createdAtUtc": "2026-11-30T05:20:00.6188078Z"
}

## 1010 Bank Account

curl -X 'POST' \
  'http://localhost:5030/api/accounts' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIwMWEyMGM5OC0wNmEyLTc1MjUtOTUxYy04ZTk5OTM4Y2Y3NjQiLCJlbWFpbCI6ImFkbWluQGRldmVsb3BtZW50LmxvY2FsIiwidGVuYW50X2lkIjoiMjI5MDUxYjgtZGZiZC00Mjg2LThkZTAtN2JiOTg0OWZmYzczIiwidGVuYW50X3JvbGUiOiJUZW5hbnRBZG1pbiIsImp0aSI6IjY3YzNjOGI5LWFhNjktNDVkYy1iZWU1LWExM2EzNWJlY2FjOSIsIm5iZiI6MTc5NjAxNTkwNiwiZXhwIjoxNzk2MDE2ODA2LCJpc3MiOiJFbnRlcnByaXNlQWNjb3VudGluZyIsImF1ZCI6IkVudGVycHJpc2VBY2NvdW50aW5nLkNsaWVudCJ9.ziMH-uUa-C0ZAQYggFxSrZ8PWtgy2PZH9446LKEyvZ4' \
  -H 'Content-Type: application/json' \
  -d '{
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": "9a8221c2-9abd-4f1e-b7ca-7a2f60bfdb34",
  "code": "1010",
  "name": "Main Bank",
  "accountType": 1,
  "accountCategory": 1,
  "level": 2,
  "isPostingAllowed": true
}'

{
  "id": "09423dd8-41f9-459c-b28b-3131d590f9a7",
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": "9a8221c2-9abd-4f1e-b7ca-7a2f60bfdb34",
  "code": "1010",
  "name": "Main Bank",
  "accountType": 1,
  "accountCategory": 1,
  "cashFlowCategory": 4,
  "isCashOrCashEquivalent": false,
  "isPostingAllowed": true,
  "isActive": true,
  "level": 2,
  "createdAtUtc": "2026-11-30T05:29:23.948083Z"
}

## Update Bank Account

curl -X 'PUT' \
  'http://localhost:5030/api/accounts/09423dd8-41f9-459c-b28b-3131d590f9a7' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIwMWEyMGM5OC0wNmEyLTc1MjUtOTUxYy04ZTk5OTM4Y2Y3NjQiLCJlbWFpbCI6ImFkbWluQGRldmVsb3BtZW50LmxvY2FsIiwidGVuYW50X2lkIjoiMjI5MDUxYjgtZGZiZC00Mjg2LThkZTAtN2JiOTg0OWZmYzczIiwidGVuYW50X3JvbGUiOiJUZW5hbnRBZG1pbiIsImp0aSI6IjY3YzNjOGI5LWFhNjktNDVkYy1iZWU1LWExM2EzNWJlY2FjOSIsIm5iZiI6MTc5NjAxNTkwNiwiZXhwIjoxNzk2MDE2ODA2LCJpc3MiOiJFbnRlcnByaXNlQWNjb3VudGluZyIsImF1ZCI6IkVudGVycHJpc2VBY2NvdW50aW5nLkNsaWVudCJ9.ziMH-uUa-C0ZAQYggFxSrZ8PWtgy2PZH9446LKEyvZ4' \
  -H 'Content-Type: application/json' \
  -d '{
  "name": "Main Bank",
  "cashFlowCategory": 1,
  "isCashOrCashEquivalent": true,
  "isPostingAllowed": true,
  "isActive": true
}'

{
  "id": "09423dd8-41f9-459c-b28b-3131d590f9a7",
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": "9a8221c2-9abd-4f1e-b7ca-7a2f60bfdb34",
  "code": "1010",
  "name": "Main Bank",
  "accountType": 1,
  "accountCategory": 1,
  "cashFlowCategory": 1,
  "isCashOrCashEquivalent": true,
  "isPostingAllowed": true,
  "isActive": true,
  "level": 2,
  "createdAtUtc": "2026-11-30T05:29:23.948083Z"
}

## Bank Transfer

curl -X 'POST' \
  'http://localhost:5030/api/cash-management/transfers?accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIwMWEyMGM5OC0wNmEyLTc1MjUtOTUxYy04ZTk5OTM4Y2Y3NjQiLCJlbWFpbCI6ImFkbWluQGRldmVsb3BtZW50LmxvY2FsIiwidGVuYW50X2lkIjoiMjI5MDUxYjgtZGZiZC00Mjg2LThkZTAtN2JiOTg0OWZmYzczIiwidGVuYW50X3JvbGUiOiJUZW5hbnRBZG1pbiIsImp0aSI6IjRhMGQ4MmRhLTg4NDktNDliNC04NjZiLWY4NTczNGRjMjdhZiIsIm5iZiI6MTc5NjAxOTkwOCwiZXhwIjoxNzk2MDIwODA4LCJpc3MiOiJFbnRlcnByaXNlQWNjb3VudGluZyIsImF1ZCI6IkVudGVycHJpc2VBY2NvdW50aW5nLkNsaWVudCJ9.dIOJQpMHuaS2iUQUQCpjb1lsXlwncJIAA6XCrLhC-K0' \
  -H 'Content-Type: application/json' \
  -d '{
  "sourceBankAccountId": "0a2b8761-205b-4c7a-860a-099c771d1688",
  "destinationBankAccountId": "f0020838-8571-47bb-8de9-f16c55d83f40",
  "transferNumber": "TRF-2027-001",
  "reference": "TEST-TRANSFER-001",
  "description": "Transfer from Cash on Hand to Main Bank",
  "transferDate": "2027-01-01",
  "amount": 500,
  "currencyCode": "AED"
}'
{
  "id": "97186a29-9279-4f17-ba58-18d0793d3738",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "sourceBankAccountId": "0a2b8761-205b-4c7a-860a-099c771d1688",
  "destinationBankAccountId": "f0020838-8571-47bb-8de9-f16c55d83f40",
  "transferNumber": "TRF-2027-001",
  "reference": "TEST-TRANSFER-001",
  "description": "Transfer from Cash on Hand to Main Bank",
  "transferDate": "2027-01-01",
  "amount": 500,
  "currencyCode": "AED",
  "status": 1,
  "journalEntryId": null,
  "reversalJournalEntryId": null,
  "createdAtUtc": "2026-11-30T06:25:48.0790721Z"
}

## Bank Statement 

curl -X 'POST' \
  'http://localhost:5030/api/cash-management/statements?accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9' \
  -H 'Content-Type: application/json' \
  -d '{
  "bankAccountId": "f0020838-8571-47bb-8de9-f16c55d83f40",
  "statementNumber": "BANK-STMT-2027-001",
  "statementDate": "2027-01-31",
  "periodStartDate": "2027-01-01",
  "periodEndDate": "2027-01-31",
  "openingBalance": 0,
  "closingBalance": 500,
  "currencyCode": "AED",
  "sourceFileName": "January-2027-Statement.csv",
  "notes": "January bank statement"
}'
{
  "id": "2fa37f6d-34ea-4db7-82e5-eb8cb841b5f1",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "bankAccountId": "f0020838-8571-47bb-8de9-f16c55d83f40",
  "statementNumber": "BANK-STMT-2027-001",
  "statementDate": "2027-01-31",
  "periodStartDate": "2027-01-01",
  "periodEndDate": "2027-01-31",
  "openingBalance": 0,
  "closingBalance": 500,
  "currencyCode": "AED",
  "status": 1,
  "sourceFileName": "January-2027-Statement.csv",
  "notes": "January bank statement",
  "lineCount": 0,
  "matchedLineCount": 0,
  "unmatchedLineCount": 0,
  "createdAtUtc": "2026-11-30T08:06:02.7017493Z"
}

curl -X 'GET' \
  'http://localhost:5030/api/cash-management/statements/2fa37f6d-34ea-4db7-82e5-eb8cb841b5f1' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.

  {
  "id": "2fa37f6d-34ea-4db7-82e5-eb8cb841b5f1",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "bankAccountId": "f0020838-8571-47bb-8de9-f16c55d83f40",
  "statementNumber": "BANK-STMT-2027-001",
  "statementDate": "2027-01-31",
  "periodStartDate": "2027-01-01",
  "periodEndDate": "2027-01-31",
  "openingBalance": 0,
  "closingBalance": 500,
  "currencyCode": "AED",
  "status": 1,
  "sourceFileName": "January-2027-Statement.csv",
  "notes": "January bank statement",
  "lineCount": 0,
  "matchedLineCount": 0,
  "unmatchedLineCount": 0,
  "createdAtUtc": "2026-11-30T08:06:02.701749Z"
}

## Add Bank Statement Line

curl is missed

{
  "id": "3e91e0dc-950d-42af-8cf9-6eadfe61f41f",
  "bankStatementId": "2fa37f6d-34ea-4db7-82e5-eb8cb841b5f1",
  "lineNumber": 1,
  "transactionDate": "2027-01-01",
  "valueDate": "2027-01-01",
  "description": "Bank transfer received",
  "reference": "TRF-2027-001",
  "debit": 500,
  "credit": 0,
  "currencyCode": "AED",
  "status": 1,
  "cashTransactionId": null,
  "bankTransferId": null,
  "createdAtUtc": "2026-11-30T08:46:29.0002662Z"
}

## Transactions Match

curl -X 'POST' \
  'http://localhost:5030/api/cash-management/statements/2fa37f6d-34ea-4db7-82e5-eb8cb841b5f1/lines/3e91e0dc-950d-42af-8cf9-6eadfe61f41f/match' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9' \
  -H 'Content-Type: application/json' \
  -d '{
  "cashTransactionId": null,
  "bankTransferId": "97186a29-9279-4f17-ba58-18d0793d3738"
}'

{
  "id": "3e91e0dc-950d-42af-8cf9-6eadfe61f41f",
  "bankStatementId": "2fa37f6d-34ea-4db7-82e5-eb8cb841b5f1",
  "lineNumber": 1,
  "status": 2,
  "cashTransactionId": null,
  "bankTransferId": "97186a29-9279-4f17-ba58-18d0793d3738"
}

## Forecast Adjustment

curl -X 'POST' \
  'http://localhost:5030/api/cash-management/forecast-adjustments' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9' \
  -H 'Content-Type: application/json' \
  -d '{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "bankAccountId": "f0020838-8571-47bb-8de9-f16c55d83f40",
  "reference": "FC-ADJ-001",
  "description": "Expected additional customer receipt",
  "adjustmentType": 1,
  "expectedDate": "2027-03-15",
  "amount": 500,
  "currencyCode": "AED"
}'
{
  "id": "c5ee9040-b7f8-417d-b1cf-46038144d593",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "bankAccountId": "f0020838-8571-47bb-8de9-f16c55d83f40",
  "reference": "FC-ADJ-001",
  "description": "Expected additional customer receipt",
  "adjustmentType": 1,
  "status": 1,
  "expectedDate": "2027-03-15",
  "amount": 500,
  "currencyCode": "AED",
  "createdByUserId": "01a20c98-06a2-7525-951c-8e99938cf764",
  "approvedByUserId": null,
  "createdAtUtc": "2026-11-30T16:39:10.1358908Z",
  "approvedAtUtc": null
}

## Create Statement

curl -X 'POST' \
  'http://localhost:5030/api/cash-management/statements?accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9' \
  -H 'Content-Type: application/json' \
  -d '{
  ### "bankAccountId": "f0020838-8571-47bb-8de9-f16c55d83f40",
  "statementNumber": "TEST-EXCEPTION-001",
  "statementDate": "2026-12-01",
  "periodStartDate": "2026-12-01",
  "periodEndDate": "2026-12-01",
  "openingBalance": 0,
  "closingBalance": 100,
  "currencyCode": "AED",
  "sourceFileName": "test-exception.csv",
  "notes": "Testing bank reconciliation exception management"
}'

{
  "id": "79b2fa64-8ab7-4d40-92cf-0fece27b80ef",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "bankAccountId": "f0020838-8571-47bb-8de9-f16c55d83f40",
  "statementNumber": "TEST-EXCEPTION-001",
  "statementDate": "2026-12-01",
  "periodStartDate": "2026-12-01",
  "periodEndDate": "2026-12-01",
  "openingBalance": 0,
  "closingBalance": 100,
  "currencyCode": "AED",
  "status": 1,
  "sourceFileName": "test-exception.csv",
  "notes": "Testing bank reconciliation exception management",
  "lineCount": 0,
  "matchedLineCount": 0,
  "unmatchedLineCount": 0,
  "createdAtUtc": "2026-12-01T08:44:38.6270458Z"
}

### Add Statement Line

curl -X 'POST' \
  'http://localhost:5030/api/cash-management/statements/79b2fa64-8ab7-4d40-92cf-0fece27b80ef/lines' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9' \
  -H 'Content-Type: application/json' \
  -d '{
  "lineNumber": 1,
  "transactionDate": "2026-12-01",
  "valueDate": "2026-12-01",
  "description": "Unidentified bank deposit",
  "reference": "TEST-EXCEPTION-001",
  "debit": 0,
  "credit": 100,
  "currencyCode": "AED"
}'

{
  "id": "c733013d-5328-403e-9eda-429985b49bc2",
  "bankStatementId": "79b2fa64-8ab7-4d40-92cf-0fece27b80ef",
  "lineNumber": 1,
  "transactionDate": "2026-12-01",
  "valueDate": "2026-12-01",
  "description": "Unidentified bank deposit",
  "reference": "TEST-EXCEPTION-001",
  "debit": 0,
  "credit": 100,
  "currencyCode": "AED",
  "status": 1,
  "cashTransactionId": null,
  "bankTransferId": null,
  "createdAtUtc": "2026-12-01T08:50:10.0750237Z"
}

### Ignore Statement Line

curl -X 'POST' \
  'http://localhost:5030/api/cash-management/statements/79b2fa64-8ab7-4d40-92cf-0fece27b80ef/lines/c733013d-5328-403e-9eda-429985b49bc2/ignore' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9' \
  -H 'Content-Type: application/json' \
  -d '{
  "reason": "Test exception: bank deposit could not be identified."
}'

{
  "id": "c733013d-5328-403e-9eda-429985b49bc2",
  "bankStatementId": "79b2fa64-8ab7-4d40-92cf-0fece27b80ef",
  "lineNumber": 1,
  "status": 4,
  "ignoreReason": "Test exception: bank deposit could not be identified.",
  "resolvedByUserId": "01a20c98-06a2-7525-951c-8e99938cf764",
  "resolvedAtUtc": "2026-12-01T08:53:21.5144337Z"
}

### Bank Reconciliation Exception Aging Alerts Settings

curl -X 'PUT' \
  'http://localhost:5030/api/cash-management/statements/exception-aging-settings?accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -H 'Content-Type: application/json' \
  -d '{
  "warningAfterDays": 3,
  "criticalAfterDays": 7,
  "overdueAfterDays": 14
}'
{
  "id": "0ed17ed1-9eed-4c25-a712-bb6f2d20a97f",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "warningAfterDays": 3,
  "criticalAfterDays": 7,
  "overdueAfterDays": 14,
  "createdAtUtc": "2026-12-01T11:27:56.1180414Z",
  "updatedAtUtc": "2026-12-01T11:27:56.1180414Z"
}

### Open New Bank Account Testing

#### Step 1: Open dedicated GL account

curl -X 'POST' \
  'http://localhost:5030/api/accounts' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -H 'Content-Type: application/json' \
  -d '{
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": "9a8221c2-9abd-4f1e-b7ca-7a2f60bfdb34",
  "code": "1050",
  "name": "Zero Balance Closure Test",
  "accountType": 1,
  "accountCategory": 1,
  "cashFlowCategory": 1,
  "isCashOrCashEquivalent": true,
  "isPostingAllowed": true,
  "isActive": true,
  "level": 2
}'
{
  "id": "53593dcf-a93a-4ca1-a3cb-36bfcb272dd0",
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": "9a8221c2-9abd-4f1e-b7ca-7a2f60bfdb34",
  "code": "1050",
  "name": "Zero Balance Closure Test",
  "accountType": 1,
  "accountCategory": 1,
  "cashFlowCategory": 1,
  "isCashOrCashEquivalent": true,
  "isPostingAllowed": true,
  "isActive": true,
  "level": 2,
  "createdAtUtc": "2026-12-02T02:53:51.571067Z"
}
#### Step 2: Create the test bank account
curl -X 'POST' \
  'http://localhost:5030/api/cash-management/bank-accounts' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9' \
  -H 'Content-Type: application/json' \
  -d '{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "generalLedgerAccountId": "53593dcf-a93a-4ca1-a3cb-36bfcb272dd0",
  "accountName": "Zero Balance Closure Test",
  "bankName": "Test Bank",
  "bankBranch": "Test Branch",
  "accountNumber": "ZERO-CLOSURE-1050",
  "currencyCode": "AED",
  "accountType": 1,
  "openingDate": "2026-12-02",
  "openingBalance": 0,
  "status": 1
}'
{
  "id": "977446d2-ef98-4c62-ba55-a767f27f74f4",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "generalLedgerAccountId": "53593dcf-a93a-4ca1-a3cb-36bfcb272dd0",
  "accountName": "Zero Balance Closure Test",
  "bankName": "Test Bank",
  "bankBranch": "Test Branch",
  "accountNumber": "ZERO-CLOSURE-1050",
  "iban": null,
  "swiftCode": null,
  "currencyCode": "AED",
  "accountType": 1,
  "status": 1,
  "openingDate": "2026-12-02",
  "openingBalance": 0,
  "createdAtUtc": "2026-12-02T02:58:15.5580992Z"
}

#### Bank Statements, Statement Lines, Transactions, Transfers, Reports etc

# Fixed Assets

## Created Clean Arch. based Projects and created folders

$projects = @(
    "src/Modules/FixedAssets/Accounting.FixedAssets.Domain",
    "src/Modules/FixedAssets/Accounting.FixedAssets.Application",
    "src/Modules/FixedAssets/Accounting.FixedAssets.Infrastructure"
)

foreach ($project in $projects) {
    switch -Wildcard ($project) {
        "*Domain" {
            $folders = @(
                "Categories/Entities", "Categories/Enums", "Categories/Interfaces",
                "Assets/Entities", "Assets/Enums", "Assets/Interfaces",
                "Depreciation/Entities", "Depreciation/Enums", "Depreciation/Interfaces",
                "Transfers/Entities", "Transfers/Enums", "Transfers/Interfaces",
                "Disposal/Entities", "Disposal/Enums", "Disposal/Interfaces"
            )
        }
        "*Application" {
            $folders = @(
                "Categories/DTOs", "Categories/Services",
                "Assets/DTOs", "Assets/Services",
                "Depreciation/DTOs", "Depreciation/Services",
                "Transfers/DTOs", "Transfers/Services",
                "Disposal/DTOs", "Disposal/Services"
            )
        }
        "*Infrastructure" {
            $folders = @(
                "Configurations",
                "Categories/Repositories",
                "Assets/Repositories",
                "Depreciation/Repositories",
                "Transfers/Repositories",
                "Disposal/Repositories"
            )
        }
    }

    foreach ($folder in $folders) {
        New-Item -ItemType Directory -Force -Path "$project/$folder" | Out-Null
    }
}


\[
\text{Gain/Loss} = \text{Disposal Proceeds} - \text{Net Book Value}
\]

Positive result: gain.

Negative result: loss.

Zero: no gain or loss.


## Asset Categories
Before creating Asset Categories, required 3 GL accounts

Account code	Account name	                                Account type
1500	        Office Equipment	                            Asset (1)
1510	        Accumulated Depreciation – Office Equipment	  Asset (1)
5200	        Depreciation Expense	                        Expense (5)

### Post /api/general-ledger/accounts - 1500
{
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "1500",
  "name": "Office Equipment",
  "accountType": 1,
  "accountCategory": 2,
  "cashFlowCategory": 4,
  "isCashOrCashEquivalent": false,
  "level": 1,
  "isPostingAllowed": true
}
{
  "id": "122791e0-a95e-4986-8d66-b48adf426f8a",
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "1500",
  "name": "Office Equipment",
  "accountType": 1,
  "accountCategory": 2,
  "cashFlowCategory": 4,
  "isCashOrCashEquivalent": false,
  "isPostingAllowed": true,
  "isActive": true,
  "level": 1,
  "createdAtUtc": "2026-12-02T09:55:31.173906Z"
}

### Post /api/general-ledger/accounts - 1510

{
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "1510",
  "name": "Accumulated Depreciation - Office Equipment",
  "accountType": 1,
  "accountCategory": 2,
  "cashFlowCategory": 4,
  "isCashOrCashEquivalent": false,
  "level": 1,
  "isPostingAllowed": true
}
{
  "id": "7bed0632-ceb4-4089-b425-24722a9f2894",
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "1510",
  "name": "Accumulated Depreciation - Office Equipment",
  "accountType": 1,
  "accountCategory": 2,
  "cashFlowCategory": 4,
  "isCashOrCashEquivalent": false,
  "isPostingAllowed": true,
  "isActive": true,
  "level": 1,
  "createdAtUtc": "2026-12-02T09:56:08.845676Z"
}
### Post /api/general-ledger/accounts - 5200
{
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "5200",
  "name": "Depreciation Expense",
  "accountType": 5,
  "accountCategory": 9,
  "cashFlowCategory": 4,
  "isCashOrCashEquivalent": false,
  "level": 1,
  "isPostingAllowed": true
}
{
  "id": "6d7ee781-5055-4e48-bf28-76be0d03cc05",
  "chartOfAccountsId": "e7f4aad4-4e32-44ba-9d79-25644a9084cc",
  "parentAccountId": null,
  "code": "5200",
  "name": "Depreciation Expense",
  "accountType": 5,
  "accountCategory": 9,
  "cashFlowCategory": 4,
  "isCashOrCashEquivalent": false,
  "isPostingAllowed": true,
  "isActive": true,
  "level": 1,
  "createdAtUtc": "2026-12-02T09:56:38.794226Z"
}

### POST /api/fixed-assets/categories
curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/categories?accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -H 'Content-Type: application/json' \
  -d '{
  "code": "OFFICE-EQUIP",
  "name": "Office Equipment",
  "description": "Office equipment and computer hardware",
  "assetAccountId": "122791e0-a95e-4986-8d66-b48adf426f8a",
  "accumulatedDepreciationAccountId": "7bed0632-ceb4-4089-b425-24722a9f2894",
  "depreciationExpenseAccountId": "6d7ee781-5055-4e48-bf28-76be0d03cc05",
  "defaultDepreciationMethod": 1,
  "defaultUsefulLifeMonths": 36,
  "defaultResidualValuePercentage": 10
}'
{
  "id": "960d1191-c1ef-45b1-88f5-3af2136295bb",
  "code": "OFFICE-EQUIP",
  "name": "Office Equipment",
  "description": "Office equipment and computer hardware",
  "assetAccountId": "122791e0-a95e-4986-8d66-b48adf426f8a",
  "accumulatedDepreciationAccountId": "7bed0632-ceb4-4089-b425-24722a9f2894",
  "depreciationExpenseAccountId": "6d7ee781-5055-4e48-bf28-76be0d03cc05",
  "defaultDepreciationMethod": 1,
  "defaultUsefulLifeMonths": 36,
  "defaultResidualValuePercentage": 10,
  "isActive": true,
  "createdAtUtc": "2026-12-02T10:05:19.2065426Z",
  "updatedAtUtc": "2026-12-02T10:05:19.2065426Z"
}

### Create the Fixed Asset
curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets?accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -H 'Content-Type: application/json' \
  -d '{
  "categoryId": "960d1191-c1ef-45b1-88f5-3af2136295bb",
  "assetCode": "FA-TEST-001",
  "name": "Test Office Laptop",
  "description": "Fixed asset management API test",
  "serialNumber": "LAPTOP-TEST-001",
  "acquisitionType": 1,
  "acquisitionDate": "2026-12-02",
  "capitalizationDate": "2026-12-02",
  "acquisitionCost": 5000,
  "residualValue": 500,
  "currencyCode": "AED",
  "depreciationMethod": 1,
  "depreciationFrequency": 1,
  "usefulLifeMonths": 36
}'
{
  "id": "32079248-232d-4bb9-a17c-e06ae8512cc2",
  "categoryId": "960d1191-c1ef-45b1-88f5-3af2136295bb",
  "assetCode": "FA-TEST-001",
  "name": "Test Office Laptop",
  "description": "Fixed asset management API test",
  "serialNumber": "LAPTOP-TEST-001",
  "acquisitionType": 1,
  "acquisitionDate": "2026-12-02",
  "capitalizationDate": "2026-12-02",
  "acquisitionCost": 5000,
  "residualValue": 500,
  "accumulatedDepreciation": 0,
  "netBookValue": 5000,
  "currencyCode": "AED",
  "depreciationMethod": 1,
  "depreciationFrequency": 1,
  "usefulLifeMonths": 36,
  "status": 2,
  "createdAtUtc": "2026-12-02T10:07:32.2711391Z",
  "updatedAtUtc": "2026-12-02T10:07:32.2718889Z"
}

### Depreciation

Expected monthly depreciation:
\[
\frac{5000-500}{36} = 125
\]

Expected monthly depreciation
AED 125.00

curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/depreciations?accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -H 'Content-Type: application/json' \
  -d '{
  "fixedAssetId": "32079248-232d-4bb9-a17c-e06ae8512cc2",
  "periodStartDate": "2026-12-01",
  "periodEndDate": "2026-12-31",
  "depreciationAmount": 125
}'
{
  "id": "db6805a9-815b-4b4f-a975-ad7c167da26b",
  "fixedAssetId": "32079248-232d-4bb9-a17c-e06ae8512cc2",
  "periodStartDate": "2026-12-01",
  "periodEndDate": "2026-12-31",
  "depreciationAmount": 125,
  "accumulatedDepreciationBefore": 0,
  "accumulatedDepreciationAfter": 125,
  "journalEntryId": null,
  "status": 1,
  "createdAtUtc": "2026-12-02T10:15:07.8696842Z",
  "postedAtUtc": null,
  "reversedAtUtc": null
}

### Disposals

curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/disposals?accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -H 'Content-Type: application/json' \
  -d '{
  "fixedAssetId": "32079248-232d-4bb9-a17c-e06ae8512cc2",
  "disposalMethod": 1,
  "disposalDate": "2026-12-15",
  "disposalProceeds": 4000,
  "description": "Test sale of office laptop"
}'
{
  "id": "917be16b-f62d-48d3-ba46-a8f40048d22c",
  "fixedAssetId": "32079248-232d-4bb9-a17c-e06ae8512cc2",
  "disposalMethod": 1,
  "disposalDate": "2026-12-15",
  "originalCost": 5000,
  "accumulatedDepreciation": 125,
  "netBookValue": 4875,
  "disposalProceeds": 4000,
  "gainOrLoss": -875,
  "currencyCode": "AED",
  "description": "Test sale of office laptop",
  "journalEntryId": null,
  "createdAtUtc": "2026-12-02T10:27:52.392388Z",
  "postedAtUtc": null
}

### Transfer

curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/transfers?accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -H 'Content-Type: application/json' \
  -d '{
  "fixedAssetId": "32079248-232d-4bb9-a17c-e06ae8512cc2",
  "fromCompanyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "toCompanyId": "1142aec1-0efb-4490-b10e-46254761f9b8",
  "transferDate": "2026-12-20",
  "fromAccountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "toAccountingBookId": "03b220c6-7e93-4bc7-a7eb-9d8c98063a47",
  "reason": "Test inter-company transfer of office laptop"
}'
{
  "id": "fb9fbd96-faae-4b20-8716-81b86320cc38",
  "fixedAssetId": "32079248-232d-4bb9-a17c-e06ae8512cc2",
  "fromCompanyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "toCompanyId": "1142aec1-0efb-4490-b10e-46254761f9b8",
  "fromAccountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "toAccountingBookId": "03b220c6-7e93-4bc7-a7eb-9d8c98063a47",
  "transferDate": "2026-12-20",
  "reason": "Test inter-company transfer of office laptop",
  "status": 1,
  "journalEntryId": null,
  "createdAtUtc": "2026-12-02T10:49:15.0046648Z",
  "postedAtUtc": null
}

\[
\text{Period Rate}=\frac{2\times\text{Months in Period}}{\text{Useful Life in Months}}
\]

\[
\text{Depreciation}=\text{Opening Net Book Value}\times\text{Period Rate}
\]

#### Inter Company Settings

Due From: 1300 – Accounts Receivable Control

Due To: 2100 – Accounts Payable

curl -X 'PUT' \
  'http://localhost:5030/api/fixed-assets/intercompany-settings/a58e9953-c92c-4678-bcfd-d427aac0f775' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -H 'Content-Type: application/json' \
  -d '{
  "dueFromAccountId": "07b2c9dc-2180-4bae-91cb-6ef00cfc7fec",
  "dueToAccountId": "a51c6c04-0d6e-402b-a971-e70158505449"
}'
{
  "id": "ca5da79a-8c43-42cb-bef1-912e6956b903",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "dueFromAccountId": "07b2c9dc-2180-4bae-91cb-6ef00cfc7fec",
  "dueToAccountId": "a51c6c04-0d6e-402b-a971-e70158505449",
  "isActive": true,
  "createdAtUtc": "2026-12-03T06:45:37.204185Z",
  "updatedAtUtc": null
}

#### Transfer approval workflow.

Done, tested

## Approval configuration and authorization limits.

Done, tested with different users

## Asset revaluation and impairment.

\[
\text{NBV} =
\text{Acquisition Cost}
-\text{Accumulated Depreciation}
-\text{Accumulated Impairment}
+\text{Revaluation Adjustment}
\]

curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets?accountingBookId=03b220c6-7e93-4bc7-a7eb-9d8c98063a47' \
  -H 'accept: */*' \
  -H 'X-Company-Id: 1142aec1-0efb-4490-b10e-46254761f9b8' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9' \
  -H 'Content-Type: application/json' \
  -d '{
  "categoryId": "a553f000-04c2-4959-b42b-c6f03e93ffbe",
  "assetCode": "FA-TRANSFER-GUARD-001",
  "name": "Transfer Safeguard Test Asset",
  "description": "Test asset for agreed valuation posting safeguard",
  "serialNumber": "TRANSFER-GUARD-001",
  "acquisitionType": 1,
  "acquisitionDate": "2026-12-04",
  "capitalizationDate": "2026-12-04",
  "acquisitionCost": 5000,
  "residualValue": 500,
  "currencyCode": "AED",
  "depreciationMethod": 1,
  "depreciationFrequency": 1,
  "usefulLifeMonths": 36
}'

{
  "id": "29602ee7-8a9a-4e14-9065-21494b136618",
  "categoryId": "a553f000-04c2-4959-b42b-c6f03e93ffbe",
  "assetCode": "FA-TRANSFER-GUARD-001",
  "name": "Transfer Safeguard Test Asset",
  "description": "Test asset for agreed valuation posting safeguard",
  "serialNumber": "TRANSFER-GUARD-001",
  "acquisitionType": 1,
  "acquisitionDate": "2026-12-04",
  "capitalizationDate": "2026-12-04",
  "acquisitionCost": 5000,
  "residualValue": 500,
  "accumulatedDepreciation": 0,
  "netBookValue": 5000,
  "currencyCode": "AED",
  "depreciationMethod": 1,
  "depreciationFrequency": 1,
  "usefulLifeMonths": 36,
  "estimatedTotalUnits": null,
  "productionUnitOfMeasure": null,
  "status": 2,
  "createdAtUtc": "2026-12-04T09:45:02.4163533Z",
  "updatedAtUtc": "2026-12-04T09:45:02.4166904Z"
}

## Physical verification.

curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/physical-verifications/a58e9953-c92c-4678-bcfd-d427aac0f775' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -H 'Content-Type: application/json' \
  -d '{
  "referenceNumber": "PV-2026-001",
  "name": "Annual Fixed Asset Physical Verification 2026",
  "description": "Annual physical verification of registered fixed assets.",
  "verificationDate": "2026-12-08"
}'

{
  "id": "13873206-d8b1-4282-93ed-84711d91901a",
  "companyId": "f5748c06-d9a8-48ab-97bd-0b22d2718ef0",
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "referenceNumber": "PV-2026-001",
  "name": "Annual Fixed Asset Physical Verification 2026",
  "description": "Annual physical verification of registered fixed assets.",
  "verificationDate": "2026-12-08",
  "completionDate": null,
  "status": 1,
  "createdByUserId": "01a20c98-06a2-7525-951c-8e99938cf764",
  "completedByUserId": null,
  "createdAtUtc": "2026-12-08T15:24:55.2281226Z",
  "completedAtUtc": null
}

curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/physical-verifications/a58e9953-c92c-4678-bcfd-d427aac0f775/13873206-d8b1-4282-93ed-84711d91901a/start' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -d ''

{
  "verificationId": "13873206-d8b1-4282-93ed-84711d91901a",
  "registeredAssetsAdded": 3,
  "message": "Physical verification campaign started successfully."
}

curl -X 'GET' \
  'http://localhost:5030/api/fixed-assets/physical-verifications/a58e9953-c92c-4678-bcfd-d427aac0f775/13873206-d8b1-4282-93ed-84711d91901a/report' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...'

  {
  "verificationId": "13873206-d8b1-4282-93ed-84711d91901a",
  "referenceNumber": "PV-2026-001",
  "campaignName": "Annual Fixed Asset Physical Verification 2026",
  "verificationDate": "2026-12-08",
  "completionDate": null,
  "status": 2,
  "totalRegisteredAssets": 3,
  "totalItems": 3,
  "verifiedAssets": 3,
  "missingAssets": 0,
  "damagedAssets": 0,
  "locationMismatchAssets": 0,
  "pendingInspectionAssets": 0,
  "unregisteredAssets": 0,
  "outstandingDiscrepancies": 0,
  "completionPercentage": 100,
  "items": [
    {
      "id": "b3066fd7-0279-45ef-b3bb-0ec997effc6f",
      "fixedAssetId": "d090b2b1-880d-489e-84b0-9867ba66134e",
      "assetCode": "FA-DDB-TEST-001",
      "assetName": "Declining Balance Test Asset",
      "expectedLocation": null,
      "actualLocation": "Main Office - Floor 2",
      "result": 1,
      "conditionNotes": "Good condition. No visible damage.",
      "verificationNotes": "Asset code and description match the register.",
      "verifiedByUserId": "01a20c98-06a2-7525-951c-8e99938cf764",
      "verifiedAtUtc": "2026-12-08T15:31:29.769111Z"
    },
    {
      "id": "1c1bbd49-b4d4-4c67-999c-577ea1caadac",
      "fixedAssetId": "01370d18-649a-4c2a-bc74-829091f9b040",
      "assetCode": "FA-TRANSFER-TEST-002",
      "assetName": "Intercompany Transfer Test Asset 002",
      "expectedLocation": null,
      "actualLocation": "Main Office - Floor 1",
      "result": 1,
      "conditionNotes": "Good condition. No visible damage.",
      "verificationNotes": "Asset identification matches the register.",
      "verifiedByUserId": "01a20c98-06a2-7525-951c-8e99938cf764",
      "verifiedAtUtc": "2026-12-08T15:32:21.339778Z"
    },
    {
      "id": "8f555769-c9dd-4b95-ba41-3eee6c2f30eb",
      "fixedAssetId": "d6b0ba94-684e-4218-be05-0462df580600",
      "assetCode": "FA-UP-TEST-001",
      "assetName": "Production Machine Test",
      "expectedLocation": null,
      "actualLocation": "Production Area",
      "result": 1,
      "conditionNotes": "Good operating condition.",
      "verificationNotes": "Physical asset and identification details match the register.",
      "verifiedByUserId": "01a20c98-06a2-7525-951c-8e99938cf764",
      "verifiedAtUtc": "2026-12-08T15:33:04.435771Z"
    }
  ]
}

### Inspect one by one all three items

{
  "result": 1,
  "actualLocation": "Main Office - Floor 2",
  "conditionNotes": "Good condition. No visible damage.",
  "verificationNotes": "Asset code and description match the register."
}
{
  "id": "b3066fd7-0279-45ef-b3bb-0ec997effc6f",
  "verificationId": "13873206-d8b1-4282-93ed-84711d91901a",
  "fixedAssetId": "d090b2b1-880d-489e-84b0-9867ba66134e",
  "assetCode": "FA-DDB-TEST-001",
  "assetName": "Declining Balance Test Asset",
  "expectedLocation": null,
  "actualLocation": "Main Office - Floor 2",
  "result": 1,
  "conditionNotes": "Good condition. No visible damage.",
  "verificationNotes": "Asset code and description match the register.",
  "verifiedByUserId": "01a20c98-06a2-7525-951c-8e99938cf764",
  "verifiedAtUtc": "2026-12-08T15:31:29.7691116Z"
}

{
  "result": 1,
  "actualLocation": "Main Office - Floor 1",
  "conditionNotes": "Good condition. No visible damage.",
  "verificationNotes": "Asset identification matches the register."
}
{
  "id": "1c1bbd49-b4d4-4c67-999c-577ea1caadac",
  "verificationId": "13873206-d8b1-4282-93ed-84711d91901a",
  "fixedAssetId": "01370d18-649a-4c2a-bc74-829091f9b040",
  "assetCode": "FA-TRANSFER-TEST-002",
  "assetName": "Intercompany Transfer Test Asset 002",
  "expectedLocation": null,
  "actualLocation": "Main Office - Floor 1",
  "result": 1,
  "conditionNotes": "Good condition. No visible damage.",
  "verificationNotes": "Asset identification matches the register.",
  "verifiedByUserId": "01a20c98-06a2-7525-951c-8e99938cf764",
  "verifiedAtUtc": "2026-12-08T15:32:21.3397785Z"
}
curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/physical-verifications/a58e9953-c92c-4678-bcfd-d427aac0f775/13873206-d8b1-4282-93ed-84711d91901a/items/8f555769-c9dd-4b95-ba41-3eee6c2f30eb/inspect' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9....' \
  -H 'Content-Type: application/json' \
  -d '{
  "result": 1,
  "actualLocation": "Production Area",
  "conditionNotes": "Good operating condition.",
  "verificationNotes": "Physical asset and identification details match the register."
}'
{
  "id": "8f555769-c9dd-4b95-ba41-3eee6c2f30eb",
  "verificationId": "13873206-d8b1-4282-93ed-84711d91901a",
  "fixedAssetId": "d6b0ba94-684e-4218-be05-0462df580600",
  "assetCode": "FA-UP-TEST-001",
  "assetName": "Production Machine Test",
  "expectedLocation": null,
  "actualLocation": "Production Area",
  "result": 1,
  "conditionNotes": "Good operating condition.",
  "verificationNotes": "Physical asset and identification details match the register.",
  "verifiedByUserId": "01a20c98-06a2-7525-951c-8e99938cf764",
  "verifiedAtUtc": "2026-12-08T15:33:04.4357717Z"
}

### Submit

curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/physical-verifications/a58e9953-c92c-4678-bcfd-d427aac0f775/13873206-d8b1-4282-93ed-84711d91901a/submit-for-review' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -d ''

{
  "verificationId": "13873206-d8b1-4282-93ed-84711d91901a",
  "submittedItems": 3,
  "message": "Physical verification submitted for review."
}

curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/physical-verifications/a58e9953-c92c-4678-bcfd-d427aac0f775/13873206-d8b1-4282-93ed-84711d91901a/complete' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -d ''

  {
  "verificationId": "13873206-d8b1-4282-93ed-84711d91901a",
  "status": 4,
  "message": "Physical verification campaign completed successfully."
}

curl -X 'GET' \
  'http://localhost:5030/api/fixed-assets/physical-verifications/a58e9953-c92c-4678-bcfd-d427aac0f775/13873206-d8b1-4282-93ed-84711d91901a/audit-history' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9'

  [
  {
    "id": "4067fbbf-9939-4b62-932b-d3a600f7b189",
    "verificationId": "13873206-d8b1-4282-93ed-84711d91901a",
    "verificationItemId": null,
    "action": 1,
    "previousValue": null,
    "newValue": "Draft",
    "description": "Physical verification campaign created.",
    "performedByUserId": "01a20c98-06a2-7525-951c-8e99938cf764",
    "performedAtUtc": "2026-12-08T15:24:55.29858Z"
  },
  {
    "id": "ee539f3a-4f86-41d0-974a-a1ed2a4968e4",
    "verificationId": "13873206-d8b1-4282-93ed-84711d91901a",
    "verificationItemId": null,
    "action": 2,
    "previousValue": "Draft",
    "newValue": "InProgress",
    "description": "Campaign started with 3 registered assets.",
    "performedByUserId": "01a20c98-06a2-7525-951c-8e99938cf764",
    "performedAtUtc": "2026-12-08T15:26:48.828726Z"
  },
  {
    "id": "fd2ef1e4-a6ad-4f72-bf97-27b1f6848096",
    "verificationId": "13873206-d8b1-4282-93ed-84711d91901a",
    "verificationItemId": "b3066fd7-0279-45ef-b3bb-0ec997effc6f",
    "action": 3,
    "previousValue": "Result=PendingInspection; ActualLocation=; ConditionNotes=; VerificationNotes=",
    "newValue": "Result=Verified; ActualLocation=Main Office - Floor 2; ConditionNotes=Good condition. No visible damage.; VerificationNotes=Asset code and description match the register.",
    "description": "Inspection recorded for asset FA-DDB-TEST-001.",
    "performedByUserId": "01a20c98-06a2-7525-951c-8e99938cf764",
    "performedAtUtc": "2026-12-08T15:31:29.76917Z"
  },
  {
    "id": "7ba4ceec-7e36-4287-bd27-4ea4f60b2822",
    "verificationId": "13873206-d8b1-4282-93ed-84711d91901a",
    "verificationItemId": "1c1bbd49-b4d4-4c67-999c-577ea1caadac",
    "action": 3,
    "previousValue": "Result=PendingInspection; ActualLocation=; ConditionNotes=; VerificationNotes=",
    "newValue": "Result=Verified; ActualLocation=Main Office - Floor 1; ConditionNotes=Good condition. No visible damage.; VerificationNotes=Asset identification matches the register.",
    "description": "Inspection recorded for asset FA-TRANSFER-TEST-002.",
    "performedByUserId": "01a20c98-06a2-7525-951c-8e99938cf764",
    "performedAtUtc": "2026-12-08T15:32:21.339784Z"
  },
  {
    "id": "5db789b9-1b02-4a1a-b916-bec2b301508c",
    "verificationId": "13873206-d8b1-4282-93ed-84711d91901a",
    "verificationItemId": "8f555769-c9dd-4b95-ba41-3eee6c2f30eb",
    "action": 3,
    "previousValue": "Result=PendingInspection; ActualLocation=; ConditionNotes=; VerificationNotes=",
    "newValue": "Result=Verified; ActualLocation=Production Area; ConditionNotes=Good operating condition.; VerificationNotes=Physical asset and identification details match the register.",
    "description": "Inspection recorded for asset FA-UP-TEST-001.",
    "performedByUserId": "01a20c98-06a2-7525-951c-8e99938cf764",
    "performedAtUtc": "2026-12-08T15:33:04.435776Z"
  },
  {
    "id": "dadab9ef-e9ad-45e2-9dc6-20e137ea032c",
    "verificationId": "13873206-d8b1-4282-93ed-84711d91901a",
    "verificationItemId": null,
    "action": 4,
    "previousValue": "InProgress",
    "newValue": "PendingReview",
    "description": "Campaign submitted for review with 3 inspected items.",
    "performedByUserId": "01a20c98-06a2-7525-951c-8e99938cf764",
    "performedAtUtc": "2026-12-08T15:35:05.047659Z"
  },
  {
    "id": "fdae1612-7cad-49d0-bbf1-a31fce7fb179",
    "verificationId": "13873206-d8b1-4282-93ed-84711d91901a",
    "verificationItemId": null,
    "action": 5,
    "previousValue": "PendingReview",
    "newValue": "Completed",
    "description": "Campaign completed after reviewing 3 inspection items.",
    "performedByUserId": "01a20c98-06a2-7525-951c-8e99938cf764",
    "performedAtUtc": "2026-12-08T15:35:59.850978Z"
  }
]

## Tax depreciation.



## Asset reporting and analytics.

Export in Excel & Pdf

## Lease management.



## Maintenance management.



## Insurance management.

### Add Insurance Policy

curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/insurance/policies' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -H 'Content-Type: application/json' \
  -d '{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "policyNumber": "INS-2026-001",
  "insurerName": "ABC Insurance Company",
  "insurerContact": "insurance@example.com",
  "coverageType": 1,
  "policyStartDate": "2026-12-01",
  "policyEndDate": "2027-11-30",
  "coverageAmount": 500000,
  "premiumAmount": 15000,
  "currencyCode": "AED",
  "description": "Annual fixed asset insurance policy"
}'
{
  "policyId": "09929d37-10b6-45d6-8153-f51274e6de77"
}

### activate
curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/insurance/policies/09929d37-10b6-45d6-8153-f51274e6de77/activate?accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -d ''

204

### coverage

curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/insurance/policies/09929d37-10b6-45d6-8153-f51274e6de77/coverage' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -H 'Content-Type: application/json' \
  -d '{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "fixedAssetId": "d090b2b1-880d-489e-84b0-9867ba66134e",
  "insuredValue": 125000
}'

{
  "coverageId": "d92ea554-1337-46a4-afe1-e5c38982e68e"
}

curl -X 'PUT' \
  'http://localhost:5030/api/fixed-assets/insurance/policies/09929d37-10b6-45d6-8153-f51274e6de77/coverage/d92ea554-1337-46a4-afe1-e5c38982e68e' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -H 'Content-Type: application/json' \
  -d '{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "insuredValue": 135000
}'
204

### Claim

curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/insurance/policies/09929d37-10b6-45d6-8153-f51274e6de77/claims' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -H 'Content-Type: application/json' \
  -d '{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "fixedAssetId": "d090b2b1-880d-489e-84b0-9867ba66134e",
  "claimNumber": "CLM-2026-001",
  "incidentDate": "2026-12-05",
  "claimDate": "2026-12-08",
  "incidentDescription": "Damage to insured equipment during normal operations.",
  "claimedAmount": 25000
}'
200
{
  "claimId": "bd9c74fb-ad7d-45ea-98d2-33001278415d"
}

#### Claim - Submit
curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/insurance/claims/bd9c74fb-ad7d-45ea-98d2-33001278415d/submit?accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -d ''
204

#### Claim - start_review
curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/insurance/claims/bd9c74fb-ad7d-45ea-98d2-33001278415d/start-review?accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9....' \
  -d ''
204

#### Claim - approve
curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/insurance/claims/bd9c74fb-ad7d-45ea-98d2-33001278415d/approve' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9....' \
  -H 'Content-Type: application/json' \
  -d '{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "approvedAmount": 20000,
  "resolutionNotes": "Claim approved after reviewing the supporting evidence."
}'
204

#### Claim - settle
curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/insurance/claims/bd9c74fb-ad7d-45ea-98d2-33001278415d/settle' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -H 'Content-Type: application/json' \
  -d '{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "settledAmount": 20000
}'
204

#### premium-payments

curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/insurance/policies/09929d37-10b6-45d6-8153-f51274e6de77/premium-payments' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -H 'Content-Type: application/json' \
  -d '{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "paymentDate": "2026-12-08",
  "amount": 15000,
  "currencyCode": "AED",
  "paymentReference": "PREM-PAY-2026-001",
  "notes": "Annual insurance premium payment."
}'
{
  "paymentId": "6ebb3b4e-a7f2-4835-998e-3705d41f6a8e"
}

#### Renew Policy

curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/insurance/policies/09929d37-10b6-45d6-8153-f51274e6de77/renew' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -H 'Content-Type: application/json' \
  -d '{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "newPolicyNumber": "INS-2027-001",
  "newStartDate": "2027-12-01",
  "newEndDate": "2028-11-30",
  "newCoverageAmount": 500000,
  "newPremiumAmount": 16000
}'
{
  "policyId": "f94a6f8d-8e77-4bf2-adc1-8b26e6a8a76c"
}

#### Activate New Policy

curl -X 'POST' \
  'http://localhost:5030/api/fixed-assets/insurance/policies/f94a6f8d-8e77-4bf2-adc1-8b26e6a8a76c/activate?accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -d ''

  204

#### report coverage

curl -X 'GET' \
  'http://localhost:5030/api/fixed-assets/insurance/reports/coverage?accountingBookId=a58e9953-c92c-4678-bcfd-d427aac0f775' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9'
  200
[
  {
    "policyId": "f94a6f8d-8e77-4bf2-adc1-8b26e6a8a76c",
    "policyNumber": "INS-2027-001",
    "insurerName": "ABC Insurance Company",
    "coverageType": 1,
    "currencyCode": "AED",
    "policyCoverageLimit": 500000,
    "insuredAssetCount": 1,
    "totalInsuredValue": 135000,
    "remainingCoverage": 365000,
    "policyStartDate": "2027-12-01",
    "policyEndDate": "2028-11-30"
  }
]

#### Insurance GL Accounts Settings

curl -X 'PUT' \
  'http://localhost:5030/api/fixed-assets/insurance/settings' \
  -H 'accept: */*' \
  -H 'X-Company-Id: f5748c06-d9a8-48ab-97bd-0b22d2718ef0' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' \
  -H 'Content-Type: application/json' \
  -d '{
  "accountingBookId": "a58e9953-c92c-4678-bcfd-d427aac0f775",
  "insuranceRecoveryAccountId": "e8c327d2-916e-4c40-9215-5f07edb249d2",
  "insuranceReceivableAccountId": "07b2c9dc-2180-4bae-91cb-6ef00cfc7fec",
  "insurancePremiumExpenseAccountId": "8839f829-7f51-4e0b-bc0c-a76f57e0ad6b"
}'

204



## Bulk import/export and integrations.


# 1. Inventory Management - Not started

- Inventory items and categories
- Warehouses and stock locations
- Goods receipts and issues
- Stock transfers and adjustments
- FIFO, weighted-average costing
- Inventory valuation
- Stock counts
- Inventory-to-GL integration
  
# 2. Procurement & Purchasing -   Not started
  
## - Purchase requisitions
## - Purchase orders
## - Supplier quotations
## - Goods received notes
## - Purchase approvals
## - Three-way matching with supplier bills
  
# 3. Payroll Management -  Not started
  
## - Employee records
## - Salary structures
## - Payroll processing
## - Allowances and deductions
## - Leave and benefits
## - Payroll journals
  
# 4. Tax Management - Not started

## - VAT/GST configuration
## - Input and output tax
## - Tax codes
## - Tax returns
## - Withholding tax
## - Tax reconciliation
  
# 5. Manufacturing & Production - Not started

## - Bill of materials
## - Production orders
## - Raw materials consumption
## - Work in progress
## - Finished goods
## - Production costing
  
# 6. Budgeting & Financial Planning - Not started

## - Departmental budgets
## - Operating expense budgets
## - Revenue budgets
## - Cash flow budgets
## - Budget revisions
## - Actual versus budget reporting
  
# 7. Financial Reporting & Consolidation - Not started

## - Balance sheet
## - Income statement
## - Cash flow statement
## - Changes in equity
## - Consolidation across companies
## - Intercompany eliminations
## - Multi-currency consolidation