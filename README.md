# Entity Security Matrix & Dataverse Studio for XrmToolBox

[![XrmToolBox Plugin](https://img.shields.io/badge/XrmToolBox-Plugin-blue.svg)](https://www.xrmtoolbox.com)
[![NuGet](https://img.shields.io/nuget/v/EntitySecurityMatrixStudio.svg)](https://www.nuget.org/packages/EntitySecurityMatrixStudio)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![GitHub Sponsors](https://img.shields.io/badge/Sponsor-%E2%9D%A4-pink.svg)](https://github.com/sponsors/apoorvgupta1709)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-Connect-0A66C2.svg)](https://www.linkedin.com/in/apoorv-gupta-298825185/)

**Entity Security Matrix & Dataverse Studio** is an enterprise-grade XrmToolBox plugin designed for Dynamics 365 and Microsoft Dataverse system architects, administrators, and security auditors. It provides an intuitive, high-performance security matrix to inspect, edit, compare, and audit entity privileges with interactive in-grid editing and multi-perspective views.

---

## 🌟 The Problem Statement

Managing Microsoft Dataverse security roles and entity privileges in the native Power Platform admin center or legacy web client is cumbersome and error-prone:
- **Painful Privilege Exploration**: Viewing all 8 CRUD privileges (`Create`, `Read`, `Write`, `Delete`, `Append`, `AppendTo`, `Assign`, `Share`) across dozens of security roles requires clicking through tab after tab in slow dialogs.
- **No In-Grid Privilege Editing**: Making targeted privilege updates across multiple roles or tables requires tedious dialog clicking and repetitive saving.
- **Invisible User Effective Access**: When a user belongs to multiple direct security roles, Microsoft Entra ID group teams, and owner teams, diagnosing *why* a user has or lacks a specific privilege is a black box.
- **Zero Role-to-Role Difference Comparison**: Comparing differences between two roles (e.g., standard vs. customized, or Dev vs. Prod) requires manual screenshot comparisons.
- **Over-Privileged Security Risks**: Identifying unauthorized Organization-level delete or share permissions on sensitive business entities is virtually impossible without running complex SQL/FetchXML scripts.

---

## 🚀 Key Features

### 1. In-Grid Interactive Privilege Editing
- **Interactive Depth Cycling**: Click any privilege cell to instantly cycle through Dataverse privilege depths:
  - `None (○)` ➔ `User (¼)` ➔ `Business Unit (½)` ➔ `Parent-Child Business Unit (¾)` ➔ `Organization (●)`
- **Dirty Tracking & Highlighting**: Modified cells are highlighted in real-time with an amber indicator border.
- **Live Counter**: Unsaved edit counter updates live in the KPI header.
- **Transactional Batch Saving**: Save all modified privileges in an optimized batch using native `AddPrivilegesRoleRequest` and `RemovePrivilegeRoleRequest`.

### 2. Multi-Perspective Security Matrix
- **Table Matrix View (Entity-Centric)**:
  - Select any Dataverse entity (searchable with AutoComplete).
  - Displays all Security Roles and their 8 CRUD privilege depths side-by-side in a crisp grid.
- **Role Matrix View (Role-Centric)**:
  - Select any Security Role.
  - Displays all Dataverse Tables and their assigned CRUD privilege depths.
- **User / Team Effective Access Mode**:
  - Select any User or Team.
  - Automatically aggregates cumulative permissions granted via direct roles, parent business unit roles, and team memberships.
  - Provides provenance breakdown showing exactly which security role granted the highest privilege depth.

### 3. Role-to-Role Comparator Diff
- Select **Role A** and **Role B** to view a live, color-coded delta comparison.
- Highlights privilege discrepancies:
  - **Identical**: Green/normal indicators.
  - **Mismatches**: High-contrast indicator displaying both Role A and Role B depths.
- Filter by "Differences Only" to instantly pinpoint configuration drift.

### 4. Automated Security Risk Auditor
- 1-Click scanner that audits security roles for dangerous over-privileged assignments.
- Flags non-admin roles granting **Organization-level Delete** or **Share** on sensitive tables (Account, Contact, Lead, Opportunity, Invoice, Order, Quote, System User, etc.).
- Categorizes findings by severity (`High`, `Medium`) with remediation advice.

### 5. Compliance & Audit Exports
- **CSV Export**: Export the entire matrix or comparison view with one click.
- **Executive HTML Audit Report**: Generate a polished, standalone HTML security report with charts, KPI summary cards, and risk tables ready for compliance reviews (SOC2, ISO 27001).

---

## 🛠️ Architecture & Technical Details

- **Target Framework**: .NET Framework 4.8 (`net48`)
- **Host Application**: XrmToolBox (v1.2023.10.67+)
- **SDK & Assemblies**:
  - `Microsoft.CrmSdk.CoreAssemblies` (v9.0.2.56)
  - `Microsoft.CrmSdk.Workflow` (v9.0.2.56)
  - `XrmToolBoxPackage` (v1.2023.10.67)
- **High-Performance GDI+ Vector Rendering**: Custom-drawn privilege pie and circle symbols matching official Power Platform visual cues with crisp anti-aliasing.
- **Asynchronous Dataverse Queries**: All metadata retrieval and role updates execute through `WorkAsync` to guarantee zero UI thread blocking.

---

## 📦 Installation

### Option 1: Via XrmToolBox Tool Library (Recommended)
1. Open **XrmToolBox**.
2. Go to **Configuration** ➔ **Tool Library**.
3. Search for **Entity Security Matrix & Dataverse Studio**.
4. Click **Install**.

### Option 2: Via NuGet Package
Install directly via the NuGet package manager or CLI:
```bash
Install-Package EntitySecurityMatrixStudio
```

### Option 3: Manual Deployment
1. Download the latest `EntitySecurityMatrixStudio.dll` and `EntitySecurityMatrixStudio.pdb` from the [Releases](https://github.com/apoorvgupta1709/EntitySecurityMatrixStudio/releases) page.
2. Copy the files into your local XrmToolBox `Plugins` folder:
   - `%APPDATA%\MscrmTools\XrmToolBox\Plugins\`
   - or `<XrmToolBox_Directory>\Plugins\`
3. Restart XrmToolBox.

---

## 💡 Quick Start Guide

1. **Connect**: Launch XrmToolBox and connect to your target Dataverse / Dynamics 365 environment.
2. **Open Plugin**: Search for **Entity Security Matrix & Dataverse Studio** and click to open.
3. **Choose Perspective**:
   - Pick **Entity View**, **Role View**, **User / Team Effective Access**, or **Role-to-Role Comparator**.
4. **Inspect & Edit**:
   - Click on any privilege circle to increment its depth.
   - Click **💾 Save Privilege Changes** on the top toolbar to commit changes to Dataverse.
5. **Audit Risks**:
   - Switch to the **Security Risk Audit** tab and click **Run Security Audit** to flag over-privileged roles.
6. **Export**:
   - Use the **Export** menu to save a full CSV or generate an **Executive HTML Audit Report**.

---

## 🤝 Contributing & Support

- **Bug Reports & Feature Requests**: Please submit issues on the [GitHub Issues](https://github.com/apoorvgupta1709/EntitySecurityMatrixStudio/issues) page.
- **Sponsor & Pro Features**: If this plugin saves you time, please consider [sponsoring the project](https://github.com/sponsors/apoorvgupta1709) to support ongoing maintenance and new features!
- **Connect on LinkedIn**: Connect with [Apoorv Gupta on LinkedIn](https://www.linkedin.com/in/apoorv-gupta-298825185/).

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

Developed with ❤️ by **Apoorv Gupta**.
