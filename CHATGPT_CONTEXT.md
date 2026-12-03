# Project Context for AI Assistant (ChatGPT)

> **Instructions for User:** Copy and paste the contents of this file into ChatGPT to provide complete context about this project, its current status, architecture, and constraints.

---

## 1. Project Background & Objective

- **Project Title:** Secure Digital Banking Application with AI-Powered Customer Support Assistant
- **Context:** Pre-joining technical assessment for **WM**
- **Objective:** Build a secure, professional, responsive digital banking web application with two core modules:
  1. **Customer Banking Portal**
  2. **AI-Powered Support Agent Dashboard**

---

## 2. Technology Stack & Constraints

- **Framework:** ASP.NET Core MVC (.NET 9.0, C# 13)
- **ORM / Database:** Entity Framework Core 9.0.2 with **SQLite** (`wm_banking.db`)
- **Authentication & Security:** ASP.NET Core Identity 9.0.2 with PBKDF2 (SHA-256/512) salted password hashing, CSRF antiforgery tokens, cookie authentication with `SameSite=Strict`, brute force lockout (5 attempts, 15 min).
- **Frontend:** Razor Views, HTML5, Bootstrap 5.3.3, Bootstrap Icons 1.11.3, custom CSS design system (`wwwroot/css/banking.css`), vanilla JavaScript (`wwwroot/js/banking.js`).
- **Diagnostics:** ASP.NET Core Health Checks mapped to `/health` and `/health/ready`.
- **AWS Integration Status (Phase 3 Completed):**
  - **Amazon S3 (`AWSSDK.S3`):** Active physical file upload in `/Customer/Kyc` and 15-minute presigned authorization URL generation in `/Support/TicketDetail` with local storage fallback.
  - **Amazon Bedrock (`AWSSDK.BedrockRuntime`):** Active generative AI support triage invoking Claude 3 (`anthropic.claude-3-haiku-20240307-v1:0` / Sonnet) returning structured JSON with deterministic fallback.
  - **Amazon SES (`AWSSDK.SimpleEmail`):** Active transactional email notification service with logging fallback.
- **Architectural Principle:** Keep it simple, clean, and understandable. Avoid unnecessary abstractions, repository wrappers, or complex microservice patterns.

---

## 3. How to Run & Test the Application

```powershell
# In d:\WM_BANKING_PROJECT
dotnet restore
dotnet build
dotnet run --launch-profile http
```

- **App URL:** `http://localhost:5237`
- **Health Diagnostic Endpoint:** `http://localhost:5237/health`
- **EF Core Ready Endpoint:** `http://localhost:5237/health/ready`

### Pre-Seeded Test Credentials
The database seeds automatically on application startup with real ASP.NET Core Identity users:

1. **Customer Account:**
   - Email: `alex.morgan@wmbanking.com`
   - Password: `SecureBanking@2026!`
   - Role: `Customer`
   - Customer ID: `WM-CUST-90210`
   - Account Number: `4820-9182-7364`
   - Tier: `Platinum Wealth` (Balance: $42,850.75)

2. **Support Agent Account:**
   - Email: `agent.sarah@wmbanking.com`
   - Password: `AgentSecure@2026!`
   - Role: `SupportAgent`
   - Agent ID: `WM-AGENT-004`
   - Designation: Senior Triage Lead

*(One-click demo login buttons are also available on the Home and Login pages for instant testing).*

---

## 4. Current Implementation Status

### A. Customer Banking Portal (`/Customer`) — Fully Implemented UI & Flows
1. **Registration (`/Account/Register`):** User registration with password complexity validation and terms confirmation.
2. **Login (`/Account/Login`):** Real Identity login with lockout handling and quick-fill helper for reviewer demo accounts.
3. **Customer Dashboard (`/Customer/Dashboard`):** Financial overview cards (Liquid Balance, Active Applications, KYC status, Unread Notifications), recent transactions ledger, recent applications list, and product recommendations.
4. **Transfer Money (`/Customer/Transfer`):** Secure funds transfer form validating amount > $0, balance sufficiency, self-transfer prevention, recipient lookup, reciprocal credit, and notifications.
5. **Transactions History (`/Customer/Transactions`):** Real-time statement displaying Date, Reference, Description, Counterparty, Debit/Credit tag, Amount, and Post-Transaction Balance.
6. **Customer Profile (`/Customer/Profile`):** Displays account identifiers (Customer ID, Account Number, Tier), contact details, and editable personal information.
7. **Banking Products Catalog (`/Customer/Products`):** Interactive showcase of 5 banking products (High-Yield Savings, Wealth Premier Checking, 12-Month CD, WM Apex Infinite Card, Commercial Growth Loan).
8. **Product Application (`/Customer/Apply?id={id}`):** Credit / product application submission form (requested amount, income, employment, purpose).
9. **My Applications (`/Customer/Applications`):** Status tracking table for submitted applications (Approved, Under Review, Pending KYC).
10. **KYC Documents (`/Customer/Kyc`):** Document verification upload form and table showing existing uploaded IDs with S3 staging keys.
11. **Notifications (`/Customer/Notifications`):** Multi-channel inbox with unread badges, timestamps, and mark-as-read action.

### B. Support Agent Module (`/Support`) — Fully Implemented UI & AI Triage
1. **Agent Dashboard (`/Support/Dashboard`):** Operational metrics (Total Tickets, Open/Queued, Critical/High count, AI Confidence, Sentiment Average), SLA critical alerts, and live incoming triage feed.
2. **Customer Tickets (`/Support/Tickets`):** Ticket management list with priority tags, client tier badges, sentiment indicators, and status filtering (All, Open, In Progress, Resolved).
3. **Ticket Detail & AI Assistant Panel (`/Support/TicketDetail/{id}`):**
   - **Ticket Summary:** AI-generated condensation of the customer problem.
   - **Customer Sentiment:** Sentiment type (Urgent, Frustrated, Neutral, Positive) with 0–100 numerical gauge.
   - **Suggested Response:** AI-drafted response with functional one-click **"Copy to Clipboard"** button and editable response box.
   - **Next Best Action:** Prescribed operational recommendation card.
   - **Workflow Controls:** Status transition buttons (Mark In Progress, Mark Resolved).
4. **AI Assistant Workbench (`/Support/AiAssistant`):** Interactive playground to test AI triage against custom inquiries or preset banking scenarios.
5. **Ticket History (`/Support/History`):** Archive of resolved and closed tickets with compliance audit trails.

### C. Shared & Diagnostics
1. **Landing Page (`/Home/Index`):** Public bank showcase with hero banner, architecture highlights, product previews, and demo shortcuts.
2. **Security Page (`/Home/Security`):** Transparent security overview verifying PBKDF2 hashing, CSRF tokens, server-side validation, and lack of plain-text secrets.
3. **Health Check (`/Health`):** JSON endpoint returning database connection status, table record counts, and AWS staging status.

---

## 5. Codebase Structure & File Inventory

```
D:\WM_BANKING_PROJECT\
├── Configuration\
│   └── AwsIntegrationOptions.cs      # Options classes for S3, Bedrock, and SES
├── Controllers\
│   ├── AccountController.cs          # Register, Login, Logout, QuickDemoLogin
│   ├── CustomerController.cs         # Dashboard, Profile, Products, Apply, Applications, Kyc, Notifications
│   ├── HealthController.cs           # Database health-check diagnostic API
│   ├── HomeController.cs             # Index (landing), Security, Privacy
│   └── SupportController.cs          # Dashboard, Tickets, TicketDetail, AiAssistant, History, UpdateStatus
├── Data\
│   ├── BankingDbContext.cs           # EF Core DbContext extending IdentityDbContext<ApplicationUser>
│   └── DbInitializer.cs              # DB creation, Identity roles, demo accounts, products, tickets seed
├── Models\
│   ├── ApplicationUser.cs            # Custom IdentityUser (FullName, CustomerId, AccountNumber, Tier, Balance)
│   ├── BankingProduct.cs             # Banking products model (InterestRate, MinDeposit, MaxLimit, Features)
│   ├── CustomerNotification.cs       # Notification entity (Title, Message, Type, IsRead, ActionUrl)
│   ├── KycDocument.cs                # KYC document metadata with S3 key placeholders
│   ├── ProductApplication.cs         # Product / loan applications (Status, RequestedAmount, Income)
│   ├── SupportTicket.cs              # Ticket entity (Category, Priority, Status, AssignedAgent)
│   └── TicketAiInsight.cs            # AI insight model (Summary, Sentiment, SuggestedResponse, NextBestAction)
├── Services\
│   ├── IBankingService.cs & BankingService.cs             # Business logic for products, apps, KYC, notifications
│   ├── ISupportTicketService.cs & SupportTicketService.cs # Ticket query, status update, metric calculations
│   └── IAiAssistantService.cs & AiAssistantService.cs     # AI triage logic (simulating Bedrock / Claude 3)
├── ViewModels\
│   ├── AccountViewModels.cs          # RegisterViewModel, LoginViewModel
│   ├── CustomerViewModels.cs         # CustomerDashboardViewModel, Profile, ApplyProduct, KycUpload
│   └── SupportViewModels.cs          # SupportDashboardViewModel, TicketDetailViewModel, AiPlayground
├── Views\
│   ├── Account\ (Register.cshtml, Login.cshtml, AccessDenied.cshtml)
│   ├── Customer\ (Dashboard.cshtml, Profile.cshtml, Products.cshtml, Apply.cshtml, Applications.cshtml, Kyc.cshtml, Notifications.cshtml)
│   ├── Home\ (Index.cshtml, Security.cshtml)
│   ├── Shared\ (_Layout.cshtml, _CustomerSidebar.cshtml, _SupportSidebar.cshtml, _ValidationScriptsPartial.cshtml)
│   └── Support\ (Dashboard.cshtml, Tickets.cshtml, TicketDetail.cshtml, AiAssistant.cshtml, History.cshtml)
├── wwwroot\
│   ├── css\banking.css               # Design system: Navy (#0A2540), Emerald (#059669), AI purple (#6366F1)
│   └── js\banking.js                 # Copy suggested response, toast auto-dismiss, demo credentials fill
├── appsettings.json                  # SQLite connection string & AWS options (Enabled: false)
├── Program.cs                        # WebApplication pipeline, Identity config, DI, HealthChecks, Seeding
└── WmBankingApp.csproj               # .NET 9 project referencing EF Core Sqlite 9.0.2
```

---

## 6. What Remains to Be Done (Next Steps)

When working on subsequent tasks with ChatGPT, these are the planned next phases:

1. **Phase 2: Core Banking Transactions (If requested):**
   - Money transfers between accounts (checking to savings, or external beneficiary).
   - Transaction ledger entity (`Transaction` with Debit/Credit, Timestamp, Reference, Amount).
   - Downloadable account statements.
2. **Phase 3: Real AWS Cloud Integrations (When instructed to proceed):**
   - **Amazon S3:** Install `AWSSDK.S3`, implement `S3StorageService`, upload physical KYC files to S3 bucket `wm-banking-kyc-shreeyam` (ap-southeast-2), and generate presigned URLs.
   - **Amazon Bedrock:** Install `AWSSDK.BedrockRuntime`, replace simulated `AiAssistantService` with real Claude 3 Sonnet API calls using Bedrock JSON payload conventions.
   - **Amazon SES:** Install `AWSSDK.SimpleEmail`, implement email dispatch for KYC verification notices, application decisions, and ticket resolution alerts.
3. **Phase 4: Unit & Integration Testing:**
   - XUnit / Moq tests for `BankingService`, `SupportTicketService`, and `AiAssistantService`.
   - WebApplicationFactory integration tests for controllers.

---

## 7. Sample Prompt You Can Give to ChatGPT

> *"I am continuing work on my WM pre-joining assessment project: a Secure Digital Banking Application with an AI-Powered Customer Support Assistant in ASP.NET Core MVC (.NET 9), EF Core 9, and SQLite. I have provided the project context file `CHATGPT_CONTEXT.md`. Please review the current state and help me with: [INSERT YOUR NEXT TASK HERE, e.g., 'implementing funds transfer functionality' or 'integrating Amazon S3 for KYC uploads']." *
