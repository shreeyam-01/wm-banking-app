# WM Secure Digital Banking Application with AI-Powered Support Assistant

A production-ready, full-stack secure digital banking portal and support desk ecosystem built for mentor review. The application provides customer banking workflows, role-based identity management, dynamic support ticket triage, and live AWS cloud integrations with graceful local fallbacks.

---

## 1. Project Overview & Comprehensive Change History

- **Project Name:** WM Secure Digital Banking Application with AI-Powered Support Assistant
- **Overview:** A full-stack ASP.NET Core 9.0 MVC digital banking platform combining a Customer Banking Portal and an AI-augmented Support Agent Desk. It features dynamic support ticket submission and triage, double-entry ledger transfers, product applications, KYC document management, identity security, and live AWS service integrations.

### Comprehensive Chronology of Changes (Up to Live Deployment)

- **Phase 1 (Core Engine & Identity):**
  - Implemented ASP.NET Core Identity with PBKDF2 salted password hashing, role-based access control (`Customer`, `SupportAgent`, `Administrator`), CSRF anti-forgery token validation, and strict cookie security (`SameSite=Strict`, `HttpOnly`, 5-attempt / 15-minute lockout enforcement).
  - Built customer portals for balance tracking, funds transfer, product applications, KYC verification, notifications, and support ticket submission.
- **Phase 2 (Banking Ledger & Workflows):**
  - Engineered atomic double-entry transaction processing (debit/credit) via the `Transaction` entity and `BankingService`.
  - Added real-time account balance updates, transaction statement ledger generation (`/Customer/Transactions`), and product application origination (`/Customer/Products`, `/Customer/Apply`, `/Customer/Applications`).
- **Phase 3 (AWS Cloud Integration & Fallbacks):**
  - Integrated official AWS SDKs for .NET services:
    - **Amazon S3 (`wm-banking-kyc-shreeyam`):** Uploads KYC documents directly to S3 and generates 15-minute presigned URLs for support agent viewing; falls back to local encrypted/disk storage (`wwwroot/uploads/kyc`) if AWS is unreachable.
    - **Amazon Bedrock (Claude 3 Haiku):** Performs ticket summarization, sentiment scoring (0-100), suggested response drafting, and next-best action recommendations; falls back to deterministic local AI triage (`AiAssistantService`) if AWS credentials or services are unavailable.
    - **Amazon SES:** Sends transactional HTML and plain-text email notifications for money transfers, KYC updates, and support ticket replies; falls back to local log simulation when sandboxed or unconfigured.
- **Phase 4 (Visual Refactoring & UX Cleanup):**
  - Replaced generic AI-templated UI elements with a clean, realistic fintech aesthetic (`wwwroot/css/banking.css`, `wwwroot/js/banking.js`).
  - Integrated local project branding (`namaste.png`).
  - Standardized agent naming (`SHREEAI` assistant and `SHREE-SUPPORT` agent) and customer personas (Shreeyam Acharya, Himal Everest, Nadi Karnali, Taal Phewa).
  - Removed hardcoded static pre-filled ticket data in favor of dynamic user-submitted tickets.
- **Phase 5 (Production Hardening & Live Cloud Deployment):**
  - Secured project credentials by stripping raw AWS keys from `appsettings.json` (replacing them with placeholder strings) and adding `.gitignore` rules to exclude `appsettings.json` and `appsettings.Development.json` from Git tracking.
  - Created a multi-stage `Dockerfile` targeting .NET 9 (`ASPNETCORE_URLS=http://+:8080`) and `.dockerignore` excluding `bin`, `obj`, `.git`, and `.vs`.
  - Enabled automatic startup database initialization and seeding in `DbInitializer.cs` when SQLite tables do not exist.
  - Deployed to a Render.com web service with environment variable secret injection (`AwsSettings__*`), making the application accessible 24/7 via public HTTPS.

---

## 2. Technology Stack

