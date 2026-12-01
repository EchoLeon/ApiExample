# Companies
## Create table

```sql
CREATE TABLE dbo.companies
(
    companyId   INT IDENTITY
        CONSTRAINT companies_pk
            PRIMARY KEY,
    companyName NVARCHAR(max)
)

GO
```

## Populate with data

```sql
INSERT INTO dbo.companies(companyName) VALUES
    ('Company 1'),
    ('Company 2'),
    ('Company 3')

GO
```

---

# Invoices - Draft
## Create table

```sql
CREATE TABLE invoices
(
    id INT IDENTITY
        CONSTRAINT invoices_pk
            PRIMARY KEY,
    companyId     INT NOT NULL
        CONSTRAINT invoices_companies_companyId_fk
            REFERENCES companies,
    invoiceId     INT NOT NULL,
    issueDate     DATETIME,
    invoiceStatus NVARCHAR(100),
    totalValue    MONEY
)

GO
```

## Populate with data

```sql
INSERT INTO invoices (companyId, invoiceId, issueDate, invoiceStatus, totalValue) VALUES
    -- Company 1
    (1, 1, '2026-01-01', 'paid', 1250.50),
    (1, 2, '2026-02-01', 'paid', 2500.00),
    (1, 3, '2026-03-01', 'sent', 1750.50),
    -- Company 2
    (2, 1, '2025-12-01', 'paid', 8800.00),
    (2, 2, '2026-02-01', 'sent', 1200.00),
    (2, 3, '2026-03-01', 'paid', 4300.00),
    -- Company 3
    (3, 1, '2025-12-01', 'paid', 700.00),
    (3, 2, '2026-02-01', 'sent', 900.00),
    (3, 3, '2026-03-01', 'sent', 900.00);

GO
```

---

# Invoices - Assessment
## Create table

```sql
CREATE TABLE dbo.Invoices
(
    InvoiceId   BIGINT NOT NULL
        CONSTRAINT Invoices_pk
            PRIMARY KEY,
    CompanyId   INT    NOT NULL,
    InvoiceDate DATE,
    Status      VARCHAR(20),
    NetAmount   DECIMAL(18, 2)
)
GO

```

## Query Monthly Totals

```sql
SELECT DATEFROMPARTS(YEAR(InvoiceDate), MONTH(InvoiceDate), 1) AS MonthStart,
       SUM(NetAmount) AS TotalNetAmount
        FROM dbo.Invoices
        WHERE CompanyId = @CompanyId
            AND Status = 'Posted'
            AND InvoiceDate >= @FromDate
            AND InvoiceDate < @ToDate
        GROUP BY DATEFROMPARTS(YEAR(InvoiceDate), MONTH(InvoiceDate), 1)
        ORDER BY MonthStart;
```