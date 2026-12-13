# National Bank Management System

A .NET 10 console application using Entity Framework Core Code First and SQL Server.

## Technologies

- .NET 10
- C# 14
- Entity Framework Core 10
- SQL Server
- EF Core migrations
- Windows Authentication

## Database Connection

The default connection is configured in `Program.cs`:

```text
Server=.;Database=NationalBankDb;Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=True
```

This connects to the local SQL Server default instance using the current Windows user. The connection can be overridden with the `NATIONAL_BANK_CONNECTION_STRING` environment variable.

## Database Creation and Seeding

When the application starts, it runs:

```csharp
db.Database.Migrate();
```

The initial migration is located at:

```text
EF-4/Migrations/20260406120000_InitialCreate.cs
```

The migration creates `NationalBankDb` and the following tables:

- `Branches`
- `Managers`
- `Customers`
- `Accounts`
- `CustomerAccounts`
- `Transactions`

It also seeds two branches and two managers.

After the first successful run, refresh the **Databases** folder in SQL Server Management Studio to see `NationalBankDb`.

## Entity Relationships

- A branch has one manager.
- A branch has many accounts.
- An account belongs to a branch.
- Customers and accounts have a many-to-many relationship through `CustomerAccount`.
- `CustomerAccount` stores the ownership role, account status, and ownership start date.
- An account has many transactions.

## Interactive Menu

The application displays the following menu:

1. Add a new Customer
2. Open a new Account for a Customer
3. Update Account Status
4. Remove an Account from a Customer
5. List all Customers with accounts
0. Exit

The customer listing uses eager loading:

```text
Customer
  -> CustomerAccounts
	  -> Account
		  -> Branch
```

The remove operation deletes the ownership link. If it was the account's last ownership link, the account is also deleted.

## Validation

The console application validates:

- Required text fields
- Maximum field lengths
- Unique national IDs
- Unique account numbers
- Dates in `yyyy-MM-dd` format
- Email addresses
- Phone numbers
- Positive customer IDs
- Menu and choice values
- Existing branches and customers before opening an account

## Database Diagram in SSMS

To create a diagram in SQL Server Management Studio:

1. Expand `NationalBankDb`.
2. Right-click **Database Diagrams**.
3. Choose **New Database Diagram**.
4. Allow SSMS to create the diagram support objects if prompted.
5. Add the `Branches`, `Managers`, `Accounts`, `Customers`, `CustomerAccounts`, and `Transactions` tables.
6. Save the diagram.

The diagram support objects are managed by SSMS and are separate from the EF Core model.
