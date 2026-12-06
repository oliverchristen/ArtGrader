using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtGrader.Web.Data.Migrations;

/// <inheritdoc />
public partial class _20261206090000_EnglishPointNames : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "Settings_PointsUebertroffen",
            table: "Exams",
            newName: "Settings_PointsExceeded"
        );
        migrationBuilder.RenameColumn(
            name: "Settings_PointsErfuellt",
            table: "Exams",
            newName: "Settings_PointsMet"
        );
        migrationBuilder.RenameColumn(
            name: "Settings_PointsTeilweise",
            table: "Exams",
            newName: "Settings_PointsPartlyMet"
        );
        migrationBuilder.RenameColumn(
            name: "Settings_PointsNicht",
            table: "Exams",
            newName: "Settings_PointsNotMet"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "Settings_PointsExceeded",
            table: "Exams",
            newName: "Settings_PointsUebertroffen"
        );
        migrationBuilder.RenameColumn(
            name: "Settings_PointsMet",
            table: "Exams",
            newName: "Settings_PointsErfuellt"
        );
        migrationBuilder.RenameColumn(
            name: "Settings_PointsPartlyMet",
            table: "Exams",
            newName: "Settings_PointsTeilweise"
        );
        migrationBuilder.RenameColumn(
            name: "Settings_PointsNotMet",
            table: "Exams",
            newName: "Settings_PointsNicht"
        );
    }
}
