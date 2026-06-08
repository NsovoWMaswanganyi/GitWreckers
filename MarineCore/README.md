

## Proposed File Structure

```plaintext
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
```
