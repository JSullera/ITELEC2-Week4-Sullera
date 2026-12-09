# Student CRUD test plan (draft)

Use synthetic student data only. Run against the isolated `Week4Students` database created with `Database/setup.sql`. For destructive tests, record the test ID and verify other rows remain unchanged. Enter actual results and evidence after executing each case; do not mark a case passed based only on expected behavior.

| ID | Test | Expected result | Actual result | Pass/fail | Evidence |
|---|---|---|---|---|---|
| T01 | Add a student with year level 1 | One row is added; ID is shown | Added with ID 1 | Pass | [Manual results](IMPLEMENTATION-TEST-RESULTS.md) |
| T02 | Add a student with year level 4 | One row is added | Added with ID 2 | Pass | [Manual results](IMPLEMENTATION-TEST-RESULTS.md) |
| T03 | Add `O'Brien` with otherwise valid data | Add succeeds; name is stored exactly | Added and listed exactly as `O'Brien` | Pass | [Manual results](IMPLEMENTATION-TEST-RESULTS.md) |
| T04 | List students | All rows appear with IDs and fields | Both synthetic rows listed with fields | Pass | [Manual results](IMPLEMENTATION-TEST-RESULTS.md) |
| T05 | Update one existing ID | Only the selected row changes | ID 1 updated; ID 2 remained unchanged in subsequent listing | Pass | [Manual results](IMPLEMENTATION-TEST-RESULTS.md) |
| T06 | Update an unknown positive ID | Not-found message; no row changes | Not run | Pending | |
| T07 | Delete one selected ID and confirm | Only that row is deleted | ID 2 deleted; ID 1 remained; test rows were then cleaned up | Pass | [Manual results](IMPLEMENTATION-TEST-RESULTS.md) |
| T08 | Delete an unknown positive ID | Not-found message; no row changes | Not run | Pending | |
| T09 | Enter year level 0 | Rejected; only 1 through 4 accepted | Rejected; input prompt repeated | Pass | [Manual results](IMPLEMENTATION-TEST-RESULTS.md) |
| T10 | Enter year level 5 | Rejected; only 1 through 4 accepted | Rejected; input prompt repeated | Pass | [Manual results](IMPLEMENTATION-TEST-RESULTS.md) |
| T11 | Enter `abc` for year level | Rejected without an unhandled conversion error | Rejected; input prompt repeated | Pass | [Manual results](IMPLEMENTATION-TEST-RESULTS.md) |
| T12 | Submit a blank full name | Rejected as required input | Blank rejected; valid name accepted on retry | Pass | [Manual results](IMPLEMENTATION-TEST-RESULTS.md) |
| T13 | Submit a blank course or invalid course choice | Rejected; valid course choice required | Invalid choice `9` rejected; valid choice accepted on retry | Pass | [Manual results](IMPLEMENTATION-TEST-RESULTS.md) |
| T14 | Enter a name longer than 100 characters | Rejected before database write | Not run | Pending | |
| T15 | Enter a nonnumeric or nonpositive ID for update/delete | Rejected; no database change | Not run | Pending | |
| T16 | Point to a nonexistent server/database using `STUDENTCRUD_CONNECTION_STRING` | Friendly database error; no connection details displayed | Friendly error shown (SQL error 87); connection details omitted | Pass | [Manual results](IMPLEMENTATION-TEST-RESULTS.md) |

## Setup and execution

1. In Visual Studio, build and run the `StudentCrud` project.
2. In a terminal at the repository root, initialize the sample database: `sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i Database\setup.sql`.
3. Execute the cases above through the Windows Forms interface. Set `STUDENTCRUD_CONNECTION_STRING` only when testing an approved alternate server; never commit credentials.
4. Capture screenshots of the interface and SQL verification as evidence. Record actual outcomes, including failures, and rerun cases after fixes.
