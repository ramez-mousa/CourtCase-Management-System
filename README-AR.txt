مشغّل CourtCase بصيغة EXE
========================

هذه الحزمة تنشئ ملف StartCourtCase.exe لمجلد النشر الحالي.

1) فك محتويات ZIP مباشرة داخل مجلد المشروع الرئيسي بجانب dist، مثلاً:
   C:\Users\ACAD CENTER\Documents\CourtCase-Management-System\

   يجب أن يصبح الشكل:
   CourtCase-Management-System\
     dist\
     StartCourtCaseLauncher\
     Build-StartCourtCase-EXE.cmd

2) يلزم تثبيت .NET 8 SDK على جهاز البناء (ليس Runtime فقط).
   الجهاز الذي سيشغل التطبيق يحتاج Microsoft.WindowsDesktop.App 8.0.

3) افتح CMD في مجلد CourtCase-Management-System ونفّذ:
   Build-StartCourtCase-EXE.cmd

4) سيُنشأ الملف:
   dist\StartCourtCase.exe

وظيفة المشغّل:
- يفحص خدمة MSSQL$SQLEXPRESS، ويطلب موافقة UAC فقط إذا كانت متوقفة وتحتاج صلاحية.
- إذا كان API جاهزاً على HTTPS يعيد استخدامه.
- وإلا يشغّل CourtCase.API.exe مع:
  http://localhost:5062 و https://localhost:7022
- ينتظر الاستجابة الناجحة من:
  https://localhost:7022/api/Committee/judges
- يتحقق من شهادة TLS بشكل طبيعي؛ لا يتجاوز أخطاء الثقة.
- بعد نجاح الفحص يشغّل CourtCaseSystem.Frontend.exe.
- لا ينهي أي عملية أخرى ولا يحذف أي ملف.
- يسجل تشغيل API والأخطاء في:
  %LOCALAPPDATA%\CourtCaseSystem\Logs

ملاحظة:
StartCourtCase.exe هو ملف مشغّل واحد، وليس بديلاً عن ملفات API وWPF وDLLs الموجودة في dist.
هذه الحزمة لا تتضمن سورس API أو Frontend ولا تعدّلها.
