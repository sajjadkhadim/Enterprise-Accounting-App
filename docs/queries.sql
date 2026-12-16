public.customer_invoicespublic.customer_invoices
SELECT
    migration_id,
    product_version
FROM public."__EFMigrationsHistory";

SELECT migration_id, product_version
FROM public."__IdentityMigrationsHistory";

 SELECT migration_id, product_version
      FROM public."__IdentityMigrationsHistory"
      ORDER BY migration_id;
	  
SELECT *
FROM public."__IdentityMigrationsHistory";

SELECT
    table_schema,
    table_name,
    column_name,
    data_type
FROM information_schema.columns
WHERE table_name IN (
    '__IdentityMigrationsHistory',
    '__EFMigrationsHistory'
)
ORDER BY table_name, ordinal_position;

SELECT
    schemaname,
    tablename
FROM pg_tables
WHERE tablename IN (
    '__IdentityMigrationsHistory',
    '__EFMigrationsHistory'
);


SELECT
    table_name
FROM information_schema.tables
WHERE table_schema = 'public'
  AND table_name IN (
      'users',
      'roles',
      'user_roles',
      'tenant_memberships'
  )
ORDER BY table_name;

Select * from public.tenants;


CREATE DATABASE enterprise_accounting_test
OWNER accounting_user;


SELECT
    id,
    tenant_id,
    name,
    code,
    is_active
FROM companies
ORDER BY created_at_utc;

Select * from public.fiscal_periods



CREATE USER payroll_admin
WITH PASSWORD 'LocalDev_Payroll_2026_StrongPassword';


CREATE DATABASE "EnterprisePayrollDb"
WITH OWNER = payroll_admin
ENCODING = 'UTF8';

SELECT version();
SELECT current_database(), current_user;

SELECT
    table_schema,
    table_name
FROM information_schema.tables
WHERE table_name = '__EFMigrationsHistory';


SELECT
    table_schema,
    table_name
FROM information_schema.tables
WHERE table_schema = 'payroll'
  -- AND table_type = 'BASE TABLE'
ORDER BY table_name;

SELECT
    id,
    name,
    company_id,
    accounting_book_id,
    start_date,
    end_date,
    status
FROM fiscal_periods
WHERE company_id = 'f5748c06-d9a8-48ab-97bd-0b22d2718ef0'
ORDER BY start_date;


SELECT
    a.id,
    a.code,
    a.name,
    a.account_type,
    a.account_category,
    a.is_active,
    a.is_posting_allowed,
    c.accounting_book_id
FROM accounts a
JOIN charts_of_accounts c
    ON c.id = a.chart_of_accounts_id
WHERE a.tenant_id = (
    SELECT tenant_id
    FROM companies
    WHERE id = 'f5748c06-d9a8-48ab-97bd-0b22d2718ef0'
)
AND c.accounting_book_id = 'a58e9953-c92c-4678-bcfd-d427aac0f775'
-- AND a.account_type = 5
AND a.is_active = true
AND a.is_posting_allowed = true
ORDER BY a.code;



SELECT
    a.id AS account_id,
    a.code,
    a.name,
    a.tenant_id AS account_tenant_id,
    c.tenant_id AS chart_tenant_id,
    co.tenant_id AS company_tenant_id,
    a.chart_of_accounts_id,
    c.accounting_book_id,
    a.is_active,
    a.is_posting_allowed
FROM accounts a
JOIN charts_of_accounts c
    ON c.id = a.chart_of_accounts_id
JOIN companies co
    ON co.id = 'f5748c06-d9a8-48ab-97bd-0b22d2718ef0'
WHERE a.id = '8839f829-7f51-4e0b-bc0c-a76f57e0ad6b';


SELECT
    a.id AS account_id,
    a.code,
    a.is_active AS account_active,
    a.is_posting_allowed,
    c.id AS chart_id,
    c.is_active AS chart_active,
    c.accounting_book_id,
    b.id AS book_id,
    b.is_active AS book_active,
    b.company_id AS book_company_id,
    b.tenant_id AS book_tenant_id
FROM accounts a
JOIN charts_of_accounts c
    ON c.id = a.chart_of_accounts_id
JOIN accounting_books b
    ON b.id = c.accounting_book_id
WHERE a.id = '8839f829-7f51-4e0b-bc0c-a76f57e0ad6b';


SELECT
    a.id,
    a.code,
    a.name,
    a.account_type,
    a.account_category,
    a.is_active,
    a.is_posting_allowed,
    c.accounting_book_id
FROM accounts a
JOIN charts_of_accounts c
    ON c.id = a.chart_of_accounts_id
WHERE a.tenant_id = '229051b8-dfbd-4286-8de0-7bb9849ffc73'
  AND c.id = 'e7f4aad4-4e32-44ba-9d79-25644a9084cc'
  -- AND a.account_type = 1
  AND a.is_active = TRUE
  AND a.is_posting_allowed = TRUE
ORDER BY a.code;


