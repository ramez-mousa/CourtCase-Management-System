# مخطط قاعدة البيانات CourtCaseDB (`v2.0`)

**المشروع:** نظام إدارة القضايا والمحاكم (`CourtCase-Management-System`)  
**محرك قاعدة البيانات:** Microsoft SQL Server (`CourtCaseDB`)  
**الإصدار:** `v2.0`  
**المسؤول عن قاعدة البيانات:** محمد ورد (`Muhammad Ward`)  

---

## 1. نظرة عامة

تُخزِّن قاعدة البيانات `CourtCaseDB` جميع البيانات الخاصة بإدارة القضايا والمحاكم. يوسّع الإصدار `v2.0` البنية السابقة (`v1.0`) ليدعم الميزات التالية:
* تصنيف المحامين إلى محامي محكمة (`CourtLawyer`) ومحامٍ حر (`PrivateLawyer`) مع تحديد حالة التفرغ (`IsAvailable`).
* ربط القضاة بتخصصاتهم (`SpecialtyCategoryId`) وفق التصنيفات الأربعة المعتمدة، مع التمييز بين القاضي العام وقضاة اللجان.
* تتبُّع تمثيل الدفاع عن المدعى عليه (`DefendantLawyerId` و`RepresentationSource`) وتوسيع حالات القضية إلى 5 مراحل (`1..5`).
* إضافة جداول مستقلة لإدارة طلبات التوكيل والانتداب (`DefenseRequests`)، وجلسات المحاكمة والنطق بالحكم (`CaseSessions`)، وإشعارات النظام (`Notifications`).

---

## 2. ملخص الجداول (8 جداول)

| # | اسم الجدول | الوظيفة الأساسية | أبرز الأعمدة الجديدة أو المحدّثة في `v2.0` |
|---|---|---|---|
| 1 | `dbo.CrimeCategories` | تصنيفات القضايا وتخصصات القضاة الثابتة | `CategoryId` (`1..4`), `CategoryName` |
| 2 | `dbo.Lawyers` | حسابات المحامين ونوعهم وحالة تفرغهم | `LawyerType` (`1, 2`), `IsAvailable` (`BIT`) |
| 3 | `dbo.Judges` | حسابات القضاة العامين وقضاة اللجان وتخصصاتهم | `SpecialtyCategoryId` (`INT NULL` FK) |
| 4 | `dbo.Cases` | ملفات القضايا، سير الحالة، محامي الدفاع، عداد الجلسات، والحكم النهائي | `Status` (`1..5`), `DefendantLawyerId`, `RepresentationSource`, `CurrentSessionCount` |
| 5 | `dbo.CaseCommittee` | ربط القضاة بلجان النظر في القضايا (علاقة متعدد لمتعدد) | مفتاح أساسي مركب `(CaseId, JudgeId)`, `AssignedAt`, `Notes` |
| 6 | `dbo.DefenseRequests` | طلبات التوكيل من الأهل أو الانتداب من القاضي | `Id`, `CaseId`, `LawyerId`, `RequestType`, `Status`, `ClientNotes`, `ResponseNote`, `RespondedAt` |
| 7 | `dbo.CaseSessions` | الجلسات المرقّمة وجلسات النطق بالحكم لكل قضية | `Id`, `CaseId`, `SessionNumber`, `ScheduledAt`, `Notes`, `IsVerdictSession`, `IsCompleted` |
| 8 | `dbo.Notifications` | الإشعارات المرسلة للمستخدمين في النظام | `Id`, `RecipientUserId`, `CaseId`, `Title`, `Message`, `[Type]`, `IsRead`, `CreatedAt` |

---

## 3. تفاصيل الجداول والأعمدة والقيود

### 3.1 جدول `dbo.CrimeCategories` (تصنيفات القضايا)
يضم التصنيفات الأربعة الثابتة لتصنيف القضايا وتحديد تخصصات قضاة اللجان.

| اسم العمود | نوع البيانات | القيم الفارغة | القيود والقيم الافتراضية | الوصف |
|---|---|---|---|---|
| `CategoryId` | `INT` | `NOT NULL` | `PRIMARY KEY` | رقم التصنيف (`1..4`) |
| `CategoryName` | `NVARCHAR(100)` | `NOT NULL` | `UNIQUE` | اسم التصنيف (`Felonies`, `Misdemeanors`, `CivilCommercial`, `Administrative`) |

---

### 3.2 جدول `dbo.Lawyers` (المحامون)
يحتوي على بيانات حسابات المحامين ورموزهم النقابية ونوع ممارستهم وحالة تفرغهم.

