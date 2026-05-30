using TicTac;
using MenuLib;

namespace TicTac.MenuImplementation;
public class GameModeMenu : Menu
{
    public GameModeMenu() : base("Choose Game Mode")
    {
        ConfigureOptionSize(2);
        AddOption("1", "Player vs Player");
        AddOption("2", "Player vs Computer");
    }

    protected override NavigationResult HandleOption(string option)
    {
        bool vsComputer = option == "2";
        return NavigationResult.GoTo(new MarkerSelectMenu(vsComputer));
    }
}