SELECT
    b.id AS bill_id,
    b.bill_number,
    b.total_amount,
    b.status AS bill_status,
    COALESCE(SUM(
        CASE
            WHEN p.status = 2 THEN a.amount
            ELSE 0
        END
    ), 0) AS posted_payments,
    b.total_amount - COALESCE(SUM(
        CASE
            WHEN p.status = 2 THEN a.amount
            ELSE 0
        END
    ), 0) AS outstanding_balance
FROM supplier_bills b
LEFT JOIN supplier_payment_allocations a
    ON a.supplier_bill_id = b.id
LEFT JOIN supplier_payments p
    ON p.id = a.supplier_payment_id
WHERE b.id = '1dcb033b-e541-49d9-922c-21121ed5d4f5'
GROUP BY b.id, b.bill_number, b.total_amount, b.status;


SELECT
    column_name,
    data_type
FROM information_schema.columns
WHERE table_name = 'supplier_bills'
ORDER BY ordinal_position;
SELECT * FROM users;
SELECT * FROM public.user_roles;
SELECT * FROM public.roles
select * from public.customer_invoices;
select * from public.fiscal_periods
select * from public.customers
SELECT * FROM bank_statements;
SELECT * FROM fixed_asset_transfers
SELECT * FROM public.fixed_asset_categories
SELECT
    id,
    statement_number,
    bank_account_id,
    statement_date,
    status
FROM bank_statements
ORDER BY created_at_utc DESC;
select * from public.accounts_receivable_settings;
SELECT *
                FROM customer_invoices
                WHERE id = '7dab1432-4f2b-4990-bcbe-b8a2e88e91a0'
                  AND tenant_id = ''
                  AND company_id = '';

SELECT
    table_name
FROM information_schema.tables
WHERE table_schema = 'public'
  AND table_name IN (
      'customer_credit_notes',
      'customer_credit_note_lines',
      'customer_credit_note_applications'
  )
ORDER BY table_name;

SELECT
    tc.table_name,
    tc.constraint_name,
    ccu.table_name AS referenced_table
FROM information_schema.table_constraints tc
JOIN information_schema.constraint_column_usage ccu
    ON tc.constraint_name = ccu.constraint_name
WHERE tc.constraint_type = 'FOREIGN KEY'
  AND tc.table_name IN (
      'customer_credit_note_lines',
      'customer_credit_note_applications'
  )
ORDER BY tc.table_name;
				  
SELECT
    b.id AS accounting_book_id,
    c.id AS chart_of_accounts_id,
    a.id AS account_id,
    a.code,
    a.name,
    a.account_type,
    a.account_category,
    a.is_active,
    a.is_posting_allowed
FROM accounting_books b
JOIN charts_of_accounts c
    ON c.accounting_book_id = b.id
JOIN accounts a
    ON a.chart_of_accounts_id = c.id
WHERE b.id = '03b220c6-7e93-4bc7-a7eb-9d8c98063a47'
  AND b.company_id = '1142aec1-0efb-4490-b10e-46254761f9b8'
ORDER BY a.code;

SELECT
    b.id AS accounting_book_id,
    c.id AS chart_of_accounts_id,
    a.id AS account_id,
    a.code,
    a.name,
    a.account_type,
    a.account_category,
    a.is_active,
    a.is_posting_allowed
FROM accounting_books b
JOIN charts_of_accounts c
    ON c.accounting_book_id = b.id
JOIN accounts a
    ON a.chart_of_accounts_id = c.id
WHERE b.id = 'a58e9953-c92c-4678-bcfd-d427aac0f775'
  AND b.company_id = 'f5748c06-d9a8-48ab-97bd-0b22d2718ef0'
ORDER BY a.code;

SELECT
    b.id AS accounting_book_id,
    b.company_id,
    b.name AS accounting_book_name,
    c.id AS chart_id,
    c.name AS chart_name
FROM accounting_books b
LEFT JOIN charts_of_accounts c
    ON c.accounting_book_id = b.id
WHERE b.company_id = '1142aec1-0efb-4490-b10e-46254761f9b8';

SELECT
    id,
    code,
    name,
    account_type,
    account_category,
    is_active,
    is_posting_allowed
FROM accounts
WHERE chart_of_accounts_id =
    '0a7dee39-e04e-45c6-beaf-ba3d46c2f6ad'
-- AND account_type = 'Liability' -- 2
-- AND account_category = 'CurrentLiability' -- 3
AND is_active = TRUE
AND is_posting_allowed = TRUE;

SELECT
    id,
    code,
    name,
    account_type,
    account_category
FROM accounts
WHERE chart_of_accounts_id =
    '0a7dee39-e04e-45c6-beaf-ba3d46c2f6ad'
AND account_type = 'Asset' -- 1
AND account_category = 'CurrentAsset' -- 1
AND is_active = TRUE
AND is_posting_allowed = TRUE;

SELECT
    company_id,
    accounting_book_id,
    name,
    start_date,
    end_date,
    status
FROM fiscal_periods
WHERE accounting_book_id IN (
    'a58e9953-c92c-4678-bcfd-d427aac0f775',
    '03b220c6-7e93-4bc7-a7eb-9d8c98063a47'
)
AND start_date <= '2026-12-20'
AND end_date >= '2026-12-20';