| اسم العمود | نوع البيانات | القيم الفارغة | القيود والقيم الافتراضية | الوصف |
|---|---|---|---|---|
| `LawyerId` | `INT` | `NOT NULL` | `IDENTITY(1,1)`, `PRIMARY KEY` | المعرّف الداخلي التلقائي للمحامي |
| `LawyerCode` | `NVARCHAR(50)` | `NOT NULL` | `UNIQUE` | الرمز التعريفي للمحامي (مثل `101-SY-LW` إلى `130-SY-LW`) |
| `FullName` | `NVARCHAR(150)` | `NOT NULL` | — | الاسم الكامل للمحامي |
| `CountryCode` | `NVARCHAR(10)` | `NOT NULL` | — | رمز الدولة (مثل `SY`) |
| `PasswordHash` | `NVARCHAR(256)` | `NOT NULL` | — | تجزئة كلمة المرور بصيغة `SHA-256` (حروف صغيرة) |
| `LawyerType` | `INT` | `NOT NULL` | `DEFAULT (1)`, `CHECK (LawyerType IN (1, 2))` | `1` = محامي محكمة (`CourtLawyer`)، `2` = محامي حر (`PrivateLawyer`) |
| `IsAvailable` | `BIT` | `NOT NULL` | `DEFAULT (1)` | `1` = متاح للتوكيل أو الانتداب، `0` = غير متاح حالياً |

---

### 3.3 جدول `dbo.Judges` (القضاة)
يضم بيانات القضاة العامين وقضاة اللجان مع تحديد التخصص لكل قاضي لجنة.

| اسم العمود | نوع البيانات | القيم الفارغة | القيود والقيم الافتراضية | الوصف |
|---|---|---|---|---|
| `JudgeId` | `INT` | `NOT NULL` | `IDENTITY(1,1)`, `PRIMARY KEY` | المعرّف الداخلي التلقائي للقاضي |
| `JudgeCode` | `NVARCHAR(50)` | `NOT NULL` | `UNIQUE` | الرمز التعريفي للقاضي (مثل `JDG-01` إلى `JDG-14`) |
| `FullName` | `NVARCHAR(150)` | `NOT NULL` | — | الاسم الكامل للقاضي |
| `IsGeneralJudge` | `BIT` | `NOT NULL` | — | `1` = قاضٍ عام، `0` = قاضي لجنة |
| `PasswordHash` | `NVARCHAR(256)` | `NOT NULL` | — | تجزئة كلمة المرور بصيغة `SHA-256` |
| `SpecialtyCategoryId` | `INT` | `NULL` | `FK -> dbo.CrimeCategories(CategoryId)` | تخصص القاضي (`1..4`) لقضاة اللجان (يكون `NULL` للقاضي العام) |

---

### 3.4 جدول `dbo.Cases` (ملفات القضايا)
الجدول المركزي لحفظ بيانات القضايا، حالتها، محامي الدفاع، عدد الجلسات، والحكم النهائي.

| اسم العمود | نوع البيانات | القيم الفارغة | القيود والقيم الافتراضية | الوصف |
|---|---|---|---|---|
| `CaseId` | `INT` | `NOT NULL` | `IDENTITY(1,1)`, `PRIMARY KEY` | المعرّف الداخلي التلقائي للقضية |
| `CaseNumber` | `NVARCHAR(50)` | `NOT NULL` | `UNIQUE` | الرقم المرجعي للقضية (مثل `CASE-2026-0001`) |
| `LawyerId` | `INT` | `NOT NULL` | `FK -> dbo.Lawyers(LawyerId)` | المحامي المدعي / مقدم الدعوى |
| `CategoryId` | `INT` | `NOT NULL` | `FK -> dbo.CrimeCategories(CategoryId)` | تصنيف القضية (`1..4`) |
| `Title` | `NVARCHAR(200)` | `NOT NULL` | — | عنوان القضية |
| `Description` | `NVARCHAR(MAX)` | `NULL` | — | تفاصيل ووصف القضية |
| `Status` | `INT` | `NOT NULL` | `CHECK (Status IN (1, 2, 3, 4, 5))` | حالة القضية (`1..5` — موضحة في القسم 4) |
| `CreatedAt` | `DATETIME2` | `NOT NULL` | `DEFAULT (GETUTCDATE())` | تاريخ إنشاء القضية (UTC) |
| `ApprovedAt` | `DATETIME2` | `NULL` | — | تاريخ اعتماد القضية من القاضي العام (UTC) |
| `ClosedAt` | `DATETIME2` | `NULL` | — | تاريخ إغلاق القضية وصدور الحكم النهائي (UTC) |
| `FinalDecision` | `NVARCHAR(MAX)` | `NULL` | — | نص القرار والحكم النهائي عند الإغلاق |
| `ExportedFilePath` | `NVARCHAR(500)` | `NULL` | — | مسار ملف التصدير الخاص بالقضية إن وُجد |
| `DefendantLawyerId` | `INT` | `NULL` | `FK -> dbo.Lawyers(LawyerId)` | محامي الدفاع الموكّل أو المنتدب عن المدعى عليه |
| `RepresentationSource` | `INT` | `NULL` | `CHECK (RepresentationSource IS NULL OR RepresentationSource IN (1, 2))` | `1` = توكيل من أهل المدعى عليه، `2` = انتداب من القاضي |
| `CurrentSessionCount` | `INT` | `NOT NULL` | `DEFAULT (0)` | عدد الجلسات المسجلة للقضية |

