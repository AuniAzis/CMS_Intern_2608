-- Phase 1 backfill: link existing FinDocsList rows to their matching StudentSemesterFee.
-- Idempotent - only touches rows where StudentSemesterFeeId IS NULL, safe to re-run.
-- Run AFTER the AddFinanceUnificationFields migration has been applied.
-- Rows with no StudentId/SemesterId, no match, or an ambiguous (multiple) match are left NULL
-- on purpose - do not guess. Investigate those via the /finance/reconciliation report instead.

UPDATE fd
SET fd.StudentSemesterFeeId = ssf.Id
FROM FinDocsLists fd
INNER JOIN StudentSemesterFees ssf
    ON fd.StudentId = ssf.StudentId AND fd.SemesterId = ssf.SemesterId
WHERE fd.StudentSemesterFeeId IS NULL
  AND fd.StudentId IS NOT NULL
  AND fd.SemesterId IS NOT NULL
  AND (
        SELECT COUNT(*) FROM StudentSemesterFees s2
        WHERE s2.StudentId = fd.StudentId AND s2.SemesterId = fd.SemesterId
      ) = 1; -- skip ambiguous (Student,Semester) pairs with more than one StudentSemesterFee row
