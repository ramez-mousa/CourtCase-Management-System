# CourtCase Management System - Backend API (CourtCase.API v2.0)

واجهة برمجة التطبيقات (RESTful Web API) الخاصة بنظام إدارة القضايا واللجان القضائية وإجراءات الدفاع والجلسات والإشعارات، مبنية باستخدام **ASP.NET Core 8** و **Entity Framework Core** مع قاعدة بيانات **SQL Server (CourtCaseDB)**.

---

## 1. إعدادات التشغيل والاتصال (Base URLs)

تم ضبط بيئة التطوير لتدعم سياسة **CORS (AllowAll)** وتعطيل التوجيه الإجباري لـ HTTPS أثناء التطوير لتسهيل ربط تطبيق سطح المكتب (WPF):

- **رابط التطوير المباشر (HTTP - الموصى به للربط الأولي):** http://localhost:5062
- **رابط التطوير الآمن (HTTPS):** https://localhost:7022
- **واجهة توثيق واختبار المسارات (Swagger UI):**
  - http://localhost:5062/swagger
  - https://localhost:7022/swagger

---

## 2. دورة حياة القضية والحالات (CaseStatus - v2.0)

تمر القضية بالمراحل الخمس التالية، مع تطبيق قيود التعديل والانتقال وقفل الجلسات بعد النطق بالحكم أو إغلاق القضية:

| القيمة (`status`) | الاسم البرمجي | الوصف | الصلاحيات والقيود |
| :--- | :--- | :--- | :--- |
| `1` | `Draft` | مسودة | قابلة للتعديل من قبل المحامي المنشئ قبل الإرسال أو الاعتماد. |
| `2` | `SubmittedToCourt` | مرسلة للمحكمة | بانتظار إسنادها إلى لجنة قضائية من قبل القاضي العام (ويمكن تعديل بياناتها قبل الاعتماد). |
| `3` | `PendingDefense` | قيد التوكيل / المراجعة | مرحلة بانتظار توكيل أو انتداب محامي الدفاع وإتمام الربط قبل بدء الجلسات. |
| `4` | `UnderReview` | قيد النظر والجلسات | اللجنة مشكلة والجلسات قيد الجدولة والمتابعة وإضافة الملاحظات. |
| `5` | `Closed` | مغلقة / محكومة | **مقفلة نهائياً:** يُمنع التعديل، أو جدولة جلسات جديدة، أو إصدار حكم جديد. |

---

## 3. مسارات الـ API المعتمدة (Endpoints - v2.0)

### المصادقة (Auth)

- **POST /api/Auth/login**
  - **الوصف:** تسجيل دخول المستخدم (`Lawyer` / `GeneralJudge` / `CommitteeJudge`) وإرجاع بياناته ودوره (`role`)، بالإضافة إلى `specialtyCategoryId`، `lawyerType` (`1 = CourtLawyer`, `2 = PrivateLawyer`)، و`isAvailable`.
  - **Body:** `{ "userCode": "string", "password": "string" }`

### إدارة القضايا (Cases)

- **GET /api/Cases**
  - **الوصف:** جلب قائمة القضايا (يدعم التصفية الاختيارية عبر `?lawyerId={id}` وتشمل القضايا التي يكون فيها المحامي مدعياً أو محامي دفاع).
- **GET /api/Cases/{id}**
  - **الوصف:** جلب التفاصيل الكاملة لقضية محددة بما فيها محامي الدفاع، مصدر التمثيل (`representationSource`)، عداد الجلسات (`currentSessionCount`)، سجل الجلسات (`sessions`)، أعضاء اللجنة، والحكم.
- **POST /api/Cases**
  - **الوصف:** إنشاء قضية جديدة وتوليد رقم قضية تلقائي (`caseNumber`)، مع خيار الإرسال المباشر (`submitImmediately`) وتصدير ملف القضية.
  - **Body:** `{ "lawyerId": 0, "categoryId": 0, "title": "string", "description": "string", "submitImmediately": true }`
- **PUT /api/Cases/{id}**
  - **الوصف:** تعديل بيانات قضية في حالتي `Draft` أو `SubmittedToCourt` ما لم يتم اعتمادها (`approvedAt`) أو إغلاقها.
  - **Body:** `{ "lawyerId": 0, "categoryId": 0, "title": "string", "description": "string", "submitForReview": true }`
- **GET /api/Cases/{caseId}/sessions**
  - **الوصف:** جلب سجل جلسات القضية مرتباً تصاعدياً حسب رقم الجلسة (`sessionNumber`).
