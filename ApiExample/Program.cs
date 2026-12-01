// Leon's C# artifact for Roveel technical assessment. (Hi Roveel!)

using Dapper;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

// Set default connection string (Would be an environment variable or some other kind of secret to avoid leaks)
var connStr = "Server=localhost,1433;Database=master;User Id=sa;Password=DummyPassword5!;TrustServerCertificate=True";
var app = builder.Build();

// Example `curl` GET request:
// curl "http://localhost:5000/companies/1/invoices/monthly-totals?from=2026-01-01&to=2026-02-01"
// Grab company with ID of 1 and get total from Jan 01 2026 to Feb 01 2026

app.MapGet("/companies/{companyId:int}/invoices/monthly-totals",
    async (int companyId, DateOnly from, DateOnly to) => {
        // Ensure dates are valid
        if (from >= to)
            // Invalid dates, return error as JSON
            return Results.ValidationProblem(new Dictionary<string, string[]> {
                ["from"] = ["'from' must be before than 'to'"]
            });
        
        // Valid date, continue
        // TODO return error if company does not exist (Could be SQL side. Stored procedure?)

        // Create SQL query in-app
        const string SQL_QUERY = """
                           SELECT YEAR(issueDate) AS [Year], MONTH(issueDate) AS [Month], SUM(totalValue) AS Total
                           FROM dbo.Invoices WHERE companyId = @companyId
                                AND issueDate >= @from
                                AND issueDate <  @to
                           GROUP BY YEAR(issueDate), MONTH(issueDate)
                           ORDER BY [Year], [Month];
                           """;

        await using var conn = new SqlConnection(connStr);
        
        // Create and populates rows with matching entries
        var rows = await conn.QueryAsync<MonthlyTotal>(SQL_QUERY, new {
            companyId,
            from = from.ToDateTime(TimeOnly.MinValue),
            to   = to.ToDateTime(TimeOnly.MinValue)
        });

        // Return status code of 200 and rows as JSON output
        return Results.Ok(rows);
    });

app.Run();

// TODO, testing to ensure expected results matches actual

// Create record class with year, month and total
record MonthlyTotal(int Year, int Month, decimal Total);