SELECT
    company_id,
    accounting_book_id,
    name,
    start_date,
    end_date,
    status
FROM fiscal_periods
WHERE accounting_book_id IN (
    'a58e9953-c92c-4678-bcfd-d427aac0f775',
    '03b220c6-7e93-4bc7-a7eb-9d8c98063a47'
)
AND name = 'FY 2026';

SELECT
    id,
    company_id,
    accounting_book_id,
    name,
    start_date,
    end_date,
    status
FROM fiscal_periods
WHERE accounting_book_id =
    '03b220c6-7e93-4bc7-a7eb-9d8c98063a47';

SELECT id, name, status
FROM fiscal_periods
WHERE accounting_book_id =
'a58e9953-c92c-4678-bcfd-d427aac0f775'
AND name = 'FY 2026';	

SELECT * FROM public.fixed_assets
SELECT * FROM fixed_asset_transfers
SELECT * FROM public.fixed_asset_categories

UPDATE fixed_asset_transfers
SET from_category_id = '960d1191-c1ef-45b1-88f5-3af2136295bb'
WHERE id = 'fb9fbd96-faae-4b20-8716-81b86320cc38'
  AND from_category_id IS NULL;
UPDATE fixed_asset_transfers
SET valuation_method = 1
WHERE valuation_method = 0;

SELECT
    id,
    from_category_id,
    to_category_id,
    status,
    source_journal_entry_id,
    destination_journal_entry_id
FROM fixed_asset_transfers
WHERE id = 'fb9fbd96-faae-4b20-8716-81b86320cc38'; 


SELECT
    id,
    fixed_asset_id,
    company_id,
    accounting_book_id,
    period_start_date,
    period_end_date,
    depreciation_amount,
    status,
    journal_entry_id
FROM fixed_asset_depreciations
WHERE tenant_id = '229051b8-dfbd-4286-8de0-7bb9849ffc73'
  AND fixed_asset_id = '32079248-232d-4bb9-a17c-e06ae8512cc2'
ORDER BY period_end_date;


SELECT
    id,
    created_at_utc,
    posted_at_utc,
    reversed_at_utc,
    status
FROM fixed_asset_depreciations
WHERE id = 'db6805a9-815b-4b4f-a975-ad7c167da26b';

SELECT
    id,
    status,
    source_reversal_journal_entry_id,
    destination_reversal_journal_entry_id,
    reversed_at_utc
FROM fixed_asset_transfers
WHERE id = 'fb9fbd96-faae-4b20-8716-81b86320cc38';

SELECT
    id,
    status,
    company_id,
    accounting_book_id,
    category_id
FROM fixed_assets
WHERE id = '32079248-232d-4bb9-a17c-e06ae8512cc2';

SELECT
    id,
    transfer_id,
    action,
    performed_by_user_id,
    performed_at_utc,
    reason
FROM fixed_asset_transfer_audit_logs
WHERE tenant_id = '229051b8-dfbd-4286-8de0-7bb9849ffc73'
  AND transfer_id = 'fb9fbd96-faae-4b20-8716-81b86320cc38'
ORDER BY performed_at_utc;

SELECT
    id,
    transfer_id,
    action,
    performed_by_user_id,
    performed_at_utc,
    reason
FROM fixed_asset_transfer_audit_logs
WHERE transfer_id = '3818a74e-67e6-4946-a5a8-4bda9ef7fdaf'
ORDER BY performed_at_utc;
SELECT
    action,
    performed_at_utc,
    performed_by_user_id,
    reason,
    previous_company_id,
    new_company_id,
    previous_accounting_book_id,
    new_accounting_book_id,
    previous_category_id,
    new_category_id,
    source_journal_entry_id,
    destination_journal_entry_id,
    source_reversal_journal_entry_id,
    destination_reversal_journal_entry_id
FROM fixed_asset_transfer_audit_logs
WHERE transfer_id = '3818a74e-67e6-4946-a5a8-4bda9ef7fdaf'
ORDER BY performed_at_utc;

SELECT
    je.id AS journal_id,
    je.journal_number,
    je.journal_date,
    je.status,
    jl.account_id,
    jl.debit_amount,
    jl.credit_amount
FROM journal_entries je
INNER JOIN journal_lines jl
    ON jl.journal_entry_id = je.id
WHERE je.accounting_book_id =
    'a58e9953-c92c-4678-bcfd-d427aac0f775'
  AND jl.account_id IN (
    '122791e0-a95e-4986-8d66-b48adf426f8a',
    '7bed0632-ceb4-4089-b425-24722a9f2894'
  )
  AND je.journal_date <= '2026-12-07'
ORDER BY je.journal_date, je.journal_number;

SELECT
    je.id AS journal_id,
    je.journal_number,
    je.journal_date,
    je.status,
    jl.account_id,
    a.code AS account_code,
    a.name AS account_name,
    jl.description,
    jl.debit_amount,
    jl.credit_amount
FROM journal_entries je
INNER JOIN journal_lines jl
    ON jl.journal_entry_id = je.id
LEFT JOIN accounts a
    ON a.id = jl.account_id
