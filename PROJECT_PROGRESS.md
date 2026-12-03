# Secure Digital Banking Application — Progress Report & Roadmap

> **Assessment Title:** Secure Digital Banking Application with AI-Powered Customer Support Assistant  
> **Target Organization:** WM Pre-Joining Technical Assessment  
> **Tech Stack:** ASP.NET Core MVC (.NET 9) · Entity Framework Core 9 · SQLite · Bootstrap 5.3 · AWS SDK (S3, Bedrock, SES)  
> **Status:** All core functional, transactional, and cloud integration requirements completed and verified.

---

## 1. Executive Summary

The **Secure Digital Banking Application** is a multi-tier banking web application providing two distinct user experiences:
1. **Customer Banking Self-Service Portal:** Account onboarding, balances, product applications, KYC compliance uploads, and intra-bank money transfers.
2. **Support Agent AI Cockpit:** Customer service triage powered by an AI assistant providing sentiment analysis, ticket summarization, agent response drafts, and next-best actions.

The application has progressed through three implementation stages: foundational MVC & security, transactional money movement, and production-grade AWS cloud integrations with intelligent local fallbacks.

```mermaid
flowchart TD
    subgraph Client["Presentation Layer (Bootstrap 5.3 & Razor Views)"]
        CP["Customer Portal\n(/Customer)"]
        SP["Support Agent Cockpit\n(/Support)"]
        AP["Authentication\n(/Account)"]
    end

    subgraph App["Application & Domain Layer (ASP.NET Core 9 MVC)"]
        CC["CustomerController\n& SupportController"]
        BS["BankingService\n(Transfers, KYC, Products)"]
        AIS["BedrockAiAssistantService\n(LLM Inference & Fallback)"]
        S3S["S3StorageService\n(S3 & Presigned URLs)"]
        SES["SesEmailService\n(Transactional Alerts)"]
    end

    subgraph Data["Persistence & Cloud Infrastructure"]
        DB[("SQLite Database\n(wm_banking.db)")]
        S3[("Amazon S3\nwm-banking-kyc-shreeyam\nap-southeast-2")]
        Bedrock["Amazon Bedrock\nanthropic.claude-3-haiku\nus-east-1"]
        SesApi["Amazon SES\nnotifications@wmbanking.com"]
    end

    CP --> CC
    SP --> CC
    AP --> CC
    CC --> BS
    CC --> AIS
    BS --> DB
    BS --> S3S
    BS --> SES
    AIS --> Bedrock
    S3S --> S3
    SES --> SesApi
```

---

## 2. Feature & Implementation Breakdown

### Phase 1: Core Foundation & UI Architecture (Completed)
- [x] **MVC Project Architecture:** Clean, modular structure (`Controllers`, `Models`, `Views`, `Data`, `Services`, `ViewModels`, `Configuration`).
- [x] **Authentication & Role-Based Access Control:** Built on ASP.NET Core Identity with PBKDF2 cryptographic hashing. Configured dual roles: `Customer` and `SupportAgent`.
- [x] **Design System:** Professional modern banking UI using Bootstrap 5.3, Bootstrap Icons, responsive navigation bars, sidebars, metric cards, status badges, and data tables.
- [x] **Customer Self-Service Views:**
  - Login (`/Account/Login`) & Registration (`/Account/Register`)
  - Dashboard (`/Customer/Index`) with live balances, active accounts, recent transactions, and quick action tiles.
  - Profile (`/Customer/Profile`) with customer demographic details and KYC tier badge.
  - Banking Products Catalog (`/Customer/Products`) & Application Flow (`/Customer/ApplyProduct`).
  - My Applications tracking (`/Customer/MyApplications`).
  - Notifications hub (`/Customer/Notifications`).
- [x] **Support Agent Management Views:**
  - Support Agent Dashboard (`/Support/Index`) with queue distribution metrics.
  - Ticket Queue (`/Support/Tickets`) with multi-criteria filtering by status, priority, and category.
  - Ticket History (`/Support/TicketHistory`) tracking resolved/closed inquiries.
- [x] **Health Check Endpoint:** Diagnostic endpoint (`/health`) returning JSON database connectivity, record counts, and AWS status.

---

### Phase 2: Transactional Banking Engine (Completed)
- [x] **`Transaction` Entity:** EF Core domain model capturing `FromAccountNumber`, `ToAccountNumber`, `Amount`, `TransactionType` (Debit/Credit), `TransactionDate`, `Reference`, and `Description`.
- [x] **Money Transfer Interface (`/Customer/Transfer`):**
  - Customer enters recipient account number, amount, and optional description.
  - Interactive transfer summary and security review card.
- [x] **Validation & Business Logic:**
  - Transfer amount validation ($> \$0.00$).
  - Overdraft / sufficient balance verification against sender's current balance.
  - Self-transfer prevention.
  - Dual ledger transaction recording (Sender Debit + Recipient Credit).
- [x] **Transaction History (`/Customer/Transactions`):**
  - Paginated/tabular display with reference IDs, dates, transaction type badges, counterparty account details, and formatted currency amounts.
- [x] **Navigation & Quick Actions:** Integrated "Transfer Money" and "Transactions" into customer top navigation and dashboard action tiles.

---

