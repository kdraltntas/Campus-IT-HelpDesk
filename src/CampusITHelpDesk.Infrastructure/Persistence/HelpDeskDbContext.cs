using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.Infrastructure.Persistence;

public sealed class HelpDeskDbContext(
    DbContextOptions<HelpDeskDbContext> options)
    : DbContext(options)
{
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();

    public DbSet<AuthenticationSession> AuthenticationSessions =>
        Set<AuthenticationSession>();

    public DbSet<Ticket> Tickets => Set<Ticket>();

    public DbSet<TicketHistoryEntry> TicketHistoryEntries =>
        Set<TicketHistoryEntry>();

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

        var ticket = modelBuilder.Entity<Ticket>();

        ticket.HasKey(x => x.Id);

        ticket.Property(x => x.Title)
            .HasMaxLength(TicketInputValidator.MaximumTitleLength)
            .IsRequired();

        ticket.Property(x => x.Description)
            .HasMaxLength(TicketInputValidator.MaximumDescriptionLength)
            .IsRequired();

        ticket.Property(x => x.Location)
            .HasMaxLength(TicketInputValidator.MaximumLocationLength)
            .IsRequired();

        ticket.Property(x => x.Category)
            .HasConversion<string>()
            .IsRequired();

        ticket.Property(x => x.Impact)
            .HasConversion<string>()
            .IsRequired();

        ticket.Property(x => x.Priority)
            .HasConversion<string>()
            .IsRequired();

        ticket.Property(x => x.Status)
            .HasConversion<string>()
            .IsRequired();

        ticket.Property(x => x.Version)
            .IsConcurrencyToken();

        ticket.HasOne<UserAccount>()
            .WithMany()
            .HasForeignKey(x => x.RequesterId)
            .OnDelete(DeleteBehavior.Restrict);

        ticket.HasOne<UserAccount>()
            .WithMany()
            .HasForeignKey(x => x.TechnicianId)
            .OnDelete(DeleteBehavior.Restrict);

        var history = modelBuilder.Entity<TicketHistoryEntry>();

        history.HasKey(x => x.Id);

        history.ToTable("TicketHistoryEntries", table => table.HasCheckConstraint(
            "CK_TicketHistoryEntries_Actor",
            "(OperationType = 'AutoCloseTicket' AND ActorId IS NULL) OR " +
            "(OperationType <> 'AutoCloseTicket' AND ActorId IS NOT NULL AND " +
            "lower(ActorId) <> '00000000-0000-0000-0000-000000000000')"));

        history.Property(x => x.OperationType)
            .IsRequired();

        history.HasOne<Ticket>()
            .WithMany()
            .HasForeignKey(x => x.TicketId)
            .OnDelete(DeleteBehavior.Restrict);

        history.HasOne<UserAccount>()
            .WithMany()
            .HasForeignKey(x => x.ActorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
