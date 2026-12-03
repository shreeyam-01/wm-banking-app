# Secure Digital Banking Application with AI-Powered Customer Support Assistant

A secure digital banking web application built with **ASP.NET Core MVC (.NET 9)**, **Entity Framework Core 9**, and **SQLite**, designed as a technical prototype for WM.

> 🤖 **Working with ChatGPT or an AI Assistant?**
> A ready-to-copy context file has been prepared specifically for feeding into ChatGPT: **[`CHATGPT_CONTEXT.md`](file:///d:/WM_BANKING_PROJECT/CHATGPT_CONTEXT.md)**. It includes project goals, architectural constraints, test credentials, file inventory, and a suggested continuation prompt.

---

## 🏛️ Architecture Overview

The application is structured using a clean, maintainable Model-View-Controller (MVC) architecture with modular separation of concerns:

- **Customer Banking Portal:** Self-service digital banking interface featuring account enrollment, product application workflows, KYC document management, and customer notifications.
- **Support Agent AI Dashboard:** AI-augmented customer support desk providing real-time sentiment scoring, automated ticket summarization, agent response generation, and next-best-action recommendations.
- **Security & Identity Foundation:** Built on ASP.NET Core Identity with cryptographic salted password hashing (PBKDF2), CSRF protection, and role-based access control.
- **Cloud-Ready Interfaces:** Structured configuration placeholders ready for seamless integration with **Amazon S3** (KYC storage), **Amazon Bedrock** (LLM inference), and **Amazon SES** (notifications) without hardcoded secrets.

---

## 🛠️ Technology Stack

| Component | Technology | Version |
| :--- | :--- | :--- |
| **Framework** | ASP.NET Core MVC | .NET 9.0 (C# 13) |
| **Data Access** | Entity Framework Core | 9.0.2 |
| **Database** | SQLite (Local Development) | 3.x (`wm_banking.db`) |
| **Security / Auth** | ASP.NET Core Identity | 9.0.2 (PBKDF2 with HMAC-SHA256/512) |
| **UI Framework** | Bootstrap 5.3 & Bootstrap Icons | 5.3.3 / 1.11.3 |
| **Diagnostics** | ASP.NET Core Health Checks | 9.0.2 |
| **AWS Cloud (Phase 3)** | Amazon S3, Bedrock (Claude 3), SES | AWSSDK (S3, Bedrock, SimpleEmail) |

---

## 🚀 Running the Application

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) installed on your system.

### Exact Run Commands

```powershell
# 1. Restore NuGet packages
dotnet restore

# 2. Build the project
dotnet build

# 3. Run the application
dotnet run --launch-profile http
```

Open your browser and navigate to:
```
http://localhost:5237
```
*(Or `https://localhost:7053` if running under the HTTPS profile)*

---

## 🔑 Pre-Seeded Demo Credentials

The database seeds automatically upon startup with initial accounts and tickets. You can use the quick login buttons on the homepage/login page, or enter credentials manually:

### 1. Customer Portal Account
- **Email:** `alex.morgan@wmbanking.com`
- **Password:** `SecureBanking@2026!`
- **Tier:** Platinum Wealth
- **Customer ID:** `WM-CUST-90210`
- **Account Number:** `4820-9182-7364`

### 2. Support Agent Desk Account
- **Email:** `agent.sarah@wmbanking.com`
- **Password:** `AgentSecure@2026!`
- **Role:** SupportAgent (Senior Triage Lead)
- **Agent ID:** `WM-AGENT-004`

---

## 📁 Project Directory Structure

```
D:\WM_BANKING_PROJECT
├── Configuration/
│   └── AwsIntegrationOptions.cs      # Settings models for S3, Bedrock, and SES
├── Controllers/
│   ├── AccountController.cs          # Register, Login, Logout, Demo Logins
│   ├── CustomerController.cs         # Dashboard, Profile, Products, Applications, KYC, Notifications
│   ├── HealthController.cs           # Database health-check diagnostic API
│   ├── HomeController.cs             # Public landing page, Security architecture
│   └── SupportController.cs          # Support Dashboard, Tickets, AI Assistant, History
├── Data/
│   ├── BankingDbContext.cs           # EF Core IdentityDbContext with custom entity DbSets
│   └── DbInitializer.cs              # Automatic DB schema creation & seed data
├── Models/
│   ├── ApplicationUser.cs            # IdentityUser extension with banking fields
│   ├── BankingProduct.cs             # Product definitions (Savings, CD, Checking, Loans)
│   ├── CustomerNotification.cs       # Customer activity & security notifications
│   ├── KycDocument.cs                # KYC records with S3 bucket key placeholders
│   ├── ProductApplication.cs         # Credit and product applications
│   ├── SupportTicket.cs              # Inquiries with priorities and status tracking
│   └── TicketAiInsight.cs            # AI intelligence entity (Summary, Sentiment, Next Best Action)
├── Services/
│   ├── BankingService.cs             # Product, application, and KYC domain logic
│   ├── IBankingService.cs
│   ├── SupportTicketService.cs       # Ticket retrieval, status updates, metrics
│   ├── ISupportTicketService.cs
│   ├── AiAssistantService.cs         # AI triage engine (placeholder for Amazon Bedrock)
│   └── IAiAssistantService.cs
├── ViewModels/
│   ├── AccountViewModels.cs          # RegisterViewModel, LoginViewModel
│   ├── CustomerViewModels.cs         # CustomerDashboard, Profile, Apply, Kyc
│   └── SupportViewModels.cs          # SupportDashboard, TicketDetail, AiAssistant
├── Views/
│   ├── Account/                      # Register, Login, AccessDenied
│   ├── Customer/                     # Dashboard, Profile, Products, Apply, Applications, Kyc, Notifications
│   ├── Home/                         # Index (Landing page), Security overview
│   ├── Shared/                       # _Layout, _CustomerSidebar, _SupportSidebar
│   └── Support/                      # Dashboard, Tickets, TicketDetail (AI Panel), AiAssistant, History
├── wwwroot/
│   ├── css/
│   │   ├── banking.css               # Modern banking design system tokens & AI cards
│   │   └── site.css
│   └── js/
│       └── banking.js                # AI copy response, toast alerts, credential helpers
├── appsettings.json                  # SQLite connection string & AWS options
├── Program.cs                        # Middleware pipeline, DI registration, seed trigger
└── WmBankingApp.csproj               # .NET 9 project file with EF Core packages
```

---

## 📄 Implemented Pages & Features

### 1. Customer Banking Portal (`/Customer`)
- **Registration (`/Account/Register`):** Full identity enrollment with password strength validation and terms agreement.
- **Login (`/Account/Login`):** Authenticates via ASP.NET Core Identity with lockout protection and quick reviewer fill helpers.
- **Customer Dashboard (`/Customer/Dashboard`):** Financial summary card, balance overview, quick transfer links, recent transactions widget, recent applications, KYC badge, unread alerts, and product recommendations.
- **Transfer Money (`/Customer/Transfer`):** Secure internal money transfer workflow with recipient validation, balance checks, self-transfer prevention, and real-time reciprocal credits.
- **Transactions History (`/Customer/Transactions`):** Complete statement ledger displaying Date, Reference, Description, Counterparty, Debit/Credit badge, Amount, and Balance After.
- **My Profile (`/Customer/Profile`):** Displays account identifiers (Customer ID, Account Number, Tier), contact details, and security controls.
- **Banking Products (`/Customer/Products`):** Interactive product catalog (High-Yield Savings, Checking, Fixed CD, Credit Cards, Commercial Loans).
- **Apply for Products (`/Customer/Apply?id={id}`):** Income, requested amount, employment, and purpose submission form.
- **My Applications (`/Customer/Applications`):** Status tracking table (Submitted, Under Review, Approved, Rejected).
- **KYC Documents (`/Customer/Kyc`):** Document upload interface with format verification; shows existing verified credentials and S3 staging keys.
- **Notifications (`/Customer/Notifications`):** Multi-channel inbox with unread badges, timestamps, and mark-as-read actions.

### 2. Support Agent Dashboard (`/Support`)
- **Dashboard (`/Support/Dashboard`):** Operational metrics (Total, Open, Critical/High counts, AI Confidence, Sentiment Average), SLA critical alerts, and live triage feed.
- **Customer Tickets (`/Support/Tickets`):** Filterable ticket table with priority tags, client tier badges, sentiment indicators, and quick action links.
- **Ticket Detail & AI Assistant Panel (`/Support/TicketDetail/{id}`):**
  - **Ticket Summary:** AI-condensed overview of the inquiry.
  - **Customer Sentiment:** Gauge showing emotional tone and score index (0–100).
  - **Suggested Response:** Pre-drafted response with one-click **"Copy to Clipboard"** functionality.
  - **Next Best Action:** Prescribed operational recommendation (e.g. wire trace, card lock, fee credit).
  - **Workflow Actions:** Status transition buttons (Mark In Progress, Mark Resolved).
- **AI Assistant Workbench (`/Support/AiAssistant`):** Interactive workbench to test AI triage scenarios on arbitrary inputs or pre-configured banking scenarios.
- **Ticket History (`/Support/History`):** Archive of resolved and closed tickets with compliance audit trails.

### 3. Diagnostics & Health Check
- **`/health`:** JSON diagnostic report showing database connectivity (`canConnect: true`), record counts, and AWS staging statuses.
- **`/health/ready`:** Standard ASP.NET Core EF Core SQLite health check endpoint.

---

## 🔒 Security Practices Enforced

1. **No Plain-Text Passwords:** Uses ASP.NET Core Identity's `PasswordHasher<T>` utilizing PBKDF2 with SHA-256/SHA-512 salted hashing.
2. **Zero Secrets in Code:** Configuration is abstracted into `appsettings.json` and Options classes.
3. **Server-Side Validation:** All forms use strongly-typed Data Annotations and validate `ModelState`.
4. **CSRF Protection:** State-changing endpoints are protected by `[ValidateAntiForgeryToken]` and SameSite=Strict cookies.
5. **Brute-Force Lockout:** Configured with 5 maximum failed access attempts and a 15-minute lockout window.
6. **Role Isolation:** Segmented roles (`Customer`, `SupportAgent`, `Administrator`) with authorization checks.

---

## 🔮 Remaining Implementation (Future Stages)

As instructed, external AWS cloud services are intentionally not integrated in this initial phase. The groundwork is prepared for subsequent stages:

1. **Amazon S3 Integration:** Implement `IS3StorageService` to upload KYC PDFs/images directly to S3 bucket `wm-banking-kyc-shreeyam` with presigned download URLs.
2. **Amazon Bedrock Integration:** Replace `AiAssistantService` placeholder simulation with the AWS Bedrock Runtime SDK calling Claude 3 Sonnet (`anthropic.claude-3-sonnet-20240229-v1:0`) for real-time prompt inference.
3. **Amazon SES Integration:** Implement `ISesEmailService` to dispatch automated emails for application status updates, security login alerts, and agent replies.
4. **Entity Relationships Deepening:** Add transaction ledgers, monthly statement generation, and internal audit log tables.
