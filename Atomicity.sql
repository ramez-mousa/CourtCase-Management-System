/*
==============================================================================
  دليل الاستخدام (السكربت 1: معاملة كل شيء أو لا شيء)
==============================================================================
  1. لتجربة النجاح (COMMIT):
     - شغّل الكود كما هو مباشرة (Execute).
     - سيتم تحديث حالة القضية رقم 2، وإضافة جلسة جديدة، وإرسال إشعار معاً.

  2. لتجربة الفشل والتراجع الكامل (ROLLBACK):
     - في السطر رقم (2) الخاص بإضافة الجلسة، غيّر رقم الجلسة من 1 إلى 0
       (لأن 0 مرفوض حسب قيد CHECK >= 1).
     - أعد التشغيل: ستفشل الخطوة الثانية، وسيتم التراجع عن تحديث القضية
       الأول تلقائياً وكأنه لم يحدث!
==============================================================================
*/

USE [CourtCaseDB];
GO

BEGIN TRANSACTION;

BEGIN TRY
    -- 1. تحديث حالة القضية رقم 2 إلى "قيد النظر" (Status = 4)
    UPDATE dbo.Cases
    SET Status = 4, CurrentSessionCount = 1
    WHERE CaseId = 2;

    -- 2. إضافة الجلسة الأولى للقضية رقم 2
    -- (لتجربة الفشل: غيّر الرقم 1 بعد @CaseId إلى 0)
    INSERT INTO dbo.CaseSessions (CaseId, SessionNumber, ScheduledAt, Notes)
    VALUES (2, 1, DATEADD(DAY, 5, GETUTCDATE()), N'الجلسة الأولى للقضية');

    -- 3. إرسال إشعار للمحامي رقم 2
    INSERT INTO dbo.Notifications (RecipientUserId, CaseId, Title, Message, [Type])
    VALUES (2, 2, N'تحديد جلسة', N'تمت جدولة الجلسة الأولى للقضية.', 2);

    -- تثبيت جميع التعديلات لأن كل الخطوات نجحت
    COMMIT TRANSACTION;
    PRINT N'نجحت المعاملة وتم حفظ كل التعديلات (COMMIT).';
END TRY
BEGIN CATCH
    -- إلغاء كل التعديلات السابقة عند حدوث أي خطأ
    ROLLBACK TRANSACTION;
    PRINT N'فشلت المعاملة وتم التراجع عن كل شيء (ROLLBACK): ' + ERROR_MESSAGE();
END CATCH;
GO






/*
==============================================================================
  دليل الاستخدام (السكربت 2: نقطة الحفظ SAVE TRANSACTION)
==============================================================================
  1. شغّل الكود كما هو مباشرة (Execute).
  2. ما الذي سيحدث؟
     - الخطوة (1): يتم تسجيل طلب توكيل للمحامي رقم 4 على القضية رقم 3 بنجاح.
     - نضع نقطة حفظ اسمها: BeforeExtraStep.
     - الخطوة (2): نحاول إضافة جلسة برقم 0 (قيمة خاطئة متعمدة).
     - تفشل الخطوة (2)، فيتراجع SQL Server إلى نقطة الحفظ فقط، ثم يُكمل
       ويحفظ الخطوة (1) بنجاح!
  3. للتحقق بعد التشغيل:
     SELECT * FROM dbo.DefenseRequests WHERE CaseId = 3; -- ستجد الطلب محفوظاً
     SELECT * FROM dbo.CaseSessions WHERE CaseId = 3;    -- لن تجد الجلسة الخاطئة
==============================================================================
*/

USE [CourtCaseDB];
GO

BEGIN TRANSACTION;

-- 1. الخطوة الأساسية: تسجيل طلب دفاع للمحامي رقم 4 على القضية رقم 3
INSERT INTO dbo.DefenseRequests (CaseId, LawyerId, RequestType, Status, ClientNotes)
VALUES (3, 4, 1, 1, N'طلب توكيل دفاع عن المدعى عليه');

-- إنشاء نقطة حفظ بعد نجاح الخطوة الأساسية
SAVE TRANSACTION BeforeExtraStep;

-- 2. محاولة تنفيذ خطوة إضافية خاطئة
BEGIN TRY
    -- رقم الجلسة 0 مرفوض حسب القيد (SessionNumber >= 1)
    INSERT INTO dbo.CaseSessions (CaseId, SessionNumber, ScheduledAt, Notes)
    VALUES (3, 0, DATEADD(DAY, 7, GETUTCDATE()), N'جلسة تجريبية برقم خاطئ');
END TRY
BEGIN CATCH
    PRINT N'فشلت الخطوة الإضافية، سيتم التراجع إلى نقطة الحفظ فقط: ' + ERROR_MESSAGE();
    ROLLBACK TRANSACTION BeforeExtraStep;
END CATCH;

-- 3. تثبيت المعاملة (يُحفظ الطلب الأساسي وتُلغى الجلسة الخاطئة)
COMMIT TRANSACTION;
PRINT N'تم حفظ الخطوة الأساسية بنجاح بعد التراجع الجزئي (COMMIT).';
GO