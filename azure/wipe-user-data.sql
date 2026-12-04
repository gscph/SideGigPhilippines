/* =====================================================================================
   SideGigPh: WIPE ALL USER DATA (a clean start before launch).

   Empties every table except the ones the app and the website need to work:
     - Categories, Services   the trades and jobs (with their price guides and the
                              operator's own changes from the Trades and jobs page)
     - ConfigOptions          towns, default town, experience, urgency, income goals…
     - Barangays              the barangays of each town
     - SchemaChanges          which schema scripts this database has had
     - EarlyAccessSignups     the landing page's sign-ups (the launch invite list): kept
                              unless @KeepEarlyAccess = 0
   Everything else goes: users, listings, photos' rows, chats, reviews, job posts, offers,
   badges and their audit, reports, blocks, feedback, error reports, usage events, the
   "Others" notes, sample workers (002 / 006 seeds) and push devices. Any table added later
   is emptied too unless it is added to @Keep below.

   HOW TO RUN (Azure portal → the SQL database → Query editor):
     1. Run it as it is: a DRY RUN. It lists every table, its rows, and what it would do.
     2. Set @Confirm to N'DELETE ALL USER DATA' and run it again: it deletes, in one
        transaction (all or nothing), and lists the tables again.
   Safe to run more than once. It never changes the schema. NEVER put this file in
   SideGigPh.AzureSQL/Sql/ (the deploy's folder). A test runs it (WipeUserDataTests).

   NOT IN THE DATABASE (do these by hand, azure/README.md → "Clean start before launch"):
     - photos and proof files in Blob Storage: azure/cloudshell-wipe-photos.sh
     - sign-in accounts in Firebase Authentication (Firebase console → Authentication →
       Users); keep the QA test number
     - testers' phones keep their own answers: ask them to reinstall the app
   ===================================================================================== */

SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Confirm nvarchar(40) = N'';         -- type N'DELETE ALL USER DATA' to really delete
DECLARE @KeepEarlyAccess bit = 1;            -- 0 also empties the landing page's sign-ups

DECLARE @Keep TABLE (Name sysname NOT NULL PRIMARY KEY);
INSERT @Keep (Name) VALUES (N'Categories'), (N'Services'), (N'ConfigOptions'), (N'Barangays'), (N'SchemaChanges');
IF @KeepEarlyAccess = 1
    INSERT @Keep (Name) VALUES (N'EarlyAccessSignups');

DECLARE @Tables TABLE (Name sysname NOT NULL PRIMARY KEY, RowsBefore bigint NOT NULL, Wipe bit NOT NULL);
INSERT @Tables (Name, RowsBefore, Wipe)
SELECT t.name,
       ISNULL((SELECT SUM(p.rows) FROM sys.partitions p WHERE p.object_id = t.object_id AND p.index_id IN (0, 1)), 0),
       CASE WHEN t.name IN (SELECT Name FROM @Keep) THEN 0 ELSE 1 END
FROM sys.tables t
WHERE t.schema_id = SCHEMA_ID(N'dbo') AND t.is_ms_shipped = 0 AND t.name <> N'sysdiagrams';

IF @Confirm <> N'DELETE ALL USER DATA'
BEGIN
    SELECT Name AS [Table], RowsBefore AS [Rows],
           CASE Wipe WHEN 1 THEN 'would be emptied' ELSE 'kept' END AS [Dry run: nothing deleted]
    FROM @Tables
    ORDER BY Wipe DESC, Name;
    PRINT 'Dry run: nothing was deleted. Set @Confirm = N''DELETE ALL USER DATA'' to delete.';
    RETURN;
END;

DECLARE @sql nvarchar(max);

BEGIN TRANSACTION;

-- Foreign keys between the emptied tables are paused, so the order doesn't matter, then checked again
-- (WITH CHECK keeps them trusted). A kept table pointing at an emptied one would stop the delete: nothing is lost.
SET @sql = N'';
SELECT @sql += N'ALTER TABLE dbo.' + QUOTENAME(Name) + N' NOCHECK CONSTRAINT ALL;' FROM @Tables WHERE Wipe = 1;
EXEC sys.sp_executesql @sql;

SET @sql = N'';
SELECT @sql += N'DELETE FROM dbo.' + QUOTENAME(Name) + N';' FROM @Tables WHERE Wipe = 1;
EXEC sys.sp_executesql @sql;

SET @sql = N'';
SELECT @sql += N'ALTER TABLE dbo.' + QUOTENAME(Name) + N' WITH CHECK CHECK CONSTRAINT ALL;' FROM @Tables WHERE Wipe = 1;
EXEC sys.sp_executesql @sql;

-- Numbered rows (error reports, posts, offers, feedback…) start again at 1. Only tables that had rows: on a table
-- that never had one, RESEED 0 would make the next id 0.
SET @sql = N'';
SELECT @sql += N'DBCC CHECKIDENT (''dbo.' + Name + N''', RESEED, 0) WITH NO_INFOMSGS;'
FROM @Tables
WHERE Wipe = 1 AND RowsBefore > 0 AND OBJECTPROPERTY(OBJECT_ID(N'dbo.' + QUOTENAME(Name)), 'TableHasIdentity') = 1;
EXEC sys.sp_executesql @sql;

COMMIT TRANSACTION;

SELECT t.Name AS [Table], t.RowsBefore AS [Rows before],
       ISNULL((SELECT SUM(p.rows) FROM sys.partitions p
               WHERE p.object_id = OBJECT_ID(N'dbo.' + QUOTENAME(t.Name)) AND p.index_id IN (0, 1)), 0) AS [Rows now],
       CASE t.Wipe WHEN 1 THEN 'emptied' ELSE 'kept' END AS [Done]
FROM @Tables t
ORDER BY t.Wipe DESC, t.Name;
PRINT 'Done: user data deleted.';
