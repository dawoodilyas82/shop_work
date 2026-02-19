# CLAUDE.md — Inventory Management System

This file provides guidance for AI assistants (Claude and others) working in this codebase.

---

## Project Overview

This is a **Windows Desktop Application** (WinForms) built with **C# / .NET Framework 4.5.2**. It is a simple inventory management system for a shop, with direct MySQL database integration and no web or API layer.

---

## Repository Layout

```
shop_work/
└── Inventory_Management_System/
    ├── Inventory_Management_System.sln              # Visual Studio solution file
    ├── Inventory Management System/                 # Main application project
    │   ├── App.config                               # Connection string config
    │   ├── Program.cs                               # Entry point → welcome_form
    │   ├── Views/                                   # WinForms UI forms
    │   │   ├── welcome_form.cs / .Designer.cs       # Login screen
    │   │   ├── Dashboard_form.cs / .Designer.cs     # Main inventory view
    │   │   ├── New_item_form.cs / .Designer.cs      # Add new item
    │   │   ├── update_item.cs / .Designer.cs        # Update/adjust item quantities
    │   │   └── Delete_form.cs / .Designer.cs        # Delete an item
    │   ├── Model/
    │   │   └── InventoryModel.cs                    # All SQL query methods (static)
    │   ├── Utilities/
    │   │   ├── DatabaseUtil.cs                      # DB connection + query execution
    │   │   ├── GeneralUtils.cs                      # Form navigation helpers
    │   │   ├── Constants.cs                         # DB column name constants
    │   │   └── DisplayLabelConstants.cs             # UI label/column header constants
    │   ├── Properties/
    │   │   └── AssemblyInfo.cs                      # Version and assembly metadata
    │   └── Resources/                               # Embedded images and icons
    └── DAL_inventory/                               # Legacy project — NOT in use
        └── Class1.cs                                # Old OleDb/Access code (ignore)
```

---

## Technology Stack

| Component        | Technology                        |
|------------------|-----------------------------------|
| Language         | C# 6 (.NET Framework 4.5.2)       |
| UI Framework     | Windows Forms (WinForms)          |
| Database         | MySQL 8.0.23                      |
| DB Connector     | MySql.Data NuGet package v8.0.23  |
| Build System     | MSBuild (Visual Studio solution)  |
| Target IDE       | Visual Studio 2015+               |

---

## Architecture

Data flows in one direction through three layers:

```
UI Form (Views/)
    └── InventoryModel (Model/) — static data access methods
            └── DatabaseUtil (Utilities/) — connection + raw query execution
                    └── MySQL database (gac)
```

- **No ORM.** All queries are hand-written SQL strings passed through `DatabaseUtil`.
- **No HTTP/API layer.** This is a pure desktop application.
- **No dependency injection.** All data-layer classes use static methods.

---

## Database

### Connection String (App.config)

```xml
<connectionStrings>
  <add name="..." connectionString="datasource=127.0.0.1;port=3306;username=root;password=;database=gac;" />
</connectionStrings>
```

Update `App.config` locally to match your MySQL credentials. The default is a root user with an empty password (development only — do not use in production).

### Schema

```sql
-- Inventory items
CREATE TABLE items (
    code        VARCHAR(255) PRIMARY KEY,
    description VARCHAR(255),
    rate_p_pc   DECIMAL,        -- rate per piece
    items_p_c   DECIMAL,        -- items per carton/box
    company     VARCHAR(255),   -- 'Allied' or 'GAC'
    qty         DECIMAL         -- current quantity
);

-- User authentication (plain text — development only)
CREATE TABLE user_info (
    name     VARCHAR(255),
    password VARCHAR(255)
);
```

### DatabaseUtil — Query Methods

| Method | Purpose |
|--------|---------|
| `fetchDataQuery(query, params)` | SELECT → returns `DataTable` |
| `CommandExecutionQuery(query, params)` | INSERT / UPDATE / DELETE |
| `doesRecordExistAgainstQuery(query, params)` | Returns `bool` (record exists?) |

All methods accept parameterized query strings. **Always use parameterized queries** — never concatenate user input into SQL strings.

---

## Key Source Files

### `DatabaseUtil.cs`
Central class for all database interactions. Opens a connection, executes a query, and closes it. Connection timeout is 60 seconds.

### `InventoryModel.cs`
Static class that wraps all business-level database operations (get all items, search by code, insert item, update quantity, delete item, authenticate user). All UI forms call this class rather than `DatabaseUtil` directly.

### `GeneralUtils.cs`
Static helpers for form navigation (open a form while hiding the current one, logout, etc.).

### `Constants.cs`
String constants matching exact MySQL column names. Use these instead of raw strings to avoid typos.

### `DisplayLabelConstants.cs`
String constants for DataGridView column headers shown in the UI.

---

## Forms (Views/)

