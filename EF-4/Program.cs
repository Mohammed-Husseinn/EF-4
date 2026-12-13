using System.Globalization;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;

namespace EF_4;

internal static class Program
{
    private static void Main()
    {
        Console.Title = "National Bank - Management";

        using var db = new BankContext();

        try
        {
            db.Database.Migrate();
        }
        catch (Exception exception)
        {
            Console.WriteLine("The database could not be opened or migrated.");
            Console.WriteLine($"Details: {exception.Message}");
            Console.WriteLine();
            Console.WriteLine("Verify that SQL Server/LocalDB is running and that the connection string is correct.");
            return;
        }

        RunMenu(db);
    }

    private static void RunMenu(BankContext db)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("       National Bank - Management");
            Console.WriteLine("==========================================");
            Console.WriteLine("  1) Add a new Customer");
            Console.WriteLine("  2) Open a new Account for a Customer");
            Console.WriteLine("  3) Update Account Status (Active / Closed)");
            Console.WriteLine("  4) Remove an Account from a Customer");
            Console.WriteLine("  5) List all Customers (with accounts)");
            Console.WriteLine("  0) Exit");
            Console.WriteLine("------------------------------------------");
            Console.Write("  Enter choice: ");

            var choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    AddCustomer(db);
                    break;
                case "2":
                    OpenAccount(db);
                    break;
                case "3":
                    UpdateAccountStatus(db);
                    break;
                case "4":
                    RemoveAccountFromCustomer(db);
                    break;
                case "5":
                    ListCustomersWithAccounts(db);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please enter a number from 0 to 5.");
                    Pause();
                    break;
            }
        }
    }

    private static void AddCustomer(BankContext db)
    {
        Console.Clear();
        Console.WriteLine("--- Add New Customer ---");

        var fullName = ReadRequired("Full Name     : ", 120);
        var nationalId = ReadRequired("National ID   : ", 30);

        if (db.Customers.Any(customer => customer.NationalId == nationalId))
        {
            Console.WriteLine("A customer with that National ID already exists.");
            Pause();
            return;
        }

        var dateOfBirth = ReadDateOfBirth();
        var email = ReadEmail();
        var phone = ReadPhone();
        var address = ReadRequired("Address       : ", 200);

        Console.WriteLine("Customer Type:");
        Console.WriteLine("  1) Individual");
        Console.WriteLine("  2) Business");
        var customerType = ReadOption("  Choice: ", 1, 2) == 1
            ? CustomerType.Individual
            : CustomerType.Business;

        var customer = new Customer
        {
            FullName = fullName,
            NationalId = nationalId,
            DateOfBirth = dateOfBirth,
            Email = email,
            PhoneNumber = phone,
            Address = address,
            CustomerType = customerType
        };

        try
        {
            db.Customers.Add(customer);
            db.SaveChanges();
            Console.WriteLine($"Customer created successfully. CustomerId = {customer.Id}");
        }
        catch (DbUpdateException)
        {
            Console.WriteLine("The customer could not be created. Check that the supplied values are unique and valid.");
        }

        Pause();
    }

    private static void OpenAccount(BankContext db)
    {
        Console.Clear();
        Console.WriteLine("--- Open New Account ---");

        var accountNumber = ReadRequired("Account Number: ", 30);

        if (db.Accounts.Any(account => account.AccountNumber == accountNumber))
        {
            Console.WriteLine("An account with that account number already exists.");
            Pause();
            return;
        }

        Console.WriteLine("Account Type:");
        Console.WriteLine("  1) Savings");
        Console.WriteLine("  2) Current");
        Console.WriteLine("  3) Business");
        var accountType = ReadOption("  Choice: ", 1, 3) switch
        {
            1 => AccountType.Savings,
            2 => AccountType.Current,
            _ => AccountType.Business
        };

        var branchCode = ReadRequired("Branch Code   : ", 20);
        var branchExists = db.Branches.Any(branch => branch.Code == branchCode);

        if (!branchExists)
        {
            Console.WriteLine($"Branch '{branchCode}' was not found. The account was not created.");
            Pause();
            return;
        }

        var customerId = ReadPositiveInt("Customer Id   : ");
        var customerExists = db.Customers.Any(customer => customer.Id == customerId);

        if (!customerExists)
        {
            Console.WriteLine($"Customer #{customerId} was not found. The account was not created.");
            Pause();
            return;
        }

        Console.WriteLine("Ownership Role:");
        Console.WriteLine("  1) Primary");
        Console.WriteLine("  2) CoHolder");
        var ownershipRole = ReadOption("  Choice: ", 1, 2) == 1
            ? OwnershipRole.Primary
            : OwnershipRole.CoHolder;

        var account = new Account
        {
            AccountNumber = accountNumber,
            CurrentBalance = 0m,
            AccountType = accountType,
            OpeningDate = DateTime.UtcNow,
            BranchCode = branchCode
        };

        var customerAccount = new CustomerAccount
        {
            AccountNumber = accountNumber,
            CustomerId = customerId,
            OwnershipRole = ownershipRole,
            AccountStatus = AccountStatus.Active,
            OwnershipStartDate = DateTime.UtcNow
        };

        try
        {
            db.Accounts.Add(account);
            db.CustomerAccounts.Add(customerAccount);
            db.SaveChanges();
            Console.WriteLine($"Account '{accountNumber}' created and linked to customer " +
                              $"#{customerId} as {ownershipRole} owner.");
        }
        catch (DbUpdateException)
        {
            Console.WriteLine("The account could not be created. Verify the supplied values.");
        }

        Pause();
    }

    private static void UpdateAccountStatus(BankContext db)
    {
        Console.Clear();
        Console.WriteLine("--- Update Account Status ---");

        var accountNumber = ReadRequired("Account Number: ", 30);
        var customerId = ReadPositiveInt("Customer Id   : ");

        var customerAccount = db.CustomerAccounts
            .Include(link => link.Account)
            .Include(link => link.Customer)
            .SingleOrDefault(link =>
                link.AccountNumber == accountNumber && link.CustomerId == customerId);

        if (customerAccount is null)
        {
            Console.WriteLine("That CustomerAccount relationship was not found.");
            Pause();
            return;
        }

        Console.WriteLine($"Current Status : {customerAccount.AccountStatus}");
        Console.WriteLine("New Status:");
        Console.WriteLine("  1) Active");
        Console.WriteLine("  2) Closed");
        var newStatus = ReadOption("  Choice: ", 1, 2) == 1
            ? AccountStatus.Active
            : AccountStatus.Closed;

        if (newStatus == customerAccount.AccountStatus)
        {
            Console.WriteLine("The new status must be different from the current status.");
            Pause();
            return;
        }

        customerAccount.AccountStatus = newStatus;

        try
        {
            db.SaveChanges();
            Console.WriteLine($"Status updated to {newStatus}.");
        }
        catch (DbUpdateException)
        {
            Console.WriteLine("The account status could not be updated.");
        }

        Pause();
    }

    private static void RemoveAccountFromCustomer(BankContext db)
    {
        Console.Clear();
        Console.WriteLine("--- Remove Account from Customer ---");

        var accountNumber = ReadRequired("Account Number: ", 30);
        var customerId = ReadPositiveInt("Customer Id   : ");

        var customerAccount = db.CustomerAccounts
            .Include(link => link.Customer)
            .Include(link => link.Account)
            .SingleOrDefault(link =>
                link.AccountNumber == accountNumber && link.CustomerId == customerId);

        if (customerAccount is null)
        {
            Console.WriteLine("That CustomerAccount relationship was not found.");
            Pause();
            return;
        }

        var ownerCount = db.CustomerAccounts
            .Count(link => link.AccountNumber == accountNumber);

        db.CustomerAccounts.Remove(customerAccount);

        try
        {
            if (ownerCount == 1)
            {
                db.Accounts.Remove(customerAccount.Account);
            }

            db.SaveChanges();
            Console.WriteLine("Ownership link deleted.");

            if (ownerCount == 1)
            {
                Console.WriteLine($"That was the last owner - account '{accountNumber}' was also removed.");
            }
        }
        catch (DbUpdateException)
        {
            Console.WriteLine("The CustomerAccount relationship could not be removed.");
        }

        Pause();
    }

    private static void ListCustomersWithAccounts(BankContext db)
    {
        Console.Clear();
        Console.WriteLine("--- All Customers ---");

        // Eager loading required by the assignment:
        // Customer -> CustomerAccount rows -> Account -> Branch.
        var customers = db.Customers
            .AsNoTracking()
            .AsSplitQuery()
            .Include(customer => customer.CustomerAccounts)
                .ThenInclude(link => link.Account)
                    .ThenInclude(account => account.Branch)
            .OrderBy(customer => customer.Id)
            .ToList();

        if (customers.Count == 0)
        {
            Console.WriteLine("No customers found.");
            Pause();
            return;
        }

        foreach (var customer in customers)
        {
            Console.WriteLine();
            Console.WriteLine($"#{customer.Id} {customer.FullName} ({customer.CustomerType})");

            if (customer.CustomerAccounts.Count == 0)
            {
                Console.WriteLine("    (no accounts)");
                continue;
            }

            foreach (var link in customer.CustomerAccounts
                         .OrderBy(link => link.AccountNumber))
            {
                Console.WriteLine($"   {link.AccountNumber,-10} " +
                                  $"{link.Account.AccountType,-9} " +
                                  $"Balance: {link.Account.CurrentBalance,12:N2}   " +
                                  $"{link.OwnershipRole,-8} " +
                                  $"{link.AccountStatus,-6} @ {link.Account.Branch.Name}");
            }
        }

        Pause();
    }

    private static string ReadRequired(string prompt, int maximumLength)
    {
        while (true)
        {
            Console.Write(prompt);
            var value = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("This value is required.");
                continue;
            }

            if (value.Length > maximumLength)
            {
                Console.WriteLine($"Please enter no more than {maximumLength} characters.");
                continue;
            }

            return value;
        }
    }

    private static DateTime ReadDateOfBirth()
    {
        while (true)
        {
            Console.Write("Date of Birth: ");
            var input = Console.ReadLine()?.Trim();

            if (DateTime.TryParseExact(
                    input,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var dateOfBirth) &&
                dateOfBirth.Date <= DateTime.Today)
            {
                return dateOfBirth.Date;
            }

            Console.WriteLine("Enter a valid date in yyyy-MM-dd format that is not in the future.");
        }
    }

    private static string ReadEmail()
    {
        while (true)
        {
            Console.Write("Email         : ");
            var email = Console.ReadLine()?.Trim() ?? string.Empty;

            try
            {
                var address = new MailAddress(email);
                if (address.Address == email && email.Length <= 150)
                {
                    return email;
                }
            }
            catch (FormatException)
            {
                // The friendly validation message below is shown for invalid addresses.
            }

            Console.WriteLine("Enter a valid email address.");
        }
    }

    private static string ReadPhone()
    {
        while (true)
        {
            Console.Write("Phone         : ");
            var phone = Console.ReadLine()?.Trim() ?? string.Empty;

            if (phone.Length is >= 7 and <= 30 &&
                phone.All(character => char.IsDigit(character) || "+-() ".Contains(character)))
            {
                return phone;
            }

            Console.WriteLine("Enter a valid phone number using digits and common phone symbols.");
        }
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out var value) && value > 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a positive whole number.");
        }
    }

    private static int ReadOption(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out var choice) &&
                choice >= minimum && choice <= maximum)
            {
                return choice;
            }

            Console.WriteLine($"Please enter a number from {minimum} to {maximum}.");
        }
    }

    private static void Pause()
    {
        Console.WriteLine();
        Console.Write("Press any key to return to the menu...");
        Console.ReadKey(intercept: true);
    }
}

