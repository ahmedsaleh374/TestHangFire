# 🔥 TestHangFire — ASP.NET Core 8 Web API + Hangfire

## 📖 Overview
**TestHangFire** هو مشروع تجريبي بسيط لتوضيح كيفية استخدام **Hangfire** في تشغيل الـ **Background Jobs** داخل تطبيق **ASP.NET Core 8 Web API**.  
المشروع يستخدم **Entity Framework Core** و **SQL Server** لتخزين المهام المجدولة (Jobs) وإدارتها من خلال لوحة تحكم Hangfire Dashboard.

---

## 🧱 Project Structure
```
TestHangFire.sln
└── TestHangFire/
    ├── Program.cs
    ├── appsettings.json
    ├── appsettings.Development.json
    ├── Controllers/
    │   └── WeatherForecastController.cs
    ├── Data/
    │   └── HangfreDbContext.cs
    ├── Migrations/
    │   ├── 20251006165318_InitailCreate.cs
    │   └── HangfreDbContextModelSnapshot.cs
    ├── Models/
    ├── Properties/
    │   └── launchSettings.json
    ├── TestHangFire.csproj
    └── TestHangFire.http
```

---

## 🧩 Technologies Used
- **.NET 8 (ASP.NET Core Web API)**
- **Hangfire** — Background jobs processing
- **Entity Framework Core** — Data access
- **SQL Server** — Job storage
- **Swagger / OpenAPI** — API documentation

---

## ⚙️ Key Features
- تنفيذ **Background Jobs** باستخدام Hangfire (Fire-and-Forget, Delayed, Recurring)
- **Hangfire Dashboard** لعرض وإدارة الـ Jobs
- **EF Core + SQL Server** لتخزين بيانات الـ Jobs
- **Swagger UI** لتجربة الـ API endpoints

---

## 🧠 Architecture Overview

| Layer | Responsibility |
|-------|----------------|
| **Controllers** | API endpoints to trigger or monitor background jobs |
| **Data** | EF Core context and database migrations |
| **Hangfire Configuration** | إعداد Hangfire داخل `Program.cs` |
| **Swagger** | لتوثيق الـ APIs واختبارها بسهولة |

---

## 🚀 Getting Started

### 🧰 Prerequisites
- [.NET SDK 8.0+](https://dotnet.microsoft.com/)
- [SQL Server](https://www.microsoft.com/en-us/sql-server)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or VS Code

---

### ⚙️ Configuration
تحقق من إعدادات قاعدة البيانات داخل `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=HangfireDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

---

### ▶️ Run the Project
```bash
dotnet run
```

أو من داخل Visual Studio اضغط **F5** للتشغيل.

بعد التشغيل:
- Swagger UI → http://localhost:5000/swagger  
- Hangfire Dashboard → http://localhost:5000/hangfire  

---

## 🧩 Common Hangfire Jobs

| Type | Description | Example |
|------|--------------|----------|
| Fire-and-Forget | Runs once immediately | `BackgroundJob.Enqueue(() => Console.WriteLine("Hello Hangfire!"));` |
| Delayed Job | Runs after delay | `BackgroundJob.Schedule(() => Console.WriteLine("Delayed job"), TimeSpan.FromMinutes(1));` |
| Recurring Job | Runs on schedule | `RecurringJob.AddOrUpdate("job1", () => Console.WriteLine("Every minute"), Cron.Minutely);` |

---

## 🧠 Example — Program.cs (Main Setup)
```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add DbContext
builder.Services.AddDbContext<HangfreDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Hangfire
builder.Services.AddHangfire(x => 
    x.UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHangfireServer();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Hangfire Dashboard
app.UseHangfireDashboard();

// Example Background Job
BackgroundJob.Enqueue(() => Console.WriteLine("Hangfire Job Started!"));

app.MapControllers();
app.Run();
```

---

## 💻 How It Works
1. عند تشغيل التطبيق، Hangfire بيعمل initialize لقاعدة البيانات.
2. بتقدر تضيف Jobs من الكود أو من الـ API.
3. تقدر تتابع الـ Jobs وتشوف الـ status من لوحة التحكم.
4. تقدر تضيف Recurring Jobs بمواعيد مجدولة (مثلاً كل دقيقة، كل ساعة...).

---

## 🧾 License
This project is licensed under the **MIT License** — free to use and modify.

---

## ❤️ Author
Developed by **Ahmed Saleh**  
🎯 Learning background jobs with **Hangfire + ASP.NET Core 8**

#dotnet #aspnetcore #hangfire #backgroundjobs #efcore #sqlserver #backend #csharp #softwaredevelopment
