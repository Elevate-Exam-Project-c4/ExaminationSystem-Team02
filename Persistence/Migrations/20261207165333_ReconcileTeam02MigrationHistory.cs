using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace exam_system.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ReconcileTeam02MigrationHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The December 1 UpdateQuizDateTimeColumn migration already changes both columns.
            // This migration synchronizes the final model snapshot only.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No database operations were performed by Up.
        }
    }
}
