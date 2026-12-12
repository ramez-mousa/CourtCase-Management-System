USE [master];
GO

-- 1. نسخة احتياطية كاملة (Full Backup)
BACKUP DATABASE [CourtCaseDB]
TO DISK = N'C:\Users\My Computer\Desktop\CourtCase-Management-System_Database_Files\CourtCase-Management-System\database\backups\CourtCaseDB_FULL.bak'
WITH INIT, STATS = 10;
GO

-- 2. نسخة احتياطية تفاضلية (Differential Backup) - التغييرات بعد النسخة الكاملة
BACKUP DATABASE [CourtCaseDB]
TO DISK = N'C:\Users\My Computer\Desktop\CourtCase-Management-System_Database_Files\CourtCase-Management-System\database\backups\CourtCaseDB_DIFF.bak'
WITH DIFFERENTIAL, INIT, STATS = 10;
GO

-- 3. نسخة سجل العمليات (Log Backup) - سجل المعاملات
BACKUP LOG [CourtCaseDB]
TO DISK = N'C:\Users\My Computer\Desktop\CourtCase-Management-System_Database_Files\CourtCase-Management-System\database\backups\CourtCaseDB_LOG.trn'
WITH INIT, STATS = 10;
GO