WHERE je.id IN (
    '758e4d3a-05bd-48b7-96d3-66f45209da69',
    '02277d3d-b1ab-4d40-ba7e-4f7e9731c8ae',
    '3ba10430-b7d3-496e-9036-a367ff1b8118',
    '53130a26-78ab-4ba2-a373-7a0504312edd',
    'f43101da-8881-435d-82e5-c318f1515caf',
    '0a077254-eb48-4c07-8687-ab6c8bb7d44c'
)
ORDER BY je.journal_number, jl.account_id;


SELECT
    id,
    journal_number,
    journal_date,
    journal_type,
    journal_source,
    status,
    description,
    reverses_journal_entry_id,
    reversed_by_journal_entry_id
FROM journal_entries
WHERE accounting_book_id =
    'a58e9953-c92c-4678-bcfd-d427aac0f775'
  AND journal_source = 5
ORDER BY journal_date, journal_number;

SELECT
    je.id,
    je.journal_number,
    je.journal_date,
    je.status,
    jl.account_id,
    a.code,
    a.name,
    jl.debit_amount,
    jl.credit_amount
FROM journal_entries je
JOIN journal_lines jl
    ON jl.journal_entry_id = je.id
JOIN accounts a
    ON a.id = jl.account_id
WHERE je.id =
    '9b10e29e-e64e-44c4-9fc1-1efac554396e'
ORDER BY a.code;

SELECT
    id,
    journal_number,
    journal_date,
    status,
    reverses_journal_entry_id,
    reversed_by_journal_entry_id
FROM journal_entries
WHERE id IN (
    '9b10e29e-e64e-44c4-9fc1-1efac554396e',
    'f43101da-8881-435d-82e5-c318f1515caf'
);

SELECT
    id,
    journal_number,
    journal_date,
    status,
    reverses_journal_entry_id,
    reversed_by_journal_entry_id
FROM journal_entries
WHERE id IN (
    '9b10e29e-e64e-44c4-9fc1-1efac554396e',
    'f43101da-8881-435d-82e5-c318f1515caf',
    '7a46b78b-0748-4253-8e7f-cd226c142180'
)
ORDER BY journal_date, journal_number;


WITH latest_history AS
(
    SELECT
        h.*,
        ROW_NUMBER() OVER (
            PARTITION BY h.fixed_asset_id
            ORDER BY h.effective_date DESC, h.recorded_at_utc DESC
        ) AS rn
    FROM fixed_asset_balance_history h
    WHERE h.tenant_id = (
        SELECT tenant_id
        FROM fixed_assets
        WHERE accounting_book_id = 'a58e9953-c92c-4678-bcfd-d427aac0f775'
        LIMIT 1
    )
      AND h.accounting_book_id =
          'a58e9953-c92c-4678-bcfd-d427aac0f775'
      AND h.effective_date <= DATE '2026-12-07'
)
SELECT
    a.id AS asset_id,
    a.asset_code,
    a.name,
    a.acquisition_date,
    a.capitalization_date,
    a.acquisition_cost AS current_acquisition_cost,
    a.accumulated_depreciation AS current_accumulated_depreciation,
    a.acquisition_journal_entry_id,
    h.effective_date AS history_date,
    h.movement_type,
    h.acquisition_cost AS history_cost,
    h.accumulated_depreciation AS history_depreciation,
    h.accumulated_impairment,
    h.revaluation_adjustment,
    h.net_book_value,
    h.asset_account_id,
    h.accumulated_depreciation_account_id,
    h.journal_entry_id AS history_journal_id
FROM fixed_assets a
LEFT JOIN latest_history h
    ON h.fixed_asset_id = a.id
   AND h.rn = 1
WHERE a.accounting_book_id =
    'a58e9953-c92c-4678-bcfd-d427aac0f775'
ORDER BY a.asset_code;


SELECT
    id,
    asset_code,
    acquisition_type,
    status,
    acquisition_date,
    capitalization_date,
    acquisition_cost,
    accumulated_depreciation,
    revaluation_adjustment,
    acquisition_journal_entry_id,
    category_id,
    created_at_utc,
    updated_at_utc
FROM fixed_assets
WHERE accounting_book_id =
    'a58e9953-c92c-4678-bcfd-d427aac0f775'
ORDER BY asset_code;

SELECT
    d.id,
    a.asset_code,
    d.period_start_date,
    d.period_end_date,
    d.depreciation_amount,
    d.accumulated_depreciation_before,
    d.accumulated_depreciation_after,
    d.status,
    d.journal_entry_id,
    d.created_at_utc,
    d.posted_at_utc,
    d.reversed_at_utc
FROM fixed_asset_depreciations d
INNER JOIN fixed_assets a
    ON a.id = d.fixed_asset_id
WHERE a.accounting_book_id =
    'a58e9953-c92c-4678-bcfd-d427aac0f775'
ORDER BY a.asset_code, d.period_end_date;


