# Manual implementation test results

These results summarize the local interactive console runs against a newly created `Week4Students` LocalDB database using synthetic records. The test data was deleted through the app at the end; the database and empty table remain. Raw console output was observed during validation but not saved as a separate transcript, so capture screenshots or a fresh transcript if required for submission.

| Test | Observed result |
|---|---|
| Add year 1 and apostrophe name | Added ID 1 with `O'Brien`, year 1. Listing preserved the apostrophe. |
| Add upper valid year | Added ID 2 with year 4. |
| List all | Both rows and their IDs, names, courses and years appeared. |
| Update one selected ID | Updated ID 1; the subsequent list showed the edited ID 1 and unchanged ID 2. |
| Delete selected ID | Confirmed deletion of ID 2; listing showed ID 1 still present. Deleted ID 1 afterward for cleanup; final list was empty. |
| Year validation | Inputs 0, 5 and `abc` were rejected; prompt repeated until valid year 1 was entered. |
| Blank-name validation | Blank name was rejected; a valid synthetic name was accepted on retry. |
| Course selection validation | Invalid choice 9 was rejected; a valid course selection was accepted on retry. |
| Connection failure handling | An intentionally invalid test connection string produced a friendly SQL error-number message; server and connection details were not displayed. |

Tests T06, T08, T14 and T15 in [TEST-PLAN.md](TEST-PLAN.md) remain pending and should be executed and documented before submission.
