using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TravelChamp.Web.Migrations;

/// <inheritdoc />
public partial class _20261222145918_InitialTravelChampIdentity : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "travelchamp");

        migrationBuilder.CreateTable(
            name: "AspNetRoles",
            schema: "travelchamp",
            columns: table => new
            {
                Id = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUsers",
            schema: "travelchamp",
            columns: table => new
            {
                Id = table.Column<string>(type: "text", nullable: false),
                ClientId = table.Column<int>(type: "integer", nullable: true),
                GuideId = table.Column<int>(type: "integer", nullable: true),
                UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: true),
                SecurityStamp = table.Column<string>(type: "text", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                PhoneNumber = table.Column<string>(type: "text", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "carriers",
            schema: "travelchamp",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Contact = table.Column<string>(type: "text", nullable: true),
                Phone = table.Column<string>(type: "text", nullable: true),
                Address = table.Column<string>(type: "text", nullable: true),
                City = table.Column<string>(type: "text", nullable: true),
                PostalCode = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_carriers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "clients",
            schema: "travelchamp",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                FirstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                LastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Phone = table.Column<string>(type: "text", nullable: true),
                Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                Address = table.Column<string>(type: "text", nullable: true),
                City = table.Column<string>(type: "text", nullable: true),
                PostalCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                ResponsibleClientId = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_clients", x => x.Id);
                table.ForeignKey(
                    name: "FK_clients_clients_ResponsibleClientId",
                    column: x => x.ResponsibleClientId,
                    principalSchema: "travelchamp",
                    principalTable: "clients",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "guides",
            schema: "travelchamp",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                IsAdministrator = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_guides", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "trip_archives",
            schema: "travelchamp",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                TripDate = table.Column<DateOnly>(type: "date", nullable: false),
                Destination = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                GuideId = table.Column<int>(type: "integer", nullable: false),
                BusId = table.Column<int>(type: "integer", nullable: false),
                MealTime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                ReturnTime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                PromotionalPhotoPath = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                Notes = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_trip_archives", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetRoleClaims",
            schema: "travelchamp",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                RoleId = table.Column<string>(type: "text", nullable: false),
                ClaimType = table.Column<string>(type: "text", nullable: true),
                ClaimValue = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalSchema: "travelchamp",
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            schema: "travelchamp",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserId = table.Column<string>(type: "text", nullable: false),
                ClaimType = table.Column<string>(type: "text", nullable: true),
                ClaimValue = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalSchema: "travelchamp",
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            schema: "travelchamp",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "text", nullable: false),
                ProviderKey = table.Column<string>(type: "text", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                UserId = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                table.ForeignKey(
                    name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalSchema: "travelchamp",
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            schema: "travelchamp",
            columns: table => new
            {
                UserId = table.Column<string>(type: "text", nullable: false),
                RoleId = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalSchema: "travelchamp",
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalSchema: "travelchamp",
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            schema: "travelchamp",
            columns: table => new
            {
                UserId = table.Column<string>(type: "text", nullable: false),
                LoginProvider = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Value = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalSchema: "travelchamp",
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "buses",
            schema: "travelchamp",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SerialNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                Make = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Year = table.Column<int>(type: "integer", nullable: false),
                SeatCount = table.Column<int>(type: "integer", nullable: false),
                CarrierId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_buses", x => x.Id);
                table.ForeignKey(
                    name: "FK_buses_carriers_CarrierId",
                    column: x => x.CarrierId,
                    principalSchema: "travelchamp",
                    principalTable: "carriers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "trips",
            schema: "travelchamp",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                TripDate = table.Column<DateOnly>(type: "date", nullable: false),
                Destination = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                GuideId = table.Column<int>(type: "integer", nullable: false),
                BusId = table.Column<int>(type: "integer", nullable: false),
                MealTime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                ReturnTime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                PromotionalPhotoPath = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                Notes = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_trips", x => x.Id);
                table.ForeignKey(
                    name: "FK_trips_buses_BusId",
                    column: x => x.BusId,
                    principalSchema: "travelchamp",
                    principalTable: "buses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_trips_guides_GuideId",
                    column: x => x.GuideId,
                    principalSchema: "travelchamp",
                    principalTable: "guides",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "departures",
            schema: "travelchamp",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                TripId = table.Column<int>(type: "integer", nullable: false),
                DepartureTime = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                Location = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_departures", x => x.Id);
                table.ForeignKey(
                    name: "FK_departures_trips_TripId",
                    column: x => x.TripId,
                    principalSchema: "travelchamp",
                    principalTable: "trips",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "reservations",
            schema: "travelchamp",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ClientId = table.Column<int>(type: "integer", nullable: false),
                DepartureId = table.Column<int>(type: "integer", nullable: false),
                NumberOfDays = table.Column<int>(type: "integer", nullable: true),
                DepositAmount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                TotalCost = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                ReturnBusReference = table.Column<string>(type: "text", nullable: true),
                RoomReference = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_reservations", x => x.Id);
                table.ForeignKey(
                    name: "FK_reservations_clients_ClientId",
                    column: x => x.ClientId,
                    principalSchema: "travelchamp",
                    principalTable: "clients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_reservations_departures_DepartureId",
                    column: x => x.DepartureId,
                    principalSchema: "travelchamp",
                    principalTable: "departures",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AspNetRoleClaims_RoleId",
            schema: "travelchamp",
            table: "AspNetRoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            schema: "travelchamp",
            table: "AspNetRoles",
            column: "NormalizedName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserClaims_UserId",
            schema: "travelchamp",
            table: "AspNetUserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserLogins_UserId",
            schema: "travelchamp",
            table: "AspNetUserLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserRoles_RoleId",
            schema: "travelchamp",
            table: "AspNetUserRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            schema: "travelchamp",
            table: "AspNetUsers",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            schema: "travelchamp",
            table: "AspNetUsers",
            column: "NormalizedUserName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_buses_CarrierId",
            schema: "travelchamp",
            table: "buses",
            column: "CarrierId");

        migrationBuilder.CreateIndex(
            name: "IX_buses_SerialNumber",
            schema: "travelchamp",
            table: "buses",
            column: "SerialNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_carriers_Code",
            schema: "travelchamp",
            table: "carriers",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_clients_Email",
            schema: "travelchamp",
            table: "clients",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_clients_ResponsibleClientId",
            schema: "travelchamp",
            table: "clients",
            column: "ResponsibleClientId");

        migrationBuilder.CreateIndex(
            name: "IX_departures_TripId_DepartureTime",
            schema: "travelchamp",
            table: "departures",
            columns: new[] { "TripId", "DepartureTime" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_guides_Name_Phone",
            schema: "travelchamp",
            table: "guides",
            columns: new[] { "Name", "Phone" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_reservations_ClientId_DepartureId",
            schema: "travelchamp",
            table: "reservations",
            columns: new[] { "ClientId", "DepartureId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_reservations_DepartureId",
            schema: "travelchamp",
            table: "reservations",
            column: "DepartureId");

        migrationBuilder.CreateIndex(
            name: "IX_trips_BusId",
            schema: "travelchamp",
            table: "trips",
            column: "BusId");

        migrationBuilder.CreateIndex(
            name: "IX_trips_GuideId",
            schema: "travelchamp",
            table: "trips",
            column: "GuideId");

        migrationBuilder.CreateIndex(
            name: "IX_trips_TripDate_GuideId",
            schema: "travelchamp",
            table: "trips",
            columns: new[] { "TripDate", "GuideId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AspNetRoleClaims",
            schema: "travelchamp");

        migrationBuilder.DropTable(
            name: "AspNetUserClaims",
            schema: "travelchamp");

        migrationBuilder.DropTable(
            name: "AspNetUserLogins",
            schema: "travelchamp");

        migrationBuilder.DropTable(
            name: "AspNetUserRoles",
            schema: "travelchamp");

        migrationBuilder.DropTable(
            name: "AspNetUserTokens",
            schema: "travelchamp");

        migrationBuilder.DropTable(
            name: "reservations",
            schema: "travelchamp");

        migrationBuilder.DropTable(
            name: "trip_archives",
            schema: "travelchamp");

        migrationBuilder.DropTable(
            name: "AspNetRoles",
            schema: "travelchamp");

        migrationBuilder.DropTable(
            name: "AspNetUsers",
            schema: "travelchamp");

        migrationBuilder.DropTable(
            name: "clients",
            schema: "travelchamp");

        migrationBuilder.DropTable(
            name: "departures",
            schema: "travelchamp");

        migrationBuilder.DropTable(
            name: "trips",
            schema: "travelchamp");

        migrationBuilder.DropTable(
            name: "buses",
            schema: "travelchamp");

        migrationBuilder.DropTable(
            name: "guides",
            schema: "travelchamp");

        migrationBuilder.DropTable(
            name: "carriers",
            schema: "travelchamp");
    }
}
