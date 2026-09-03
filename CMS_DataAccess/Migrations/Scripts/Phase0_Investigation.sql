-- Phase 0: read-only investigation, no writes.
SET NOCOUNT ON;

PRINT 'Payments row count (should be 0 if truly dead code):';
SELECT COUNT(*) AS PaymentsCount FROM Payments;

PRINT 'PaymentDetails row count (should be 0 if truly dead code):';
SELECT COUNT(*) AS PaymentDetailsCount FROM PaymentDetails;

PRINT 'FinDocsList <-> StudentSemesterFee match sizing:';
SELECT
    COUNT(*) AS TotalFinDocsRows,
    SUM(CASE WHEN fd.StudentId IS NULL OR fd.SemesterId IS NULL THEN 1 ELSE 0 END) AS MissingStudentOrSemester,
    SUM(CASE WHEN match_count.cnt = 1 THEN 1 ELSE 0 END) AS CleanMatch,
    SUM(CASE WHEN match_count.cnt > 1 THEN 1 ELSE 0 END) AS AmbiguousMatch,
    SUM(CASE WHEN fd.StudentId IS NOT NULL AND fd.SemesterId IS NOT NULL AND (match_count.cnt IS NULL OR match_count.cnt = 0) THEN 1 ELSE 0 END) AS OrphanedNoMatch
FROM FinDocsLists fd
OUTER APPLY (
    SELECT COUNT(*) AS cnt
    FROM StudentSemesterFees ssf
    WHERE ssf.StudentId = fd.StudentId AND ssf.SemesterId = fd.SemesterId
) match_count;

PRINT 'Status mismatches among cleanly-matched (Student,Semester) pairs:';
SELECT COUNT(*) AS MismatchedStatusPairs
FROM FinDocsLists fd
INNER JOIN StudentSemesterFees ssf
    ON fd.StudentId = ssf.StudentId AND fd.SemesterId = ssf.SemesterId
WHERE fd.PaymentStatus <> ssf.PaymentStatus
  AND (
        SELECT COUNT(*) FROM StudentSemesterFees s2
        WHERE s2.StudentId = fd.StudentId AND s2.SemesterId = fd.SemesterId
      ) = 1;