SELECT
    fixed_asset_id,
    effective_date,
    movement_type,
    acquisition_cost,
    accumulated_depreciation,
    accumulated_impairment,
    revaluation_adjustment,
    net_book_value,
    journal_entry_id,
    asset_account_id,
    accumulated_depreciation_account_id,
    recorded_at_utc
FROM fixed_asset_balance_history
WHERE fixed_asset_id IN (
    'd090b2b1-880d-489e-84b0-9867ba66134e',
    '01370d18-649a-4c2a-bc74-829091f9b040',
    'd6b0ba94-684e-4218-be05-0462df580600'
)
ORDER BY fixed_asset_id, effective_date, recorded_at_utc;



SELECT
    a.id,
    a.code,
    a.name,
    a.account_type,
    a.account_category
FROM accounts a
JOIN charts_of_accounts c
    ON c.id = a.chart_of_accounts_id
WHERE c.accounting_book_id =
    'a58e9953-c92c-4678-bcfd-d427aac0f775'
  AND a.is_active = TRUE
  AND a.is_posting_allowed = TRUE
ORDER BY a.code;

SELECT
    id,
    asset_code,
    name,
    acquisition_type,
    acquisition_date,
    acquisition_cost,
    acquisition_journal_entry_id,
    created_at_utc
FROM fixed_assets
WHERE id IN (
    'd090b2b1-880d-489e-84b0-9867ba66134e',
    '01370d18-649a-4c2a-bc74-829091f9b040',
    'd6b0ba94-684e-4218-be05-0462df580600'
)
ORDER BY asset_code;

SELECT
    id,
    bill_number,
    supplier_id
    invoice_date,
    --total_amount,
    status
    --journal_entry_id
FROM supplier_bills
WHERE invoice_date BETWEEN DATE '2026-12-01' AND DATE '2026-12-07'
ORDER BY invoice_date, bill_number;

SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
  AND table_type = 'BASE TABLE'
  AND table_name ILIKE '%cash%'
ORDER BY table_name;

SELECT column_name, data_type
FROM information_schema.columns
WHERE table_schema = 'public'
  AND table_name = 'cash_transactions'
ORDER BY ordinal_position;

SELECT
    id,
    transaction_number,
    reference,
    transaction_date,
    transaction_type,
    status,
    description,
    amount,
    currency_code,
    bank_account_id,
    counter_account_id,
    journal_entry_id,
    reversal_journal_entry_id
FROM cash_transactions
WHERE accounting_book_id =
    'a58e9953-c92c-4678-bcfd-d427aac0f775'
  AND transaction_date BETWEEN DATE '2026-12-01' AND DATE '2026-12-07'
ORDER BY transaction_date, transaction_number;


SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
  AND table_name ILIKE '%fixed_asset%'
  AND table_name ILIKE '%audit%'
ORDER BY table_name;

SELECT
    id,
    code,
    name,
    asset_account_id,
    accumulated_depreciation_account_id,
    depreciation_expense_account_id
FROM fixed_asset_categories
WHERE accounting_book_id =
    'a58e9953-c92c-4678-bcfd-d427aac0f775'
ORDER BY code;

SELECT column_name, data_type
FROM information_schema.columns
WHERE table_schema = 'public'
  AND table_name = 'fixed_asset_transfer_audit_logs'
ORDER BY ordinal_position;


SELECT
    t.id AS transfer_id,
    t.fixed_asset_id,
    t.transfer_date,
    t.status,
    t.from_company_id,
    t.to_company_id,
    t.from_accounting_book_id,
    t.to_accounting_book_id,
    a.action,
    a.performed_at_utc,
    a.previous_accounting_book_id,
    a.new_accounting_book_id,
    a.source_journal_entry_id,
    a.destination_journal_entry_id,
    a.source_reversal_journal_entry_id,
    a.destination_reversal_journal_entry_id,
    a.previous_acquisition_cost,
    a.previous_accumulated_depreciation,
    a.new_acquisition_cost,
    a.new_accumulated_depreciation
FROM fixed_asset_transfers t
JOIN fixed_asset_transfer_audit_logs a
    ON a.transfer_id = t.id
WHERE t.fixed_asset_id =
    '01370d18-649a-4c2a-bc74-829091f9b040'
ORDER BY a.performed_at_utc;

SELECT
    t.id AS transfer_id,
    fa.asset_code,
    t.transfer_date,
    t.status,
    t.from_accounting_book_id,
    t.to_accounting_book_id,
    t.source_journal_entry_id,
    t.destination_journal_entry_id,
    t.source_reversal_journal_entry_id,
    t.destination_reversal_journal_entry_id
FROM fixed_asset_transfers t
JOIN fixed_assets fa ON fa.id = t.fixed_asset_id
WHERE t.from_accounting_book_id =
        'a58e9953-c92c-4678-bcfd-d427aac0f775'
   OR t.to_accounting_book_id =
        'a58e9953-c92c-4678-bcfd-d427aac0f775'
ORDER BY t.transfer_date, fa.asset_code;

SELECT
    fa.asset_code,
    h.effective_date,
    h.movement_type,
    h.acquisition_cost,
    h.accumulated_depreciation,
    h.accumulated_impairment,
    h.revaluation_adjustment,
    h.net_book_value,
    h.journal_entry_id,
    h.accounting_book_id
