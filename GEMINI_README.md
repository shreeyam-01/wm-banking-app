# WM Secure Digital Banking Application — Project Progress & Context README (For Gemini)

> **Purpose:** Feed this file to Gemini to provide complete, up-to-date context on the architecture, implemented features, recent security/Docker updates, and demo credentials for this project.

---

## 1. Project Overview

- **Project Title:** Secure Digital Banking Application with AI-Powered Customer Support Assistant
- **Context:** Technical prototype / pre-joining assessment for **WM**
- **Core Modules:**
  1. **Customer Banking Portal (`/Customer`):** Registration, login, financial dashboard, intra-bank money transfers, transaction ledger, banking products catalog & applications, KYC document uploads, and notifications.
  2. **AI-Powered Support Agent Cockpit (`/Support`):** Ticket queue management, SLA alerts, ticket detail view with S3 KYC presigned document links, SES customer reply dispatch, and an AI triage assistant (Amazon Bedrock Claude 3 with deterministic local fallback).
  3. **Health & Diagnostics (`/health`, `/health/ready`):** Live SQLite connectivity, table record counts, and AWS integration status reporting.

---

## 2. Technology Stack

| Layer | Technology | Version / Details |
| :--- | :--- | :--- |
| **Framework** | ASP.NET Core MVC | `.NET 9.0` (`C#`) |
| **ORM & Database** | Entity Framework Core + SQLite | `9.0.2` (`wm_banking.db`) |
| **Auth & Security** | ASP.NET Core Identity | `9.0.2` (PBKDF2 hashing, `SameSite=Strict` cookies, CSRF antiforgery, 5-attempt / 15-min lockout) |
| **Diagnostics** | EF Core Health Checks | `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore` `9.0.2` |
| **AWS Cloud SDKs** | S3, Bedrock Runtime, SES | `AWSSDK.S3` `4.1.2.1`, `AWSSDK.BedrockRuntime` `4.1.1`, `AWSSDK.SimpleEmail` `4.1.0.2` |
| **Frontend** | Razor Views, Bootstrap 5, Custom CSS/JS | `wwwroot/css/banking.css`, `wwwroot/js/banking.js` |
| **Containerization** | Docker (Multi-stage `.NET 9`) | `mcr.microsoft.com/dotnet/sdk:9.0` & `mcr.microsoft.com/dotnet/aspnet:9.0` |

---

## 3. Progress Summary (What Has Been Completed)

### Phase 1: Core Banking Portal, Support Desk & Identity Security ✅
- Configured `BankingDbContext` extending `IdentityDbContext<ApplicationUser>` with decimal-to-`TEXT` column mappings for SQLite.
- Implemented role-based access (`Customer`, `SupportAgent`, `Administrator`) and Account enrollment/login (`AccountController`).
- Built Customer Portal views and services (`CustomerController`, `BankingService`): Dashboard, Profile, Products Catalog, Product Application, Applications tracking, KYC upload/download, and Notifications.
- Built Support Agent Desk (`SupportController`, `SupportTicketService`): Dashboard, Ticket Queue, Ticket Detail, History, and AI Assistant Workbench.

### Phase 2: Transactional Banking Engine ✅
- Added `Transaction` model (`FromAccountNumber`, `ToAccountNumber`, `Amount`, `TransactionType` Debit/Credit, `TransactionDate`, `Reference`, `Description`, `BalanceAfter`).
- Implemented `/Customer/Transfer` with validation (positive amount, sufficient balance, self-transfer prevention, recipient lookup, atomic double-entry debit/credit ledger entries, and notifications).
- Implemented `/Customer/Transactions` statement ledger view.

### Phase 3: AWS Cloud Integrations with Graceful Fallback ✅
- **Amazon S3 (`S3StorageService`):** Uploads KYC documents to bucket `wm-banking-kyc-shreeyam` (`ap-southeast-2`) and generates 15-minute presigned URLs for support agents; falls back to local storage under `wwwroot/uploads/kyc` if unavailable.
- **Amazon Bedrock (`BedrockAiAssistantService`):** Calls Claude 3 (`anthropic.claude-3-haiku-20240307-v1:0`, `us-east-1`) for ticket summary, sentiment score/label, suggested response, and next-best action; falls back to `AiAssistantService` deterministic triage if Bedrock fails or credentials are invalid.
- **Amazon SES (`SesEmailService`):** Dispatches HTML/text notifications for transfers, KYC events, and agent ticket replies (`notifications@wmbanking.com`); falls back to simulated logging when unavailable or sandboxed.

### Phase 4: Secrets Hardening, Containerization & Startup Seeding ✅ (Latest)
- **Secured `appsettings.json`:** Replaced raw AWS keys with placeholders `"YOUR_AWS_ACCESS_KEY_ID_HERE"` and `"YOUR_AWS_SECRET_ACCESS_KEY_HERE"`.
- **Added `.gitignore`:** Excludes `appsettings.json`, `appsettings.Development.json`, `bin/`, `obj/`, `out/`, `.vs/`, `.vscode/`, and `*.db*` files from Git tracking.
- **Added `Dockerfile`:** Multi-stage .NET 9 build/publish targeting `mcr.microsoft.com/dotnet/aspnet:9.0`, exposing port `8080`, and setting `ASPNETCORE_URLS=http://+:8080`.
- **Added `.dockerignore`:** Excludes `bin/`, `obj/`, `.git/`, and `.vs/` directories from Docker build context.
- **Verified Auto-Seeding (`DbInitializer.cs`):** Confirmed `DbInitializer.SeedAsync` creates SQLite tables (`EnsureCreatedAsync` + `CREATE TABLE IF NOT EXISTS "Transactions"`) and seeds all demo roles, 5 users, 5 products, and 4 initial transactions automatically when starting against a fresh/empty database.