public sealed class BankContext : DbContext
{
    private const string DefaultConnectionString =
        "Server=.;Database=NationalBankDb;Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

    public BankContext()
    {
    }

    public BankContext(DbContextOptions<BankContext> options)
        : base(options)
    {
    }

    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Manager> Managers => Set<Manager>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerAccount> CustomerAccounts => Set<CustomerAccount>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    private static string ConnectionString =>
        Environment.GetEnvironmentVariable("NATIONAL_BANK_CONNECTION_STRING")
        ?? DefaultConnectionString;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                ConnectionString,
                sqlServerOptions => sqlServerOptions.EnableRetryOnFailure());
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Branch>(entity =>
        {
            entity.HasKey(branch => branch.Code);
            entity.Property(branch => branch.Code).HasMaxLength(20).ValueGeneratedNever();
            entity.Property(branch => branch.Name).HasMaxLength(100).IsRequired();
            entity.Property(branch => branch.Address).HasMaxLength(200).IsRequired();
            entity.Property(branch => branch.PhoneNumber).HasMaxLength(30).IsRequired();

            entity.HasOne(branch => branch.Manager)
                .WithOne(manager => manager.Branch)
                .HasForeignKey<Manager>(manager => manager.BranchCode)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasData(
                new Branch
                {
                    Code = "BR-NORTH",
                    Name = "North Branch",
                    Address = "10 Independence Avenue",
                    PhoneNumber = "555-0101"
                },
                new Branch
                {
                    Code = "BR-CENTRAL",
                    Name = "Central Branch",
                    Address = "25 National Plaza",
                    PhoneNumber = "555-0102"
                });
        });

        modelBuilder.Entity<Manager>(entity =>
        {
            entity.HasKey(manager => manager.Id);
            entity.Property(manager => manager.FullName).HasMaxLength(120).IsRequired();
            entity.Property(manager => manager.Email).HasMaxLength(150).IsRequired();
            entity.Property(manager => manager.PhoneNumber).HasMaxLength(30).IsRequired();
            entity.Property(manager => manager.BranchCode).HasMaxLength(20).IsRequired();
            entity.HasIndex(manager => manager.BranchCode).IsUnique();

            entity.HasData(
                new Manager
                {
                    Id = 1,
                    FullName = "Maya Hassan",
                    Email = "maya.hassan@nationalbank.example",
                    PhoneNumber = "555-1001",
                    HireDate = new DateTime(2018, 4, 12),
                    BranchCode = "BR-NORTH"
                },
                new Manager
                {
                    Id = 2,
                    FullName = "Omar Nabil",
                    Email = "omar.nabil@nationalbank.example",
                    PhoneNumber = "555-1002",
                    HireDate = new DateTime(2020, 9, 1),
                    BranchCode = "BR-CENTRAL"
                });
        });

        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(account => account.AccountNumber);
            entity.Property(account => account.AccountNumber)
                .HasMaxLength(30)
                .ValueGeneratedNever();
            entity.Property(account => account.CurrentBalance).HasPrecision(18, 2);
            entity.Property(account => account.AccountType)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();
            entity.Property(account => account.BranchCode).HasMaxLength(20).IsRequired();

            entity.HasOne(account => account.Branch)
                .WithMany(branch => branch.Accounts)
                .HasForeignKey(account => account.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasCheckConstraint(
                "CK_Account_CurrentBalance_NonNegative",
                "[CurrentBalance] >= 0");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(customer => customer.Id);
            entity.Property(customer => customer.FullName).HasMaxLength(120).IsRequired();
            entity.Property(customer => customer.NationalId).HasMaxLength(30).IsRequired();
            entity.Property(customer => customer.Email).HasMaxLength(150).IsRequired();
            entity.Property(customer => customer.PhoneNumber).HasMaxLength(30).IsRequired();
            entity.Property(customer => customer.Address).HasMaxLength(200).IsRequired();
            entity.Property(customer => customer.CustomerType)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();
            entity.HasIndex(customer => customer.NationalId).IsUnique();
        });

        modelBuilder.Entity<CustomerAccount>(entity =>
        {
            entity.HasKey(link => new { link.AccountNumber, link.CustomerId });
            entity.Property(link => link.AccountNumber).HasMaxLength(30);
            entity.Property(link => link.OwnershipRole)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();
            entity.Property(link => link.AccountStatus)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            entity.HasOne(link => link.Account)
                .WithMany(account => account.CustomerAccounts)
                .HasForeignKey(link => link.AccountNumber)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(link => link.Customer)
                .WithMany(customer => customer.CustomerAccounts)
                .HasForeignKey(link => link.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(transaction => transaction.TransactionNumber);
            entity.Property(transaction => transaction.TransactionNumber).ValueGeneratedOnAdd();
            entity.Property(transaction => transaction.AccountNumber).HasMaxLength(30).IsRequired();
            entity.Property(transaction => transaction.Amount).HasPrecision(18, 2);
            entity.Property(transaction => transaction.TransactionType)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();
            entity.Property(transaction => transaction.Note).HasMaxLength(250).IsRequired();

            entity.HasOne(transaction => transaction.Account)
                .WithMany(account => account.Transactions)
                .HasForeignKey(transaction => transaction.AccountNumber)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasCheckConstraint("CK_Transaction_Amount_Positive", "[Amount] > 0");
            entity.HasIndex(transaction => new
            {
                transaction.AccountNumber,
                transaction.TransactionDate
            });
        });
    }
}

