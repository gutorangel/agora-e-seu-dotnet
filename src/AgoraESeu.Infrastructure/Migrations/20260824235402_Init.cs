using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgoraESeu.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Baseline migration — tables already exist from Prisma.
            // This migration is intentionally empty.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No-op for baseline
        }
    }
}