---

## 4. Current Project Structure

```text
WM_BANKING_PROJECT/
├── Configuration/
│   ├── AwsIntegrationOptions.cs
│   └── AwsSettings.cs
├── Controllers/
│   ├── AccountController.cs
│   ├── CustomerController.cs
│   ├── HealthController.cs
│   ├── HomeController.cs
│   └── SupportController.cs
├── Data/
│   ├── BankingDbContext.cs
│   └── DbInitializer.cs
├── Models/
│   ├── ApplicationUser.cs
│   ├── BankingProduct.cs
│   ├── CustomerNotification.cs
│   ├── KycDocument.cs
│   ├── ProductApplication.cs
│   ├── SupportTicket.cs
│   ├── TicketAiInsight.cs
│   └── Transaction.cs
├── Properties/
│   └── launchSettings.json
├── Services/
│   ├── AiAssistantService.cs / IAiAssistantService.cs
│   ├── BankingService.cs / IBankingService.cs
│   ├── BedrockAiAssistantService.cs
│   ├── S3StorageService.cs / IS3StorageService.cs
│   ├── SesEmailService.cs / ISesEmailService.cs
│   └── SupportTicketService.cs / ISupportTicketService.cs
├── ViewModels/
│   ├── AccountViewModels.cs
│   ├── CustomerViewModels.cs
│   └── SupportViewModels.cs
├── Views/
│   ├── Account/ (AccessDenied, Login, Register)
│   ├── Customer/ (Applications, Apply, Dashboard, Kyc, Notifications, Products, Profile, Support, Transactions, Transfer)
│   ├── Home/ (Index, Privacy, Security)
│   ├── Shared/ (Error, _CustomerSidebar, _Layout, _SupportSidebar, _ValidationScriptsPartial)
│   └── Support/ (AiAssistant, Dashboard, History, TicketDetail, Tickets)
├── wwwroot/ (css/, images/, js/, lib/, uploads/)
├── .dockerignore
├── .gitignore
├── appsettings.json              # Excluded from Git; contains placeholder AWS keys
├── appsettings.Development.json  # Excluded from Git
├── Dockerfile
├── Program.cs
└── WmBankingApp.csproj
```

---

## 5. Pre-Seeded Demo Accounts (`DbInitializer.cs`)

On startup, `DbInitializer.SeedAsync` seeds the following accounts if not already present:

| Role | Full Name | Email | Password | Account / ID | Balance / Tier |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `Customer` | Shreeyam Acharya | `shreeyam@wmbanking.com` | `shreeyam123` | `4820-9182-7364` (`WM-CUST-90210`) | `$42,850.75` — Platinum Wealth |
| `Customer` | Himal Everest | `himal@wmbanking.com` | `himal123` | `9012-3456-7890` (`WM-CUST-11840`) | `$12,500.00` — Standard |
| `Customer` | Nadi Karnali | `nadi@wmbanking.com` | `nadi123` | `5531-8290-4102` (`WM-CUST-44120`) | `$28,400.00` — Gold Business |
| `Customer` | Taal Phewa | `taal@wmbanking.com` | `taal123` | `6194-2058-3317` (`WM-CUST-77402`) | `$65,200.00` — Platinum Wealth |
| `SupportAgent` | SHREE-SUPPORT | `shree-support@wmbanking.com` | `shree-support123` | `AGENT-INTERNAL` (`WM-AGENT-001`) | Staff Specialist |

Also seeded on fresh startup:
- **5 Banking Products** (`High-Yield Platinum Savings`, `Wealth Premier Checking`, `12-Month Fixed Term CD`, `WM Apex Infinite Credit Card`, `Commercial Growth Loan`)
- **4 Initial Ledger Transactions**

---

## 6. How to Run & Verify

### Option A: Local .NET CLI
```powershell
dotnet restore
dotnet build
dotnet run --launch-profile http
```
- App URL: `http://localhost:5237` (or `https://localhost:7053` with `https` profile)
- Health endpoints: `http://localhost:5237/health` and `http://localhost:5237/health/ready`

### Option B: Docker Container
```powershell
docker build -t wm-banking-app .
docker run -p 8080:8080 `
  -e AwsSettings__AccessKey="YOUR_REAL_KEY" `
  -e AwsSettings__SecretKey="YOUR_REAL_SECRET" `
  wm-banking-app
```
- App URL: `http://localhost:8080`
- Health endpoint: `http://localhost:8080/health`

*(Note: Inject real AWS credentials via environment variables or ASP.NET Core User Secrets rather than committing them to `appsettings.json`. If placeholder keys are left as-is, S3/Bedrock/SES calls will gracefully fall back to local storage, deterministic AI triage, and simulated email logs.)*

---

## 7. Suggested Prompt to Paste into Gemini

> *"I am continuing work on the WM Secure Digital Banking Application (.NET 9 ASP.NET Core MVC, EF Core 9, SQLite, Identity, Docker, and AWS S3/Bedrock/SES with local fallbacks). I've attached `GEMINI_README.md` with the current architecture, recent progress, and seeded accounts. Please review it and help me with: [DESCRIBE YOUR NEXT TASK HERE]."*