public sealed class Branch
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    public Manager Manager { get; set; } = null!;
    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}

public sealed class Manager
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }

    public string BranchCode { get; set; } = string.Empty;
    public Branch Branch { get; set; } = null!;
}

public sealed class Account
{
    public string AccountNumber { get; set; } = string.Empty;
    public decimal CurrentBalance { get; set; }
    public AccountType AccountType { get; set; }
    public DateTime OpeningDate { get; set; }

    public string BranchCode { get; set; } = string.Empty;
    public Branch Branch { get; set; } = null!;

    public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}

public sealed class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public CustomerType CustomerType { get; set; }

    public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
}

public sealed class CustomerAccount
{
    public string AccountNumber { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public OwnershipRole OwnershipRole { get; set; }
    public AccountStatus AccountStatus { get; set; }
    public DateTime OwnershipStartDate { get; set; }

    public Account Account { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
}

public sealed class Transaction
{
    public long TransactionNumber { get; set; }
    public DateTime TransactionDate { get; set; }
    public decimal Amount { get; set; }
    public TransactionType TransactionType { get; set; }
    public string Note { get; set; } = string.Empty;

    public string AccountNumber { get; set; } = string.Empty;
    public Account Account { get; set; } = null!;
}

public enum AccountType
{
    Savings,
    Current,
    Business
}

public enum CustomerType
{
    Individual,
    Business
}

public enum OwnershipRole
{
    Primary,
    CoHolder
}

public enum AccountStatus
{
    Active,
    Closed
}

public enum TransactionType
{
    Deposit,
    Withdrawal
}
