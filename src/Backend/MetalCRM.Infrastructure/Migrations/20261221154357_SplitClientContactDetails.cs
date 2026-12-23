using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MetalCRM.Infrastructure.Migrations;

public partial class SplitClientContactDetails : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn("DocsName", "Clients", "DocumentName");
        migrationBuilder.RenameColumn("DocsNumber", "Clients", "DocumentNumber");
        migrationBuilder.RenameColumn("PhoneOrCardNumber", "Clients", "PhoneNumber");

        migrationBuilder.Sql("""
            DO $$
            BEGIN
                IF EXISTS (
                    SELECT 1 FROM "Clients"
                    WHERE regexp_replace("PhoneNumber", '[[:space:]()-]', '', 'g')
                        !~ '^([+]7|7|8)?[3489][0-9]{9}$'
                       OR length("BankName") > 100
                ) THEN
                    RAISE EXCEPTION 'Check legacy phone numbers and bank names before migrating Clients';
                END IF;
            END $$;

            UPDATE "Clients"
            SET "PhoneNumber" = '+7' || right(regexp_replace("PhoneNumber", '[[:space:]()-]', '', 'g'), 10),
                "FullName" = btrim(regexp_replace("FullName", '[[:space:]]+', ' ', 'g'));

            ALTER TABLE "Clients"
                ALTER COLUMN "FullName" TYPE varchar(150),
                ALTER COLUMN "PhoneNumber" TYPE varchar(12),
                ALTER COLUMN "BankName" TYPE varchar(100),
                ALTER COLUMN "DocumentName" TYPE varchar(100),
                ALTER COLUMN "DocumentNumber" TYPE varchar(50);
            """);

        migrationBuilder.AddColumn<string>("CardNumber", "Clients", maxLength: 19, nullable: true);
        migrationBuilder.AddColumn<string>("NormalizedFullName", "Clients", type: "text", nullable: true,
            computedColumnSql: "upper(\"FullName\" COLLATE \"und-x-icu\")", stored: true);

        migrationBuilder.CreateIndex(
            name: "UX_Clients_PhoneNumber_NormalizedFullName",
            table: "Clients",
            columns: new[] { "PhoneNumber", "NormalizedFullName" },
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DO $$
            BEGIN
                IF EXISTS (SELECT 1 FROM "Clients"
                    WHERE "CardNumber" IS NOT NULL OR length("FullName") > 128
                       OR length("DocumentName") > 20 OR length("DocumentNumber") > 10) THEN
                    RAISE EXCEPTION 'Cannot revert Clients without losing data';
                END IF;
            END $$;
            """);

        migrationBuilder.DropIndex("UX_Clients_PhoneNumber_NormalizedFullName", "Clients");
        migrationBuilder.DropColumn("NormalizedFullName", "Clients");
        migrationBuilder.DropColumn("CardNumber", "Clients");
        migrationBuilder.Sql("""
            ALTER TABLE "Clients"
                ALTER COLUMN "FullName" TYPE varchar(128),
                ALTER COLUMN "PhoneNumber" TYPE varchar(20),
                ALTER COLUMN "BankName" TYPE varchar(128),
                ALTER COLUMN "DocumentName" TYPE varchar(20),
                ALTER COLUMN "DocumentNumber" TYPE varchar(10);
            """);

        migrationBuilder.RenameColumn("DocumentName", "Clients", "DocsName");
        migrationBuilder.RenameColumn("DocumentNumber", "Clients", "DocsNumber");
        migrationBuilder.RenameColumn("PhoneNumber", "Clients", "PhoneOrCardNumber");
    }
}
