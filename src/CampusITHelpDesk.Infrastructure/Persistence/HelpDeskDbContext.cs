using CampusITHelpDesk.Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.Infrastructure.Persistence;

public sealed class HelpDeskDbContext(
    DbContextOptions<HelpDeskDbContext> options)
    : DbContext(options)
{
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();

    public DbSet<AuthenticationSession> AuthenticationSessions =>
        Set<AuthenticationSession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var account = modelBuilder.Entity<UserAccount>();

        account.HasKey(x => x.Id);

        account.Property(x => x.UserName)
            .IsRequired();

        account.Property(x => x.NormalizedUserName)
            .IsRequired();

        account.HasIndex(x => x.NormalizedUserName)
            .IsUnique();

        account.Property(x => x.DisplayName)
            .IsRequired();

        account.Property(x => x.PasswordHash)
            .IsRequired();

        account.Property(x => x.Role)
            .IsRequired();

        account.Ignore(x => x.CanAuthenticate);

        var session = modelBuilder.Entity<AuthenticationSession>();

        session.HasKey(x => x.Id);

        session.HasOne(x => x.Account)
            .WithMany()
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
