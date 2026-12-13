using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF_4.Migrations;

[DbContext(typeof(BankContext))]
[Migration("20260406120000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Branches",
            columns: table => new
            {
                Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Branches", x => x.Code);
            });

        migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FullName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                NationalId = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                CustomerType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Customers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Managers",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FullName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                HireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                BranchCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Managers", x => x.Id);
                table.ForeignKey(
                    name: "FK_Managers_Branches_BranchCode",
                    column: x => x.BranchCode,
                    principalTable: "Branches",
                    principalColumn: "Code",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Accounts",
            columns: table => new
            {
                AccountNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                CurrentBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                AccountType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                OpeningDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                BranchCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Accounts", x => x.AccountNumber);
                table.CheckConstraint("CK_Account_CurrentBalance_NonNegative", "[CurrentBalance] >= 0");
                table.ForeignKey(
                    name: "FK_Accounts_Branches_BranchCode",
                    column: x => x.BranchCode,
                    principalTable: "Branches",
                    principalColumn: "Code",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Transactions",
            columns: table => new
            {
                TransactionNumber = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                TransactionType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Note = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                AccountNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Transactions", x => x.TransactionNumber);
                table.CheckConstraint("CK_Transaction_Amount_Positive", "[Amount] > 0");
                table.ForeignKey(
                    name: "FK_Transactions_Accounts_AccountNumber",
                    column: x => x.AccountNumber,
                    principalTable: "Accounts",
                    principalColumn: "AccountNumber",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CustomerAccounts",
            columns: table => new
            {
                AccountNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                CustomerId = table.Column<int>(type: "int", nullable: false),
                OwnershipRole = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                AccountStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                OwnershipStartDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CustomerAccounts", x => new { x.AccountNumber, x.CustomerId });
                table.ForeignKey(
                    name: "FK_CustomerAccounts_Accounts_AccountNumber",
                    column: x => x.AccountNumber,
                    principalTable: "Accounts",
                    principalColumn: "AccountNumber",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CustomerAccounts_Customers_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "Customers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Accounts_BranchCode",
            table: "Accounts",
            column: "BranchCode");

        migrationBuilder.CreateIndex(
            name: "IX_CustomerAccounts_CustomerId",
            table: "CustomerAccounts",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_Customers_NationalId",
            table: "Customers",
            column: "NationalId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Managers_BranchCode",
            table: "Managers",
            column: "BranchCode",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Transactions_AccountNumber_TransactionDate",
            table: "Transactions",
            columns: new[] { "AccountNumber", "TransactionDate" });

        migrationBuilder.Sql("""
            INSERT INTO [Branches] ([Code], [Name], [Address], [PhoneNumber])
            VALUES
                (N'BR-NORTH', N'North Branch', N'10 Independence Avenue', N'555-0101'),
                (N'BR-CENTRAL', N'Central Branch', N'25 National Plaza', N'555-0102');
            """);

        migrationBuilder.Sql("""
            SET IDENTITY_INSERT [Managers] ON;

            INSERT INTO [Managers] ([Id], [FullName], [Email], [PhoneNumber], [HireDate], [BranchCode])
            VALUES
                (1, N'Maya Hassan', N'maya.hassan@nationalbank.example', N'555-1001', '2018-04-12T00:00:00.0000000', N'BR-NORTH'),
                (2, N'Omar Nabil', N'omar.nabil@nationalbank.example', N'555-1002', '2020-09-01T00:00:00.0000000', N'BR-CENTRAL');

            SET IDENTITY_INSERT [Managers] OFF;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "CustomerAccounts");
        migrationBuilder.DropTable(name: "Transactions");
        migrationBuilder.DropTable(name: "Customers");
        migrationBuilder.DropTable(name: "Accounts");
        migrationBuilder.DropTable(name: "Managers");
        migrationBuilder.DropTable(name: "Branches");
    }
}
