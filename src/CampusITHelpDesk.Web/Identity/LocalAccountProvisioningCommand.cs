using System.Text;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Infrastructure.Identity;

namespace CampusITHelpDesk.Web.Identity;

public static class LocalAccountProvisioningCommand
{
    public static async Task<int> RunAsync(
        IServiceProvider services)
    {
        if (Console.IsInputRedirected)
        {
            Console.Error.WriteLine(
                "An interactive terminal is required.");

            return 1;
        }

        Console.WriteLine(
            "Campus IT Help Desk - Local Account Setup");

        Console.Write("Username: ");
        var userName = Console.ReadLine()?.Trim();

        Console.Write("Display name: ");
        var displayName = Console.ReadLine()?.Trim();

        Console.Write(
            "Role (Requester/Technician/Coordinator): ");

        var role = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(userName) ||
            string.IsNullOrWhiteSpace(displayName) ||
            !OperationalRoles.IsSupported(role))
        {
            Console.Error.WriteLine(
                "Invalid account information.");

            return 1;
        }

        Console.Write("Password (hidden): ");
        var password = ReadPassword();

        Console.Write("Confirm password (hidden): ");
        var confirmation = ReadPassword();

        if (string.IsNullOrEmpty(password) ||
            password != confirmation)
        {
            Console.Error.WriteLine(
                "Passwords are empty or do not match.");

            return 1;
        }

        await using var scope = services.CreateAsyncScope();

        var provisioner = scope.ServiceProvider
            .GetRequiredService<LocalAccountProvisioner>();

        var created = await provisioner.CreateAsync(
            userName,
            displayName,
            role!,
            password);

        if (!created)
        {
            Console.Error.WriteLine(
                "Username already exists.");

            return 1;
        }

        Console.WriteLine(
            "Local account created successfully.");

        return 0;
    }

    private static string ReadPassword()
    {
        var buffer = new StringBuilder();

        while (true)
        {
            var key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();

                var password = buffer.ToString();

                buffer.Clear();

                return password;
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (buffer.Length > 0)
                {
                    buffer.Length--;
                }

                continue;
            }

            if (!char.IsControl(key.KeyChar))
            {
                buffer.Append(key.KeyChar);
            }
        }
    }
}
