-- SKM / DKM programme list: adds the two programmes the modules used before programmes could be set up in the
-- SKM / DKM Programme tab, so the class, student and registration forms keep offering them.
-- Run AFTER the AddSKMDKMProgrammes migration (SKMDKM_Programmes.sql) has been applied.
--
-- Inserts at most 2 rows into SKMDKMProgrammes and changes no other table. The names are exactly the ones stored on
-- SKMStudents / SKMClasses and DKMStudents / DKMClasses (SKMConstants.Programme_SKM, DKMConstants.Programme_DKM), so
-- existing students and classes match their programme without any change to their rows.
-- Idempotent: a programme that already exists (by name) is skipped, so it is safe to re-run.
--
-- Run from the solution folder (not from CMSWeb_Server):
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -i "CMS_DataAccess\Migrations\Scripts\SKMDKM_SeedProgrammes.sql"

SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;

-- Preview: the programmes students and classes use today, and whether each is in the list yet.
SELECT used.Module, used.Programme, used.Students, used.Classes,
       CASE WHEN p.Id IS NULL THEN 'will be added' ELSE 'already in the list' END AS InList
FROM (
    SELECT 'SKM' AS Module, Programme, SUM(Students) AS Students, SUM(Classes) AS Classes
    FROM (SELECT Programme, COUNT(*) AS Students, 0 AS Classes FROM SKMStudents GROUP BY Programme
          UNION ALL SELECT Programme, 0, COUNT(*) FROM SKMClasses GROUP BY Programme) s
    GROUP BY Programme
    UNION ALL
    SELECT 'DKM', Programme, SUM(Students), SUM(Classes)
    FROM (SELECT Programme, COUNT(*) AS Students, 0 AS Classes FROM DKMStudents GROUP BY Programme
          UNION ALL SELECT Programme, 0, COUNT(*) FROM DKMClasses GROUP BY Programme) d
    GROUP BY Programme
) used
LEFT JOIN SKMDKMProgrammes p ON p.Name = used.Programme
ORDER BY used.Module, used.Programme;

DECLARE @now datetime2 = DATEADD(HOUR, 8, SYSUTCDATETIME());   -- Malaysia time, as the app stores it

INSERT INTO SKMDKMProgrammes (Module, Code, Name, Remark, StudyDuration, Description, IsActive, CreatedDate, CreatedByUserId)
SELECT v.Module, v.Code, v.Name, NULL, NULL, NULL, 1, @now, '00000000-0000-0000-0000-000000000000'
FROM (VALUES
        ('SKM', 'CIA', N'[SKM] CIA-Certificate in Industrial Automation'),
        ('DKM', 'CIA', N'[DKM] CIA-Diploma in Industrial Automation')
     ) AS v (Module, Code, Name)
WHERE NOT EXISTS (SELECT 1 FROM SKMDKMProgrammes p WHERE p.Name = v.Name);

PRINT CONCAT(@@ROWCOUNT, ' programme(s) added.');

SELECT Id, Module, Code, Name, IsActive FROM SKMDKMProgrammes ORDER BY Module, Name;