- **POST /api/Cases/{caseId}/defense-request**
  - **الوصف:** تقديم طلب توكيل دفاع (`FamilyRepresentation`) من قِبل محامي المدعى عليه ونقل القضية إلى `PendingDefense` إذا كانت مرسلة للمحكمة.
  - **Body:** `{ "lawyerId": 0, "lawyerType": 1, "clientNotes": "string" }`

### اللجان والقضاة والتصنيفات والجلسات (Committee)

- **GET /api/Committee/judges**
  - **الوصف:** جلب قائمة القضاة مع معلومات التخصص (`specialtyCategoryId` / `specialtyName`)، عدد القضايا النشطة (`activeCasesCount`)، وحالة العبء (`workloadStatus`).
- **GET /api/Committee/judges/recommended**
  - **الوصف:** جلب القضاة المرشحين مرتبين حسب الأقل انشغالاً (`activeCasesCount`) ويدعم التصفية حسب التخصص عبر `?categoryId={id}`.
- **GET /api/Committee/categories**
  - **الوصف:** جلب قائمة تصنيفات القضايا المعتمدة.
- **POST /api/Committee/cases/{caseId}/assign**
  - **الوصف:** إسناد القضية من قِبل القاضي العام (`isGeneralJudge`) إلى لجنة قضاة متوافقة مع التخصص وتحديث حالة القضية.
  - **Body:** `{ "generalJudgeId": 0, "judgeIds": [0] }`
- **POST /api/Committee/cases/{caseId}/appoint-lawyer**
  - **الوصف:** انتداب محامٍ للدفاع من قِبل القاضي وإنشاء طلب انتداب (`JudgeAppointment`) مع إرسال إشعار للمحامي.
  - **Body:** `{ "judgeId": 0, "lawyerId": 0 }`
- **POST /api/Committee/cases/{caseId}/sessions/next**
  - **الوصف:** إغلاق الجلسة الحالية (إن وُجدت)، زيادة عداد الجلسات (`currentSessionCount`)، وجدولة الجلسة القادمة (مع دعم `isVerdictSession` وقفل إضافة جلسات بعد اكتمال جلسة النطق بالحكم).
  - **Body:** `{ "judgeId": 0, "currentSessionNotes": "string", "nextSessionDate": "2026-12-15T10:00:00Z", "isVerdictSession": false }`
- **PUT /api/Committee/cases/{caseId}/notes**
  - **الوصف:** إضافة أو تحديث ملاحظات عضو اللجنة على القضية ما دامت غير مغلقة.
  - **Body:** `{ "judgeId": 0, "notes": "string" }`
- **POST /api/Committee/cases/{caseId}/verdict**
  - **الوصف:** إصدار الحكم النهائي من قِبل عضو في اللجنة، إكمال جلسة النطق بالحكم النشطة إن وُجدت، وتحديث حالة القضية إلى `Closed` (`5`).
  - **Body:** `{ "judgeId": 0, "verdictText": "string" }`

### طلبات الدفاع (DefenseRequests)

- **PUT /api/DefenseRequests/{requestId}/respond**
  - **الوصف:** تسجيل رد المحامي (`isAccepted`) على طلب التوكيل أو الانتداب، تحديث بيانات الدفاع وحالة التوفر عند القبول، وإرسال إشعار لأعضاء اللجنة.
  - **Body:** `{ "lawyerId": 0, "isAccepted": true, "responseNote": "string" }`

### المحامون (Lawyers)

- **GET /api/Lawyers/available**
  - **الوصف:** جلب قائمة المحامين المتاحين (`isAvailable = true`) مع دعم التصفية الاختيارية حسب النوع عبر `?lawyerType={1|2}`.

### الإشعارات (Notifications)

- **GET /api/Notifications/user/{userId}**
  - **الوصف:** جلب إشعارات مستخدم محدد مرتبة من الأحدث إلى الأقدم.
- **PUT /api/Notifications/{id}/read**
  - **الوصف:** تعليم إشعار محدد كمقروء (`isRead = true`).

---

## 4. خطوات التشغيل السريع

1. التأكد من إعداد نص الاتصال `DefaultConnection` في ملف `appsettings.json` ليشير إلى خادم SQL Server المحلي وتطبيق تحديثات مخطط قاعدة البيانات (`DefenseRequests`، `CaseSessions`، `Notifications`، والحقول المحدثة).
2. تطبيق التحديثات على قاعدة البيانات عند الحاجة عبر الأمر:

```bash
dotnet ef database update
