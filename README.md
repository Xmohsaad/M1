# BlazorERP - Mini ERP Framework

نظام ERP مصغر مبني بتقنية **Blazor Server** مع **ADO.NET** كلاسيكي بدون Entity Framework.

يعتمد على تخزين تعريف الجداول والحقول (Field Definitions) داخل قاعدة البيانات، مما يتيح للنظام توليد الشاشات بالكامل ديناميكياً بدون كتابة كود جديد — مشابه لأنظمة مثل **Odoo** و **Dynamics** و **XAF**.

## المميزات

- **Dynamic Forms** — نماذج ديناميكية تُنشأ من تعريف الحقول في قاعدة البيانات
- **Dynamic Grid** — جداول بيانات ديناميكية
- **Generic CRUD Engine** — محرك CRUD واحد لجميع الجداول
- **Dynamic Menu** — قائمة تنقل ديناميكية من قاعدة البيانات
- **Login & Authentication** — نظام تسجيل دخول
- **Permissions** — صلاحيات حقيقية (عرض / إضافة / تعديل / حذف) لكل دور على كل جدول
- **Soft Delete** — حذف ناعم بدون إزالة البيانات
- **ADO.NET Classic** — بدون Entity Framework أو مكتبات خارجية
- **RTL Support** — دعم كامل للغة العربية

## التقنيات المستخدمة

| التقنية | الوصف |
|---------|-------|
| Blazor Server (.NET 8) | واجهة المستخدم |
| SQL Server | قاعدة البيانات |
| ADO.NET | الوصول للبيانات (Insert, Update, Delete, Select) |
| Bootstrap 5 RTL | التصميم |
| Bootstrap Icons | الأيقونات |

## هيكل قاعدة البيانات

```
sys_Tables          — تعريف الجداول (مثل ir.model في Odoo)
sys_Fields          — تعريف الحقول لكل جدول (مثل ir.model.fields)
sys_Data            — السجلات الفعلية (EAV header)
sys_DataValues      — قيم الحقول (EAV values)
sys_Menus           — القائمة الديناميكية
sys_Users           — المستخدمين
sys_Roles           — الأدوار
sys_UserRoles       — ربط المستخدمين بالأدوار
sys_Permissions     — الصلاحيات (لكل دور على كل جدول)
```

## التشغيل

### 1. إعداد قاعدة البيانات

قم بإنشاء قاعدة بيانات `BlazorERP` في SQL Server ثم نفّذ السكربت:

```sql
-- Run SQL/001_CreateDatabase.sql
```

### 2. تعديل Connection String

عدّل ملف `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=BlazorERP;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

### 3. تشغيل التطبيق

```bash
dotnet run
```

### 4. تسجيل الدخول

- **المستخدم:** `admin`
- **كلمة المرور:** `admin123`

## الهيكل البرمجي

```
BlazorERP/
├── Components/
│   ├── Layout/
│   │   └── MainLayout.razor          — التخطيط الرئيسي مع القائمة الديناميكية
│   └── Pages/
│       ├── Auth/
│       │   └── Login.razor            — صفحة تسجيل الدخول + لوحة التحكم
│       └── Erp/
│           ├── DynamicTable.razor      — الشاشة العامة (Grid + Form)
│           ├── AdminTables.razor       — إدارة الجداول
│           ├── AdminFields.razor       — إدارة الحقول
│           ├── AdminUsers.razor        — إدارة المستخدمين
│           └── AdminPermissions.razor  — إدارة الصلاحيات
├── Data/
│   └── DbHelper.cs                    — ADO.NET كلاسيكي
├── Models/
│   └── TableDefinition.cs             — جميع الـ Models
├── Services/
│   ├── TableService.cs                — خدمة الجداول والحقول
│   ├── CrudService.cs                 — محرك CRUD العام
│   ├── AuthService.cs                 — خدمة المصادقة
│   ├── MenuService.cs                 — خدمة القائمة الديناميكية
│   ├── PermissionService.cs           — خدمة الصلاحيات
│   └── SessionService.cs             — حالة الجلسة
├── SQL/
│   └── 001_CreateDatabase.sql         — سكربت إنشاء قاعدة البيانات
└── Program.cs                         — نقطة البداية
```

## كيف يعمل النظام؟

1. **تعريف الجدول:** أضف جدول جديد من صفحة "إدارة الجداول"
2. **تعريف الحقول:** أضف الحقول المطلوبة لكل جدول من صفحة "إدارة الحقول"
3. **إعداد الصلاحيات:** حدد صلاحيات كل دور على كل جدول
4. **استخدام النظام:** النظام يولّد تلقائياً شاشة CRUD كاملة (Grid + Form) لكل جدول

**لا حاجة لكتابة كود جديد لإضافة شاشة جديدة!**

## الجداول المُعدّة مسبقاً

| الجدول | الوصف |
|--------|-------|
| العملاء (Customers) | إدارة بيانات العملاء |
| المنتجات (Products) | إدارة المنتجات والأسعار |
| الطلبات (Orders) | إدارة الطلبات مع ربط بالعملاء (Lookup) |
| الموظفين (Employees) | إدارة بيانات الموظفين |
