# DMM - نظام إدارة الديون (Debt Management System)

تطبيق سطح مكتب بنظام Windows Forms (بدون الحاجة إلى DevExpress) لإدارة العملاء والموردين والديون والدفعات والمستخدمين، متصل مباشرة بقاعدة بيانات **SQL Server (`DBDMM`)**.

## معاينة الواجهة

### شاشة تسجيل الدخول
![شاشة تسجيل الدخول](screenshots/login.png)

### لوحة التحكم الرئيسية
![لوحة التحكم الرئيسية](screenshots/dashboard.png)

## المميزات

- يعمل مباشرة بـ **.NET 8 Windows Forms** بدون أي مكتبات تجارية أو تراخيص DevExpress.
- متصل فعلياً بقاعدة بيانات **SQL Server** (`DBDMM`) بنفس الجداول السبعة الأصلية في `MDMM.edmx`:
  - `TB_Customers` (العملاء)
  - `TB_Suppliers` (الموردون)
  - `TB_Debit_Customer` (ديون العملاء)
  - `TB_Debit_Supplier` (ديون الموردين)
  - `TB_PaymentCustomers` (دفعات العملاء)
  - `TB_PaymentSupplier` (دفعات الموردين)
  - `TB_User` (المستخدمون)
- **إنشاء تلقائي لقاعدة البيانات**: عند تشغيل البرنامج لأول مرة، يقوم تلقائياً بإنشاء قاعدة البيانات `DBDMM` وجميع الجداول والعلاقات وحساب المدير الافتراضي إن لم تكن موجودة.
- يحتوي أيضاً على سكربت SQL جاهز في `Database/Create_DBDMM.sql` لمن يريد إنشاء القاعدة يدوياً.

## بيانات الدخول الافتراضية

- **اسم المستخدم:** `admin`
- **كلمة المرور:** `admin`

## المتطلبات

- نظام Windows
- **.NET 8 SDK / Desktop Runtime**
- **SQL Server LocalDB** (أو أي خادم SQL Server — يمكنك تعديل سلسلة الاتصال في `App.config`)

## التشغيل السريع

```powershell
dotnet restore
dotnet run
```

أو افتح `DMM.sln` في **Visual Studio** واضغط **Run**.

## إعدادات قاعدة البيانات

الإعداد الافتراضي في `App.config` يستخدم `(localdb)\MSSQLLocalDB` مع قاعدة البيانات `DBDMM`.
لتغيير الخادم (مثلاً إلى `AZAD\MS2025`) عدّل `data source` داخل `connectionStrings` في ملف `App.config`.