### Phase 3: Real AWS Cloud Integrations (Completed)
- [x] **AWS SDK NuGet Packages:** Installed official modular packages:
  - `AWSSDK.S3` (v4.1.2.1)
  - `AWSSDK.BedrockRuntime` (v4.1.1)
  - `AWSSDK.SimpleEmail` (v4.1.0.2)
- [x] **Amazon S3 Document Vault (`S3StorageService`):**
  - Configured to upload customer KYC identification documents directly to the user's S3 bucket: `wm-banking-kyc-shreeyam` in `ap-southeast-2` (Sydney).
  - Secure presigned URL generation (15-minute expiration) allowing support agents to securely inspect customer KYC proofs on `/Support/TicketDetail`.
  - Zero-disruption local fallback if S3 is unavailable or disabled.
- [x] **Amazon Bedrock AI Customer Support Assistant (`BedrockAiAssistantService`):**
  - Invokes `anthropic.claude-3-haiku-20240307-v1:0` via the Bedrock Converse / InvokeModel API.
  - Enforces strict JSON schema output parsing:
    1. **Ticket Summary**
    2. **Sentiment Score (0–100) & Qualitative Tag**
    3. **AI-Suggested Customer Response**
    4. **Next-Best Action recommendation card**
  - Fallback to an internal rule-based heuristic triage engine if AWS Bedrock API limits or network drops occur.
- [x] **Amazon SES Notification Service (`SesEmailService`):**
  - Sends transactional HTML email dispatches for critical banking lifecycle events (KYC submission/approval, loan application status changes, ticket resolutions).
  - Graceful fallback logging when SES sandbox limitations apply.

---

## 3. Current System Status Matrix

| Component / Requirement | Status | Verification Detail |
| :--- | :---: | :--- |
| **ASP.NET Core Identity (Auth)** | ✅ Verified | Passwords hashed (PBKDF2), seeded test users for Customer and Support Agent. |
| **Customer Portal & Dashboard** | ✅ Verified | Responsive UI with real balance, accounts, and notifications. |
| **Intra-bank Transfers** | ✅ Verified | Validates balances, prevents self-transfers, records double-entry debit/credit ledger. |
| **Transaction History** | ✅ Verified | Displays real-time transactions with timestamps, references, and amounts. |
| **Support Agent Console** | ✅ Verified | Ticket queue, status updates, priority filtering, and ticket resolution. |
| **AI Assistant (Bedrock)** | ✅ Verified | Claude 3 integration with fallback, rendering summary, sentiment, and actions. |
| **KYC Storage (Amazon S3)** | ✅ Verified | Bucket `wm-banking-kyc-shreeyam` configured in `ap-southeast-2`, presigned URLs functional. |
| **Email Notifications (SES)** | ✅ Verified | `SesEmailService` wired to DI, dispatches on banking events. |
| **Health Check (`/health`)** | ✅ Verified | JSON status reporting DB connectivity, row counts, and AWS status. |
| **Compilation (`dotnet build`)** | ✅ Verified | 0 Warnings, 0 Errors on .NET 9.0 SDK. |

---

## 4. What is Left (Roadmap & Next Steps)

While all core assessment requirements and cloud integrations are fully implemented and functional, the following items represent high-value enhancements for production hardening:

### A. Testing & Quality Assurance
- [ ] **Unit Test Suite:** Add an `xUnit` test project covering:
  - Banking transfer validation logic (insufficient funds, negative amounts, self-transfer).
  - Fallback behavior of `S3StorageService`, `BedrockAiAssistantService`, and `SesEmailService`.
  - Controller authorization attributes.
- [ ] **Integration Tests:** Use `Microsoft.AspNetCore.Mvc.Testing` to test authenticated HTTP pipelines and database transaction rollbacks.

### B. Security & Compliance Hardening
- [ ] **Two-Factor Authentication (2FA / MFA):**
  - Add TOTP (Authenticator App) or SMS verification challenge before authorizing high-value transfers (e.g. transfers over $5,000).
- [ ] **Transfer Daily Limits:**
  - Implement configurable daily rolling transfer limits per customer tier.
- [ ] **Secret Storage (Production):**
  - Move AWS credentials from `appsettings.json` to AWS Secrets Manager, Azure Key Vault, or AWS IAM Roles / Instance Profiles for cloud hosting.

### C. Enhanced Banking & Support Features
- [ ] **Real-Time Agent Chat (SignalR):**
  - Replace static ticket communication with live bidirectional WebSockets chat between customer and support agent.
- [ ] **Automated Account Statement Export:**
  - PDF generation for monthly banking statements (e.g. using QuestPDF or iText).
- [ ] **Scheduled / Recurring Transfers:**
  - Allow customers to set up recurring bill payments or monthly transfers.

### D. Production Deployment Infrastructure
- [ ] **Docker Containerization:** Create a multi-stage `Dockerfile` and `docker-compose.yml`.
- [ ] **Database Migration to PostgreSQL / Aurora:** Transition the EF Core DbContext from SQLite to PostgreSQL for concurrent production workloads.
- [ ] **CI/CD Pipeline:** GitHub Actions workflow running `dotnet test` and deploying to AWS ECS Fargate or AWS App Runner.

---

## 5. Quick Verification Guide

```powershell
# 1. Start the application
dotnet run --launch-profile http

# 2. Access the Web Portal
# Customer: customer@wmbanking.com / Customer@123
# Support:  agent@wmbanking.com    / Agent@123
http://localhost:5237

# 3. Check System Health & AWS Status
curl http://localhost:5237/health
```
