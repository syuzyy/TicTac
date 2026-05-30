using TicTac;
using MenuLib;
namespace TicTac.MenuImplementation;


public class AboutMenu : Menu
{
    public AboutMenu() : base("About")
    {
    }

    protected override void InternalDisplay()
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  Tic Tac Toe — Console Edition");
        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine("  Developer : Your Name");
        Console.WriteLine("  Course    : C# / OOP");
        Console.WriteLine("  Year      : 2025");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  Built with MenuLib navigation framework.");
        Console.ResetColor();
    }

    protected override NavigationResult HandleOption(string option)
    {
        return NavigationResult.None();
    }
}
