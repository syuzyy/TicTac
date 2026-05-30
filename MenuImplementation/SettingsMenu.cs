using TicTac;
using MenuLib;

namespace TicTac.MenuImplementation;
public class SettingsMenu : Menu
{
    public SettingsMenu() : base("Settings")
    {
        ConfigureOptionSize(1);
        AddOption("1", "Change username");
    }

    protected override void InternalDisplay()
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("  Current username: ");
        Console.ResetColor();
        Console.WriteLine(GameSession.Username);
    }

    protected override NavigationResult HandleOption(string option)
    {
        if (option == "1")
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Change Username ===");
            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"  Current: {GameSession.Username}\n  New username: ");
            Console.ResetColor();

            string? input = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(input))
            {
                GameSession.Username = input;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n  Username changed to: {GameSession.Username}");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n  Invalid username. No changes made.");
                Console.ResetColor();
            }
            Console.WriteLine("\n  Press any key to continue...");
            Console.ReadKey(true);
        }
        return NavigationResult.None();
    }
}
