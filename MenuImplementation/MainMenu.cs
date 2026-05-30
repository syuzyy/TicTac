using TicTac;
using MenuLib;

namespace TicTac.MenuImplementation;
public class MainMenu : Menu
{
    public MainMenu() : base("Main Menu")
    {
        ConfigureOptionSize(4);
        AddOption("1", "Play");
        AddOption("2", "Settings");
        AddOption("3", "About");
        AddOption("4", "Quit");
    }

    protected override void InternalDisplay()
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("  Logged in as: ");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(GameSession.Username);
        Console.ResetColor();
    }

    protected override NavigationResult HandleOption(string option)
    {
        return option switch
        {
            "1" => NavigationResult.GoTo(new GameModeMenu()),
            "2" => NavigationResult.GoTo(new SettingsMenu()),
            "3" => NavigationResult.GoTo(new AboutMenu()),
            "4" => NavigationResult.Exit(),
            _ => NavigationResult.None()
        };
    }
}
