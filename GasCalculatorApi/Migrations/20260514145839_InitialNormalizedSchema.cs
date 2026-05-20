using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GasCalculatorApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialNormalizedSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Gases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    M = table.Column<double>(type: "float", nullable: false),
                    Z = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gases", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Mixtures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pressure = table.Column<double>(type: "float", nullable: false),
                    Volume = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mixtures", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MixtureItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MixtureId = table.Column<int>(type: "int", nullable: false),
                    GasId = table.Column<int>(type: "int", nullable: false),
                    Nominal = table.Column<double>(type: "float", nullable: true),
                    IsBalanceGas = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MixtureItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MixtureItems_Gases_GasId",
                        column: x => x.GasId,
                        principalTable: "Gases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MixtureItems_Mixtures_MixtureId",
                        column: x => x.MixtureId,
                        principalTable: "Mixtures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Gases",
                columns: new[] { "Id", "M", "Name", "Z" },
                values: new object[,]
                {
                    { 1, 28.013480000000001, "N2", 0.99975999999999998 },
                    { 2, 16.042760000000001, "CH4", 0.99814000000000003 },
                    { 3, 44.096519999999998, "C3H8", 0.98306000000000004 },
                    { 4, 28.05376, "C2H4", 0.99394000000000005 },
                    { 5, 26.037199999999999, "C2H2", 0.99270000000000003 },
                    { 6, 30.06964, "C2H6", 0.99197000000000002 }
                });

            migrationBuilder.InsertData(
                table: "Mixtures",
                columns: new[] { "Id", "Name", "Pressure", "Volume" },
                values: new object[] { 1, "ПГС-1 (из задания)", 110.0, 10.0 });

            migrationBuilder.InsertData(
                table: "MixtureItems",
                columns: new[] { "Id", "GasId", "IsBalanceGas", "MixtureId", "Nominal" },
                values: new object[,]
                {
                    { 1, 1, true, 1, null },
                    { 2, 2, false, 1, 0.00050000000000000001 },
                    { 3, 3, false, 1, 1.0000000000000001E-05 },
                    { 4, 4, false, 1, 4.0000000000000003E-05 },
                    { 5, 5, false, 1, 6.9999999999999999E-06 },
                    { 6, 6, false, 1, 0.00014999999999999999 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MixtureItems_GasId",
                table: "MixtureItems",
                column: "GasId");

            migrationBuilder.CreateIndex(
                name: "IX_MixtureItems_MixtureId_GasId",
                table: "MixtureItems",
                columns: new[] { "MixtureId", "GasId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MixtureItems");

            migrationBuilder.DropTable(
                name: "Gases");

            migrationBuilder.DropTable(
                name: "Mixtures");
        }
    }
}
