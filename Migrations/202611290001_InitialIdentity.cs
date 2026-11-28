using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Week5.Data;
namespace Week5.Migrations;
[DbContext(typeof(AppDbContext))]
[Migration("202611290001_InitialIdentity")]
public class InitialIdentity : Migration {
 protected override void Up(MigrationBuilder migrationBuilder) {
  migrationBuilder.Sql("CREATE TABLE AspNetRoles (Id TEXT NOT NULL PRIMARY KEY, Name TEXT NULL, NormalizedName TEXT NULL, ConcurrencyStamp TEXT NULL);");
  migrationBuilder.Sql("CREATE TABLE AspNetUsers (Id TEXT NOT NULL PRIMARY KEY, FirstName TEXT NOT NULL, LastName TEXT NOT NULL, UserName TEXT NULL, NormalizedUserName TEXT NULL, Email TEXT NULL, NormalizedEmail TEXT NULL, EmailConfirmed INTEGER NOT NULL, PasswordHash TEXT NULL, SecurityStamp TEXT NULL, ConcurrencyStamp TEXT NULL, PhoneNumber TEXT NULL, PhoneNumberConfirmed INTEGER NOT NULL, TwoFactorEnabled INTEGER NOT NULL, LockoutEnd TEXT NULL, LockoutEnabled INTEGER NOT NULL, AccessFailedCount INTEGER NOT NULL);");
  migrationBuilder.Sql("CREATE TABLE AspNetRoleClaims (Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, RoleId TEXT NOT NULL REFERENCES AspNetRoles(Id) ON DELETE CASCADE, ClaimType TEXT NULL, ClaimValue TEXT NULL);");
  migrationBuilder.Sql("CREATE TABLE AspNetUserClaims (Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, UserId TEXT NOT NULL REFERENCES AspNetUsers(Id) ON DELETE CASCADE, ClaimType TEXT NULL, ClaimValue TEXT NULL);");
  migrationBuilder.Sql("CREATE TABLE AspNetUserLogins (LoginProvider TEXT NOT NULL, ProviderKey TEXT NOT NULL, ProviderDisplayName TEXT NULL, UserId TEXT NOT NULL REFERENCES AspNetUsers(Id) ON DELETE CASCADE, PRIMARY KEY(LoginProvider,ProviderKey));");
  migrationBuilder.Sql("CREATE TABLE AspNetUserRoles (UserId TEXT NOT NULL REFERENCES AspNetUsers(Id) ON DELETE CASCADE, RoleId TEXT NOT NULL REFERENCES AspNetRoles(Id) ON DELETE CASCADE, PRIMARY KEY(UserId,RoleId));");
  migrationBuilder.Sql("CREATE TABLE AspNetUserTokens (UserId TEXT NOT NULL REFERENCES AspNetUsers(Id) ON DELETE CASCADE, LoginProvider TEXT NOT NULL, Name TEXT NOT NULL, Value TEXT NULL, PRIMARY KEY(UserId,LoginProvider,Name));");
  migrationBuilder.Sql("CREATE UNIQUE INDEX RoleNameIndex ON AspNetRoles(NormalizedName);");
  migrationBuilder.Sql("CREATE UNIQUE INDEX UserNameIndex ON AspNetUsers(NormalizedUserName);");
  migrationBuilder.Sql("CREATE INDEX EmailIndex ON AspNetUsers(NormalizedEmail);");
  migrationBuilder.Sql("CREATE INDEX IX_AspNetRoleClaims_RoleId ON AspNetRoleClaims(RoleId);");
  migrationBuilder.Sql("CREATE INDEX IX_AspNetUserClaims_UserId ON AspNetUserClaims(UserId);");
  migrationBuilder.Sql("CREATE INDEX IX_AspNetUserLogins_UserId ON AspNetUserLogins(UserId);");
  migrationBuilder.Sql("CREATE INDEX IX_AspNetUserRoles_RoleId ON AspNetUserRoles(RoleId);");
  migrationBuilder.Sql("CREATE TABLE Students (Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, FirstName TEXT NOT NULL, LastName TEXT NOT NULL);");
  migrationBuilder.Sql("INSERT INTO Students(FirstName,LastName) VALUES ('Алия','Иванова'),('Данияр','Садыков');");
 }
 protected override void Down(MigrationBuilder migrationBuilder) {
  migrationBuilder.DropTable("AspNetRoleClaims");
  migrationBuilder.DropTable("AspNetUserClaims");
  migrationBuilder.DropTable("AspNetUserLogins");
  migrationBuilder.DropTable("AspNetUserRoles");
  migrationBuilder.DropTable("AspNetUserTokens");
  migrationBuilder.DropTable("AspNetRoles");
  migrationBuilder.DropTable("AspNetUsers");
  migrationBuilder.DropTable("Students");
 }
}