---

### 3.5 جدول `dbo.CaseCommittee` (لجان القضايا)
يربط قضاة اللجان بالقضايا مع منع تكرار القاضي نفسه في اللجنة الواحدة.

| اسم العمود | نوع البيانات | القيم الفارغة | القيود والقيم الافتراضية | الوصف |
|---|---|---|---|---|
| `CaseId` | `INT` | `NOT NULL` | `PK (CaseId, JudgeId)`, `FK -> dbo.Cases(CaseId)` | رقم القضية |
| `JudgeId` | `INT` | `NOT NULL` | `PK (CaseId, JudgeId)`, `FK -> dbo.Judges(JudgeId)` | رقم قاضي اللجنة |
| `AssignedAt` | `DATETIME2` | `NOT NULL` | `DEFAULT (GETUTCDATE())` | تاريخ تعيين القاضي في اللجنة (UTC) |
| `Notes` | `NVARCHAR(MAX)` | `NULL` | — | ملاحظات القاضي حول سير القضية والمداولة |

---

### 3.6 جدول `dbo.DefenseRequests` (طلبات التوكيل والانتداب)
يدير طلبات تمثيل المدعى عليه سواء عبر توكيل من الأهل أو انتداب من القاضي.

| اسم العمود | نوع البيانات | القيم الفارغة | القيود والقيم الافتراضية | الوصف |
|---|---|---|---|---|
| `Id` | `INT` | `NOT NULL` | `IDENTITY(1,1)`, `PRIMARY KEY` | معرّف الطلب |
| `CaseId` | `INT` | `NOT NULL` | `FK -> dbo.Cases(CaseId)` | رقم القضية المرتبطة |
| `LawyerId` | `INT` | `NOT NULL` | `FK -> dbo.Lawyers(LawyerId)` | رقم المحامي المطلوب أو المنتدب |
| `RequestType` | `INT` | `NOT NULL` | `CHECK (RequestType IN (1, 2))` | `1` = طلب توكيل من الأهل، `2` = طلب انتداب من القاضي |
| `Status` | `INT` | `NOT NULL` | `DEFAULT (1)`, `CHECK (Status IN (1, 2, 3))` | `1` = قيد الانتظار، `2` = مقبول، `3` = مرفوض |
| `ClientNotes` | `NVARCHAR(MAX)` | `NULL` | — | ملاحظات مقدم الطلب |
| `ResponseNote` | `NVARCHAR(MAX)` | `NULL` | — | ملاحظة الرد (قبول أو اعتذار) |
| `CreatedAt` | `DATETIME2` | `NOT NULL` | `DEFAULT (GETUTCDATE())` | تاريخ إنشاء الطلب (UTC) |
| `RespondedAt` | `DATETIME2` | `NULL` | — | تاريخ الرد على الطلب (UTC) |

---

### 3.7 جدول `dbo.CaseSessions` (جلسات القضية)
يسجل الجلسات المتسلسلة لكل قضية ويحدد الجلسة المخصصة للنطق بالحكم.

