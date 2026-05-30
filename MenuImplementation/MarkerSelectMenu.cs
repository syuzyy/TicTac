using TicTac;
using MenuLib;

namespace TicTac.MenuImplementation;
public class MarkerSelectMenu : Menu
{
    private bool _vsComputer;

    public MarkerSelectMenu(bool vsComputer) : base("Choose Your Marker")
    {
        _vsComputer = vsComputer;
        ConfigureOptionSize(2);
        AddOption("1", "X  (goes first)");
        AddOption("2", "O  (goes second)");
    }

    protected override NavigationResult HandleOption(string option)
    {
        char marker = option == "1" ? 'X' : 'O';
        var scene = new GameScene(_vsComputer, marker);
        scene.Run();
        return NavigationResult.Back();
    }
}
