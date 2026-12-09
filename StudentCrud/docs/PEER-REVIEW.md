# Peer code review report (draft)

This is a review worksheet, not evidence that a peer review has already occurred. Complete it with the assigned peer and record only observations made during the review.

- Reviewer: ____________________
- Author/team: ____________________
- Date: ____________________
- Commit/revision reviewed: ____________________

| Review item | Finding (file/line and explanation) | Action taken / follow-up |
|---|---|---|
| User values use explicitly typed SQL parameters | Pending peer review | |
| Required fields, lengths, course choices, IDs and year range are validated | Pending peer review | |
| SQL connections, commands and readers are disposed | Pending peer review | |
| Update/delete target one primary key and check affected rows | Pending peer review | |
| Database errors are presented without connection secrets | Pending peer review | |

## Summary and fixes

Pending peer review. Add the peer's actual findings, fixes, and any unresolved issues here.

## Validation choice to explain

Explain why `int.TryParse` and the inclusive 1-4 range check reject invalid year input before it reaches SQL Server:

______________________________________________________________________________
