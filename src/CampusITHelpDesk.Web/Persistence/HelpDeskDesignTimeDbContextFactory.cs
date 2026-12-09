using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CampusITHelpDesk.Web.Persistence;

public sealed class HelpDeskDesignTimeDbContextFactory
    : IDesignTimeDbContextFactory<HelpDeskDbContext>
{
    public HelpDeskDbContext CreateDbContext(string[] args)
    {
        // Isolate design-time model inspection from runtime databases.
        // Database updates require an explicit target connection string.
        var options = new DbContextOptionsBuilder<HelpDeskDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        return new HelpDeskDbContext(options);
    }
}
