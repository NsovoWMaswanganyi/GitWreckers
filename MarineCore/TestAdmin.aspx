<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="TestAdmin.aspx.cs" Inherits="MarineCore.TestAdmin" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Test
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    ~Header~
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    Links, Menu and shi
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    Skip to content
NsovoWMaswanganyi
GitWreckers
Repository navigation
Code
Issues
Pull requests
Actions
Projects
Security and quality
Insights
Settings
Files
Go to file
t
T
Code
Database
Documentation
Images
Individuals' folders
MarineCore
Assets
Content
Docs
MasterPages
Pages
Properties
Scripts
packages
.gitignore
Default.aspx
Default.aspx.cs
Default.aspx.designer.cs
MarineCore.csproj
MarineCore.slnx
README.md
Web.Debug.config
Web.Release.config
Web.config
packages.config
Models
Questions & Meeting Notes
README.md
GitWreckers
/MarineCore/
 
 
 
Name	Last commit message	Last commit date
..
Assets
 
 
Content
 
 
Docs
 
 
MasterPages
 
 
Pages/Authentication
 
 
Properties
 
 
Scripts
 
 
packages
 
 
.gitignore
 
 
Default.aspx
 
 
Default.aspx.cs
 
 
Default.aspx.designer.cs
 
 
MarineCore.csproj
 
 
MarineCore.slnx
 
 
README.md
 
 
Web.Debug.config
 
 
Web.Release.config
 
 
Web.config
 
 
packages.config
 
 
README.md
Proposed File Structure
MarineCore/
│
├── Assets/
│   ├── CSS/                         # custom CSS files; I suggest we have separate CSS files for different sections of the site to keep things organized (CSS can cause headaches if not managed properly).
│   │   ├── site.css
│   │   ├── admin.css
│   │   ├── login.css
│   │   └── customer.css
│   │
│   └── Images/                      # Images, logos, uploaded assets
│       ├── logo.png
│       └── ...
│
├── Content/                         # Third-party CSS (Bootstrap)
│   ├── bootstrap.min.css
│   └── bootstrap.min.css.map
│
├── Scripts/                         # Third-party JS libraries
│   ├── bootstrap.bundle.min.js
│   ├── bootstrap.bundle.min.js.map
│   ├── jquery.min.js
│   └── jquery.min.map
│
├── Database/
│   ├── Schema/
│   │   └── 001_create_tables.sql    # This is what we currently have. 
│   │
│   ├── Migrations/
│   │   ├── 001_update_table.sql     # Future DB changes go here, the Schema folder is for the initial setup only.
│   │   └── ...
│   │
│   ├── Seed/
│   │   ├── 001_seed_data.sql        # Fake data for testing.
│   │   └── ...
│   │
│   └── README.md
│
├── Docs/                            # I was hoping that we could keep all project documentation here, like setup instructions, design decisions, meeting notes, etc.
│   ├── Setup.md
│   ├── Database.md
│   ├── Decisions.md
│   ├── GitWorkflow.md
│   └── MeetingNotes.md
│
├── MasterPages/
│   ├── Customer.Master
│   ├── Customer.Master.cs
│   ├── Customer.Master.designer.cs
│   │
│   ├── Admin.Master
│   ├── Admin.Master.cs
│   └── Admin.Master.designer.cs
│
├── Pages/
│   ├── Authentication/
│   │   ├── Login.aspx
│   │   └── Register.aspx
│   │
│   ├── Customer/
│   │   ├── Dashboard.aspx
│   │   ├── MyEngines.aspx
│   │   ├── Invoices.aspx
│   │   └── Payments.aspx
│   │
│   └── Admin/
│       ├── Dashboard.aspx
│       ├── ManageCustomers.aspx
│       ├── ManageServices.aspx
│       ├── ManageInvoices.aspx
│       └── ManageParts.aspx
│
├── packages/                        # NuGet packages (auto-managed); This is where VS automatically put the Bootstrap and jQuery packages when I added them via NuGet.
├── Default.aspx					 # Keeping this as our landing page for now, we can change it to redirect to the appropriate page later.
├── Web.config
├── README.md
├── .gitignore						 # Standard .gitignore for ASP.NET projects, to avoid committing build artifacts, user-specific files, etc.
└── MarineCore.sln
1. System Overview
1.1 Problem Description
Mr. Naas Marais is a retired outboard mechanic from St. Francis Bay who owns a business called The Seagull Clinic & Sanctuary, where he repairs and services vintage British Seagull Engines.

Currently, Mr. Marais uses a paper-based system to track customers and service requests. This system is inefficient and risky because:

No automated backups (loss of papers = loss of crucial business data).
Sharing documents is slow (requires physical transport).
Paper is vulnerable to fire, flood, humidity, and pests.
No way to track who accessed or changed documents.
Proposed Solution
To overcome these limitations, an Outboard Workshop Management System (MarineCore) will be developed. Its objectives:

Digitize and automate key business processes.
Efficiently track customers, engines, parts, and service requests.
Provide a customer self-service portal for real-time visibility into service progress and invoices.
Key Features
Customer and engine registration
Service request management
Parts and materials tracking
Automated invoicing and notifications
Customer self-service portal
Online booking requests
Centralized searchable data
Outcome: Improved efficiency, better visibility of outstanding work and payments, and enhanced customer experience for the British Seagull community.

1.2 Business Rules / Assumptions
Mr. Marais manages all customer information.
An engine can be registered by Mr. Marais or a customer.
Only Mr. Marais can create a new service request.
One customer can have zero or many engines; one engine belongs to only one customer.
One engine can have one or many services; one service belongs to only one engine.
One service can have one or many parts/materials; parts can be reused across services.
One service has only one invoice.
One booking request can be made by one or many customers; one customer can only have one booking request.
Viewing details pre-populates information.
Every part viewed is associated with a picture.
Customers can self-register and register their engines.
Usernames = customer email addresses.
Owner registration triggers a registration confirmation.
Registered customers can submit booking requests.
VAT percentage is fixed.
Customers can receive multiple notifications; each notification belongs to one customer.
Payment reminders sent if invoice unpaid/partially paid after 30 days.
Services can have multiple service notes.
Parts management includes adding, updating, deleting, and changing quantities.
1.3 System Constraints
Payments are simulated.
System operates only on desktop computers.
Current administrator = Mr. Marais.
System supports only two user roles: Administrator and Customer.
Customers cannot make changes to the portal.
Access limited to administrators and registered customers.
Only Mr. Marais can enable/disable portal access.
Only the admin can review booking requests (accept/decline with reason).
Customer self-service portal accessible only to registered/approved customers.
Customers cannot change or update their profile on the portal.
Footer
© 2026 GitHub, Inc.
Footer navigation
Terms
Privacy
Security
Status
Community
Docs
Contact
Manage cookies
Do not share my personal information

</asp:Content>