FROM fixed_asset_balance_history h
JOIN fixed_assets fa ON fa.id = h.fixed_asset_id
WHERE fa.asset_code IN (
    'FA-TEST-001',
    'FA-DEP-POST-001'
)
ORDER BY fa.asset_code, h.effective_date, h.recorded_at_utc;

SELECT
    asset_code,
    company_id,
    accounting_book_id,
    category_id,
    acquisition_cost,
    accumulated_depreciation,
    accumulated_impairment,
    revaluation_adjustment,
    acquisition_cost
        - accumulated_depreciation
        - accumulated_impairment
        + revaluation_adjustment AS net_book_value,
    status
FROM fixed_assets
WHERE asset_code IN (
    'FA-TEST-001',
    'FA-DEP-POST-001'
)
ORDER BY asset_code;

SELECT
    t.id AS transfer_id,
    fa.asset_code,
    a.action,
    a.performed_at_utc,
    a.previous_acquisition_cost,
    a.previous_accumulated_depreciation,
    a.previous_net_book_value,
    a.new_acquisition_cost,
    a.new_accumulated_depreciation,
    a.new_net_book_value,
    a.source_journal_entry_id,
    a.destination_journal_entry_id
FROM fixed_asset_transfers t
JOIN fixed_assets fa ON fa.id = t.fixed_asset_id
JOIN fixed_asset_transfer_audit_logs a ON a.transfer_id = t.id
WHERE t.id IN (
    'f0f9ed30-2db4-45a5-b358-b2b42272bbe1',
    '17ce07ac-e78b-4140-bcb5-cd4a5d97b24b'
)
ORDER BY fa.asset_code, a.performed_at_utc;

SELECT
    je.id AS journal_entry_id,
    je.journal_number,
    je.journal_date,
    je.status,
    je.description,
    jl.account_id,
    a.code AS account_code,
    a.name AS account_name,
    jl.debit_amount,
    jl.credit_amount
FROM journal_entries je
JOIN journal_lines jl
    ON jl.journal_entry_id = je.id
JOIN accounts a
    ON a.id = jl.account_id
WHERE je.id IN (
    '758e4d3a-05bd-48b7-96d3-66f45209da69',
    '5b1c6b94-f72c-4d99-bd04-bc2f0cdd79d1',
    '0a077254-eb48-4c07-8687-ab6c8bb7d44c',
    'bec62681-4425-435a-9b70-9dd2b095d4a7'
)
ORDER BY je.journal_number, jl.account_id;

SELECT
    id,
    journal_number,
    journal_date,
    status,
    description
FROM journal_entries
WHERE accounting_book_id =
    'a58e9953-c92c-4678-bcfd-d427aac0f775'
  AND (
      description ILIKE '%FA-TEST-001%'
      OR description ILIKE '%FA-DEP-POST-001%'
      OR description ILIKE '%FA-DDB-TEST-001%'
      OR description ILIKE '%FA-UP-TEST-001%'
  )
ORDER BY journal_date, journal_number;

SELECT
    asset_code,
    acquisition_type,
    acquisition_date,
    capitalization_date,
    acquisition_cost,
    residual_value,
    currency_code,
    status,
    acquisition_journal_entry_id
FROM fixed_assets
WHERE asset_code IN (
    'FA-DDB-TEST-001',
    'FA-TRANSFER-TEST-002',
    'FA-UP-TEST-001'
)
ORDER BY asset_code;

SELECT
    asset_code,
    id,
    company_id,
    accounting_book_id,
    acquisition_cost,
    accumulated_depreciation,
    status
FROM fixed_assets
WHERE asset_code IN (
    'FA-DDB-TEST-001',
    'FA-TRANSFER-TEST-002',
    'FA-UP-TEST-001',
    'FA-TEST-001',
    'FA-DEP-POST-001'
)
ORDER BY asset_code;


-- Transfers
SELECT
    id,
    fixed_asset_id,
    transfer_date,
    status,
    source_journal_entry_id,
    destination_journal_entry_id,
    source_reversal_journal_entry_id,
    destination_reversal_journal_entry_id
FROM fixed_asset_transfers
WHERE fixed_asset_id IN (
    'd090b2b1-880d-489e-84b0-9867ba66134e',
    '612f9e98-a658-465f-8456-5f5804ca429b',
    '32079248-232d-4bb9-a17c-e06ae8512cc2',
    '01370d18-649a-4c2a-bc74-829091f9b040',
    'd6b0ba94-684e-4218-be05-0462df580600'
);

-- Depreciation entries
SELECT *
FROM fixed_asset_depreciations
WHERE fixed_asset_id IN (
    'd090b2b1-880d-489e-84b0-9867ba66134e',
    '612f9e98-a658-465f-8456-5f5804ca429b',
    '32079248-232d-4bb9-a17c-e06ae8512cc2',
    '01370d18-649a-4c2a-bc74-829091f9b040',
    'd6b0ba94-684e-4218-be05-0462df580600'
);

