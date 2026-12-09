# Student CRUD Windows Forms app

A C#/.NET 10 Windows Forms application demonstrating SQL Server CRUD with `Microsoft.Data.SqlClient` and LocalDB. The interface includes a student entry panel, course and year dropdowns, a student table, status feedback, and a delete confirmation. The existing Visual Basic project is left unchanged.

## Setup

1. Ensure SQL Server LocalDB is installed and the `MSSQLLocalDB` instance is available.
2. From the repository root, run `sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i Database\setup.sql` to create the database and table. The script does not delete existing data.
3. Open `Week4_ITElec2.slnx` in Visual Studio 2026 and run the `StudentCrud` project, or run `dotnet run --project StudentCrud\StudentCrud.csproj` from the repository root on Windows.

The default connection uses Windows integrated authentication for `(localdb)\MSSQLLocalDB` and database `Week4Students`. To use another approved server, set `STUDENTCRUD_CONNECTION_STRING` in the process environment; keep credentials out of source control and evidence.

Use **Clear / New** to start a new record, select a table row to edit it, and use **Save student** to add or update. **Delete selected** requires confirmation. See [docs/TEST-PLAN.md](docs/TEST-PLAN.md) and [docs/PEER-REVIEW.md](docs/PEER-REVIEW.md) for submission drafts. Fill in actual test results and peer findings yourself after the required work; they are intentionally not fabricated.