| Form | Purpose |
|------|---------|
| `welcome_form` | Login — validates user against `user_info` table |
| `Dashboard_form` | Main screen — lists all items; search/filter by code, description, company |
| `New_item_form` | Add a new inventory item; validates code uniqueness |
| `update_item` | Load an item; add or subtract quantity |
| `Delete_form` | Search and delete an item by code |

Each form has a `*.Designer.cs` counterpart (auto-generated by the WinForms designer — do not hand-edit) and a `*.resx` resource file for embedded images.

---

## Naming Conventions

| Element | Convention | Example |
|---------|-----------|---------|
| Classes | PascalCase | `DatabaseUtil`, `InventoryModel` |
| Forms | Mixed (existing) | `Dashboard_form`, `welcome_form` |
| Methods | camelCase | `fetchDataQuery`, `loadItemData` |
| Fields / variables | camelCase | `mainDataGridView`, `filterCode` |
| DB column constants | UPPER_SNAKE_CASE | `Constants.CODE`, `Constants.QUANTITY` |
| Database columns | snake_case | `rate_p_pc`, `items_p_c` |

> New code should follow PascalCase for classes and camelCase for methods/fields. The inconsistent form names (`Dashboard_form`, `welcome_form`) are legacy — do not rename existing forms, but new forms should use PascalCase.

---

## Development Setup

### Prerequisites

1. Visual Studio 2015 or later (2022 works fine)
2. .NET Framework 4.5.2 SDK
3. MySQL Server 8.x running locally on port 3306

### Steps

```bash
# 1. Clone the repository
git clone <repo-url>

# 2. Open the solution in Visual Studio
Inventory_Management_System/Inventory_Management_System.sln

# 3. Restore NuGet packages (Visual Studio does this automatically on build)

# 4. Configure the database connection
#    Edit: Inventory Management System/App.config
#    Update datasource, username, and password to match your MySQL instance

# 5. Create the database and tables
mysql -u root -p
> CREATE DATABASE gac;
> USE gac;
> -- run the CREATE TABLE statements from the Database section above

# 6. Insert a test user
> INSERT INTO user_info (name, password) VALUES ('admin', 'admin');

# 7. Build and run (F5 in Visual Studio)
```

### Build Outputs

| Configuration | Output Path |
|---------------|-------------|
| Debug | `bin\Debug\` |
| Release | `bin\Release\` |

---

## Testing

There are **no automated tests** in this project. All testing is manual:

1. Log in with a valid user from `user_info`
2. Add, update, search, and delete items through the UI
3. Verify changes in the MySQL database directly

When adding new features, manually test all affected forms.

---

## Common Tasks for AI Assistants

### Adding a new database column

1. Add the column to MySQL.
2. Add a constant in `Constants.cs` (for the column name) and `DisplayLabelConstants.cs` (for the UI header) if needed.
3. Update `InventoryModel.cs` — add or modify the relevant static query methods.
4. Update the affected form(s) in `Views/` to display or capture the new field.

### Adding a new form

1. Add a WinForms form to `Views/` in Visual Studio (produces `.cs`, `.Designer.cs`, `.resx`).
2. Use `GeneralUtils` for navigation to/from the new form.
3. Name the class in PascalCase (e.g., `ReportForm`).
4. Call `InventoryModel` methods for any data access — do not call `DatabaseUtil` directly from forms.

### Changing a SQL query

1. Locate the method in `InventoryModel.cs`.
2. Update the SQL string.
3. Ensure all user-supplied values are passed as parameters (not concatenated).
4. Test manually via the affected UI form.

### Modifying the connection string

Edit `Inventory Management System/App.config`. The key is the `connectionStrings` section. Do not hard-code connection strings in C# source files.

---

## Security Notes

- **Passwords are stored in plain text** in `user_info`. This is acceptable for a local shop tool but must be addressed before any networked or multi-user deployment. Hash passwords with BCrypt or similar before storing.
- **The default MySQL root user has an empty password.** Change this in any environment beyond local development.
- **Parameterized queries are already in use** throughout `DatabaseUtil` — maintain this practice for all new queries.

---

## What to Ignore

- `DAL_inventory/` — legacy project with OleDb/Access code. It is not referenced or built. Do not modify it.
- `bin/` and `obj/` directories — compiled output, not tracked by git.
- `*.Designer.cs` files — auto-generated by the WinForms designer. Do not manually edit these files.
- `*.resx` files — resource files containing embedded images. Edit only through the Visual Studio resource editor.
- `Inventory Management System_TemporaryKey.pfx` — ClickOnce signing key. Do not commit new certificates.

---

## Git Workflow

- The main branch is `master`.
- Feature branches follow the pattern `claude/<session-id>`.
- Commit messages should be short and imperative (e.g., `Add search filter for company column`).
- There are no CI/CD pipelines or pre-commit hooks configured.