| اسم العمود | نوع البيانات | القيم الفارغة | القيود والقيم الافتراضية | الوصف |
|---|---|---|---|---|
| `Id` | `INT` | `NOT NULL` | `IDENTITY(1,1)`, `PRIMARY KEY` | معرّف الجلسة |
| `CaseId` | `INT` | `NOT NULL` | `FK -> dbo.Cases(CaseId)` | رقم القضية |
| `SessionNumber` | `INT` | `NOT NULL` | `CHECK (SessionNumber >= 1)`, `UNIQUE (CaseId, SessionNumber)` | رقم الجلسة التسلسلي داخل القضية |
| `ScheduledAt` | `DATETIME2` | `NOT NULL` | — | موعد انعقاد الجلسة (UTC) |
| `Notes` | `NVARCHAR(MAX)` | `NULL` | — | محضر أو ملاحظات الجلسة |
| `IsVerdictSession` | `BIT` | `NOT NULL` | `DEFAULT (0)` | `1` = جلسة نطق بالحكم، `0` = جلسة مرافعة عادية |
| `IsCompleted` | `BIT` | `NOT NULL` | `DEFAULT (0)` | `1` = جلسة منتهية، `0` = جلسة مجدولة قادمة |

---

### 3.8 جدول `dbo.Notifications` (الإشعارات)
يخزن إشعارات النظام الموجهة للمحامين والقضاة.

| اسم العمود | نوع البيانات | القيم الفارغة | القيود والقيم الافتراضية | الوصف |
|---|---|---|---|---|
| `Id` | `INT` | `NOT NULL` | `IDENTITY(1,1)`, `PRIMARY KEY` | معرّف الإشعار |
| `RecipientUserId` | `INT` | `NOT NULL` | — | معرّف المستخدم المستلم للإشعار |
| `CaseId` | `INT` | `NULL` | `FK -> dbo.Cases(CaseId)` | رقم القضية المرتبطة (اختياري) |
| `Title` | `NVARCHAR(200)` | `NOT NULL` | — | عنوان الإشعار |
| `Message` | `NVARCHAR(MAX)` | `NOT NULL` | — | نص الإشعار |
| `[Type]` | `INT` | `NOT NULL` | — | رمز نوع الإشعار |
| `IsRead` | `BIT` | `NOT NULL` | `DEFAULT (0)` | `1` = مقروء، `0` = غير مقروء |
| `CreatedAt` | `DATETIME2` | `NOT NULL` | `DEFAULT (GETUTCDATE())` | تاريخ إرسال الإشعار (UTC) |

---

## 4. الرموز والحالات المعتمدة (`v2.0`)

### حالات القضية `Cases.Status` (`1..5`)
* `1` — `Draft`: مسودة قضية قيد الإعداد لدى المحامي.
* `2` — `SubmittedToCourt`: مرسلة للمحكمة وبانتظار اعتماد القاضي العام وتشكيل اللجنة.
* `3` — `PendingDefense`: معتمدة من القاضي العام وبانتظار تثبيت محامي الدفاع عن المدعى عليه.
* `4` — `UnderReview`: قيد النظر والجلسات أمام اللجنة المختصة.
* `5` — `Closed`: مغلقة بعد النطق بالحكم النهائي وتثبيت `FinalDecision` و`ClosedAt`.

### رموز القوائم الأخرى
* **تصنيفات القضايا (`CrimeCategories.CategoryId`):** `1` (`Felonies` جنايات)، `2` (`Misdemeanors` جنح)، `3` (`CivilCommercial` مدنية تجارية)، `4` (`Administrative` إدارية).
* **نوع المحامي (`Lawyers.LawyerType`):** `1` (`CourtLawyer` محامي محكمة)، `2` (`PrivateLawyer` محامي حر).
* **مصدر تمثيل الدفاع (`Cases.RepresentationSource`):** `1` (توكيل من أهل المدعى عليه)، `2` (انتداب من القاضي).
* **نوع طلب الدفاع (`DefenseRequests.RequestType`):** `1` (طلب توكيل من الأهل)، `2` (طلب انتداب من القاضي).
* **حالة طلب الدفاع (`DefenseRequests.Status`):** `1` (قيد الانتظار)، `2` (مقبول)، `3` (مرفوض).

---

## 5. مخطط العلاقات بين الجداول

```text
CrimeCategories (1) ──────< (N) Cases
CrimeCategories (1) ──────< (N) Judges [SpecialtyCategoryId]

Lawyers (1) ──────────────< (N) Cases [LawyerId]
Lawyers (1) ──────────────< (N) Cases [DefendantLawyerId]
Lawyers (1) ──────────────< (N) DefenseRequests

Cases (1) ────────────────< (N) CaseCommittee >────────── (1) Judges
Cases (1) ────────────────< (N) DefenseRequests
Cases (1) ────────────────< (N) CaseSessions
Cases (1) ────────────────< (N) Notifications [CaseId اختياري]