-- Revaluations
SELECT *
FROM fixed_asset_revaluations
WHERE fixed_asset_id IN (
    'd090b2b1-880d-489e-84b0-9867ba66134e',
    '612f9e98-a658-465f-8456-5f5804ca429b',
    '32079248-232d-4bb9-a17c-e06ae8512cc2',
    '01370d18-649a-4c2a-bc74-829091f9b040',
    'd6b0ba94-684e-4218-be05-0462df580600'
);

-- Disposals
SELECT *
FROM fixed_asset_disposals
WHERE fixed_asset_id IN (
    'd090b2b1-880d-489e-84b0-9867ba66134e',
    '612f9e98-a658-465f-8456-5f5804ca429b',
    '32079248-232d-4bb9-a17c-e06ae8512cc2',
    '01370d18-649a-4c2a-bc74-829091f9b040',
    'd6b0ba94-684e-4218-be05-0462df580600'
);

-- Balance history
SELECT *
FROM fixed_asset_balance_history
WHERE fixed_asset_id IN (
    'd090b2b1-880d-489e-84b0-9867ba66134e',
    '612f9e98-a658-465f-8456-5f5804ca429b',
    '32079248-232d-4bb9-a17c-e06ae8512cc2',
    '01370d18-649a-4c2a-bc74-829091f9b040',
    'd6b0ba94-684e-4218-be05-0462df580600'
);


WITH related_journals AS (
    SELECT source_journal_entry_id AS journal_id
    FROM fixed_asset_transfers
    WHERE fixed_asset_id IN (
        'd090b2b1-880d-489e-84b0-9867ba66134e',
        '612f9e98-a658-465f-8456-5f5804ca429b',
        '32079248-232d-4bb9-a17c-e06ae8512cc2',
        '01370d18-649a-4c2a-bc74-829091f9b040',
        'd6b0ba94-684e-4218-be05-0462df580600'
    )
    UNION
    SELECT destination_journal_entry_id
    FROM fixed_asset_transfers
    WHERE fixed_asset_id IN (
        'd090b2b1-880d-489e-84b0-9867ba66134e',
        '612f9e98-a658-465f-8456-5f5804ca429b',
        '32079248-232d-4bb9-a17c-e06ae8512cc2',
        '01370d18-649a-4c2a-bcfd-42869d8c9806',
        'd6b0ba94-684e-4218-be05-0462df580600'
    )
)
SELECT *
FROM related_journals
WHERE journal_id IS NOT NULL;
SELECT * from public.fixed_asset_physical_verifications;

SELECT * from public.fixed_asset_insurance_policies

SELECT * from public.fixed_asset_insurance_audit_logs

Select * from public.fixed_assets
Select * from public.fixed_asset_insurance_settings

SELECT *
FROM journal_number_sequences
WHERE tenant_id = '229051b8-dfbd-4286-8de0-7bb9849ffc73'
  AND accounting_book_id = 'a58e9953-c92c-4678-bcfd-d427aac0f775'
ORDER BY year DESC, month DESC;


SELECT
    journal_number,
    journal_date,
    status
FROM journal_entries
WHERE tenant_id = '229051b8-dfbd-4286-8de0-7bb9849ffc73'
  AND accounting_book_id = 'a58e9953-c92c-4678-bcfd-d427aac0f775'
  AND journal_number LIKE 'JV-2026-12-%'
ORDER BY journal_number DESC;

SELECT column_name, data_type
FROM information_schema.columns
WHERE table_name = 'journal_lines'
ORDER BY ordinal_position;

UPDATE journal_number_sequences
SET last_number = 12
WHERE tenant_id = '229051b8-dfbd-4286-8de0-7bb9849ffc73'
  AND accounting_book_id = 'a58e9953-c92c-4678-bcfd-d427aac0f775'
  AND year = 2026
  AND month = 12
  AND last_number < 12;


SELECT
    journal_number,
    journal_date,
    description,
    status
FROM journal_entries
WHERE tenant_id = '229051b8-dfbd-4286-8de0-7bb9849ffc73'
  AND accounting_book_id = 'a58e9953-c92c-4678-bcfd-d427aac0f775'
ORDER BY created_at_utc DESC
LIMIT 5;

SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
  AND table_name ILIKE '%journal%'
ORDER BY table_name;

SELECT
    je.journal_number,
    jl.account_id,
    a.code AS account_code,
    a.name AS account_name,
    jl.debit_amount,
    jl.credit_amount,
    jl.credit_currency_code
FROM journal_entries je
INNER JOIN journal_lines jl
    ON jl.journal_entry_id = je.id
INNER JOIN accounts a
    ON a.id = jl.account_id
WHERE je.tenant_id = '229051b8-dfbd-4286-8de0-7bb9849ffc73'
  AND je.id = (
      SELECT id
      FROM journal_entries
      WHERE journal_number = 'JV-2026-12-000013'
        AND tenant_id = '229051b8-dfbd-4286-8de0-7bb9849ffc73'
  )
ORDER BY jl.id;


SELECT
    claim_number,
    status,
    claimed_amount,
    approved_amount,
    approval_journal_entry_id