| Component | Technology | Version / Configuration |
| :--- | :--- | :--- |
| **Framework** | ASP.NET Core MVC | .NET 9.0 (C#) |
| **Database & ORM** | Entity Framework Core with SQLite | EF Core 9.0.2 (`wm_banking.db`) |
| **Security & Auth** | ASP.NET Core Identity | 9.0.2 (PBKDF2 salted hashing, CSRF Anti-Forgery Tokens, `SameSite=Strict` cookies, 5-attempt / 15-minute lockout) |
| **AWS Cloud SDKs (.NET 9)** | Amazon S3, Bedrock Runtime, Simple Email | `AWSSDK.S3` v4.1.2.1, `AWSSDK.BedrockRuntime` v4.1.1, `AWSSDK.SimpleEmail` v4.1.0.2 |
| **Frontend** | Razor Views, Bootstrap 5, Custom CSS/JS | `wwwroot/css/banking.css`, `wwwroot/js/banking.js` |
| **Health Monitoring** | EF Core Health Checks | `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore` 9.0.2 (`/health`, `/health/ready`) |
| **Containerization & Hosting** | Docker & Render.com | Multi-stage Docker (`mcr.microsoft.com/dotnet/sdk:9.0` / `mcr.microsoft.com/dotnet/aspnet:9.0`), Render.com Free Web Service |

---

## 3. System Architecture & Workflow Diagram

```text
+-------------------------------------------------------------------------+
|                            CLIENT LAYER                                 |
|   [ Web Browsers / Mentors ] ----> HTTPS / Port 8080 (Render / Docker)  |
+------------------------------------+------------------------------------+
                                     |
                                     v
+-------------------------------------------------------------------------+
|                       ASP.NET CORE 9 MVC APP                            |
|                                                                         |
|   +-----------------------+           +-----------------------------+   |
|   |  Customer Controller  |           |     Support Controller      |   |
|   |   - Dashboard         |           |   - Ticket Queue & SLA      |   |
|   |   - Money Transfer    |           |   - Presigned S3 Viewer     |   |
|   |   - Product Discovery |           |   - SHREEAI Workbench       |   |
|   +-----------+-----------+           +--------------+--------------+   |
|               |                                      |                  |
|               v                                      v                  |
|   +-----------------------------------------------------------------+   |
|   |              CORE SERVICES & IDENTITY SECURITY                  |   |
|   |   - BankingService          - SupportTicketService              |   |
|   |   - IdentityDbContext       - PBKDF2 Hashing / Cookies / CSRF   |   |
|   +-----------+--------------------------------------+--------------+   |
+---------------+--------------------------------------+------------------+
                |                                      |
                v                                      v
+-------------------------------+   +-------------------------------------+
|      PERSISTENCE LAYER        |   |         AWS CLOUD INTEGRATIONS      |
|                               |   |                                     |
|  EF Core 9 + SQLite           |   |  Amazon S3                          |
|  (`wm_banking.db`)            |   |   - Presigned KYC URLs (15 min)     |
|                               |   |  Amazon Bedrock                     |
|  - Users & Roles              |   |   - Claude 3 Haiku (SHREEAI Triage) |
|  - Double-Entry Ledger        |   |  Amazon SES                         |
|  - Support Tickets & Products |   |   - Transaction & Ticket Emails     |
+-------------------------------+   +-------------------------------------+
```

---

## 4. Detailed Project Structure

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
├── wwwroot/ (css/, images/, js/, lib/, uploads/, namaste.png)
├── .dockerignore
├── .gitignore
├── appsettings.json              (Contains placeholder keys only)
├── Dockerfile
├── Program.cs
└── WmBankingApp.csproj
```

---

## 5. Pre-Seeded Accounts & Demo Credentials

On startup, `DbInitializer.SeedAsync` creates the SQLite schema if tables do not exist and seeds the following standardized accounts (standard password pattern: `name123`), along with 5 banking products and 4 initial ledger transactions:

| Account Holder / Agent | Role | Email | Password | Account Number / ID | Tier & Starting Balance |
| :--- | :--- | :--- | :--- | :--- | :--- |
| Shreeyam Acharya | `Customer` | `shreeyam@wmbanking.com` | `shreeyam123` | `4820-9182-7364` (`WM-CUST-90210`) | Platinum Wealth (`$42,850.75`) |
| Himal Everest | `Customer` | `himal@wmbanking.com` | `himal123` | `9012-3456-7890` (`WM-CUST-11840`) | Standard (`$12,500.00`) |
| Nadi Karnali | `Customer` | `nadi@wmbanking.com` | `nadi123` | `5531-8290-4102` (`WM-CUST-44120`) | Gold Business (`$28,400.00`) |
| Taal Phewa | `Customer` | `taal@wmbanking.com` | `taal123` | `6194-2058-3317` (`WM-CUST-77402`) | Platinum Wealth (`$65,200.00`) |
| SHREE-SUPPORT | `SupportAgent` | `shree-support@wmbanking.com` | `shree-support123` | `AGENT-INTERNAL` (`WM-AGENT-001`) | Internal Support Agent Desk (`$0.00`) |

---

## 6. Running the Application Locally

### Terminal Execution (.NET 9 CLI)

1. Restore NuGet dependencies:
   ```powershell
   dotnet restore
   ```
2. Build the application:
   ```powershell
   dotnet build
   ```
3. Run the application with the HTTP launch profile:
   ```powershell
   dotnet run --launch-profile http
   ```
4. Open a browser and navigate to `http://localhost:5237` (diagnostic endpoints are available at `/health` and `/health/ready`).

### Managing Local AWS Credentials (.NET User Secrets)

Because `appsettings.json` stores dummy placeholder credentials (`YOUR_AWS_ACCESS_KEY_ID_HERE` and `YOUR_AWS_SECRET_ACCESS_KEY_HERE`) and is excluded from Git tracking via `.gitignore`, set local AWS credentials securely using .NET User Secrets:

```powershell
dotnet user-secrets init
dotnet user-secrets set "AwsSettings:AccessKey" "YOUR_ACCESS_KEY"
dotnet user-secrets set "AwsSettings:SecretKey" "YOUR_SECRET_KEY"
```

### Docker Container Execution

Build and run the containerized application locally on port `8080`:

```powershell
docker build -t wm-banking-app .
docker run -p 8080:8080 -e AwsSettings__AccessKey="YOUR_KEY" -e AwsSettings__SecretKey="YOUR_SECRET" wm-banking-app
```

Access the containerized application at `http://localhost:8080`.

---

## 7. Production Cloud Deployment Details

- **Hosting Platform:** Render.com Free Web Service running a multi-stage Docker build (`Dockerfile`).
- **Build & Runtime Images:**
  - Build stage: `mcr.microsoft.com/dotnet/sdk:9.0` (restores and publishes `WmBankingApp.csproj` in `Release` configuration).
  - Runtime stage: `mcr.microsoft.com/dotnet/aspnet:9.0` (exposes port `8080` with `ASPNETCORE_URLS=http://+:8080`).
- **Startup Database Provisioning:** When the container starts without an existing SQLite database, `DbInitializer.SeedAsync` creates all Identity and banking tables via Entity Framework Core (`EnsureCreatedAsync` and `Transactions` table verification) and seeds the demo accounts, banking products, and initial transactions automatically.
- **Cloud Environment Variable Key Mappings:**

| Environment Variable | Purpose |
| :--- | :--- |
| `AwsSettings__AccessKey` | AWS IAM Access Key ID injected at runtime |
| `AwsSettings__SecretKey` | AWS IAM Secret Access Key injected at runtime |
| `AwsSettings__Region` | Default AWS region (e.g., `us-east-1`) |
| `AwsSettings__S3__BucketName` | Target S3 bucket for KYC documents (`wm-banking-kyc-shreeyam`) |
| `AwsSettings__S3__Enabled` | Enables or disables live Amazon S3 integration (`true` / `false`) |
| `AwsSettings__Bedrock__Enabled` | Enables or disables live Amazon Bedrock Claude 3 triage (`true` / `false`) |
| `AwsSettings__Ses__Enabled` | Enables or disables live Amazon SES email dispatch (`true` / `false`) |
