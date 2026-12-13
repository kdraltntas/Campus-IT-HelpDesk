using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusITHelpDesk.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AllowSystemAuditActor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "ActorId",
                table: "TicketHistoryEntries",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "TEXT");

            migrationBuilder.AddCheckConstraint(
                name: "CK_TicketHistoryEntries_Actor",
                table: "TicketHistoryEntries",
                sql: "(OperationType = 'AutoCloseTicket' AND ActorId IS NULL) OR (OperationType <> 'AutoCloseTicket' AND ActorId IS NOT NULL AND lower(ActorId) <> '00000000-0000-0000-0000-000000000000')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new System.NotSupportedException("Restore a verified pre-upgrade database backup; the previous schema cannot represent system audit history.");
        }
    }
}