FROM fixed_asset_insurance_claims
WHERE id = '8593083c-0c13-4d79-8e30-edd4d09786bc';  


SELECT
    c.claim_number,
    c.settled_amount,
    c.status,
    c.settlement_journal_entry_id,
    j.journal_number,
    j.status AS journal_status
FROM fixed_asset_insurance_claims c
LEFT JOIN journal_entries j
    ON j.id = c.settlement_journal_entry_id
WHERE c.claim_number = 'CLM-2027-002';

SELECT
    p.id AS payment_id,
    p.amount,
    p.currency_code,
    p.journal_entry_id,
    j.journal_number,
    j.status AS journal_status
FROM fixed_asset_insurance_premium_payments p
LEFT JOIN journal_entries j
    ON j.id = p.journal_entry_id
WHERE p.id = '8fd0efe7-c80e-4ca2-a8e7-da3d95c4aeb7';



SELECT
    schemaname,
    tablename,
    rowsecurity
    -- forcerowsecurity
FROM pg_tables
WHERE schemaname = 'public'
  AND rowsecurity = TRUE
ORDER BY tablename;


SELECT
    u."Email",
    r."Name" AS "Role"
FROM "AspNetUsers" u
LEFT JOIN "AspNetUserRoles" ur ON ur."UserId" = u."Id"
LEFT JOIN "AspNetRoles" r ON r."Id" = ur."RoleId"
WHERE u."Email" IN (
    'admin@development.local',
    'reviewer@development.local'
);

select * from users;
select * from roles;
select * from user_roles;

SELECT
    u.email,
    r.name AS role
FROM users u
LEFT JOIN user_roles ur ON ur.user_id = u.id
LEFT JOIN roles r ON r.id = ur.role_id
WHERE u.email IN (
    'admin@development.local',
    'reviewer@development.local'
);

SELECT
    table_name,
    column_name,
    data_type,
    is_nullable
FROM information_schema.columns
WHERE table_schema = 'public'
  AND table_name IN ('users', 'roles', 'user_roles')
ORDER BY table_name, ordinal_position;


BEGIN;

-- Create the role if it does not already exist.
INSERT INTO roles (
    id,
    name,
    normalized_name,
    concurrency_stamp
)
SELECT
    gen_random_uuid(),
    'CompanyAdmin',
    'COMPANYADMIN',
    gen_random_uuid()::text
WHERE NOT EXISTS (
    SELECT 1
    FROM roles
    WHERE normalized_name = 'COMPANYADMIN'
);


-- Assign the role to the development admin.
INSERT INTO user_roles (user_id, role_id)
SELECT u.id, r.id
FROM users u
CROSS JOIN roles r
WHERE u.email = 'admin@development.local'
  AND r.normalized_name = 'COMPANYADMIN'
  AND NOT EXISTS (
      SELECT 1
      FROM user_roles ur
      WHERE ur.user_id = u.id
        AND ur.role_id = r.id
  );

COMMIT;

INSERT INTO roles (
    id,
    name,
    normalized_name,
    concurrency_stamp
)
SELECT
    gen_random_uuid(),
    'CompanyUser',
    'COMPANYUSER',
    gen_random_uuid()::text
WHERE NOT EXISTS (
    SELECT 1
    FROM roles
    WHERE normalized_name = 'COMPANYUSER'
);

-- Assign the role to the development admin.
INSERT INTO user_roles (user_id, role_id)
SELECT u.id, r.id
FROM users u
CROSS JOIN roles r
WHERE u.email = 'reviewer@development.local'
  AND r.normalized_name = 'COMPANYUSER'
  AND NOT EXISTS (
      SELECT 1
      FROM user_roles ur
      WHERE ur.user_id = u.id
        AND ur.role_id = r.id
  );


SELECT id, email
FROM users
WHERE email = 'admin@development.local';


SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
  AND table_name IN (
      'fixed_asset_insurance_notification_settings',
      'fixed_asset_insurance_notification_recipients'
  );


SELECT
    id,
    policy_number,
    policy_end_date,
    status
FROM fixed_asset_insurance_policies
WHERE accounting_book_id = 'a58e9953-c92c-4678-bcfd-d427aac0f775'
  AND status = 2;

SELECT
    id,
    recipient_user_id,
    type,
    channel,
    status,
    title,
    message,
    deduplication_key,
    created_at_utc
FROM notifications
WHERE recipient_user_id = '01a20c98-06a2-7525-951c-8e99938cf764'
ORDER BY created_at_utc DESC;

SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
  AND table_name IN (
      'notifications',
      'notification_preferences'
  );

SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
  AND table_name IN (
      'fixed_asset_maintenance_schedules',
      'fixed_asset_maintenance_work_orders'
  );


SELECT
    COUNT(*) AS total_records,
    COUNT(DISTINCT fixed_asset_id) AS assets_with_assumptions
FROM fixed_asset_depreciation_assumptions;

  
SELECT *
FROM fixed_asset_cip_period_close_audits
WHERE PeriodCloseId = '19f2b305-c0af-4e7f-9a9f-0c17a5d3e6d5';

Select * from fixed_asset_cip_projects