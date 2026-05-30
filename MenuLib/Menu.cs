using TicTac;

namespace MenuLib;
public struct Option
{
    public string Key { get; }
    public string Value { get; }
    public Option(string key, string value)
    {
        Key = key;
        Value = value;
    }
}
public abstract class Menu
{
    public string Title { get; }
    private Option[] _options;
    private int _optionIndex;

    public Menu(string title)
    {
        Title = title;
    }

    protected void ConfigureOptionSize(int count)
    {
        _options = new Option[count];
        _optionIndex = 0;
    }

    protected void AddOption(string key, string value)
    {
        _options[_optionIndex++] = new Option(key, value);
    }

    private bool ContainsOption(string key)
    {
        if (_options == null) return false;
        foreach (var o in _options)
            if (o.Key == key) return true;
        return false;
    }

    public void Display()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"=== {Title} ===");
        Console.ResetColor();
        Console.WriteLine();

        if (_options != null)
            foreach (var o in _options)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write($"  {o.Key} ");
                Console.ResetColor();
                Console.WriteLine($"- {o.Value}");
            }

        InternalDisplay();

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  'back' - go back    'exit' - quit");
        Console.ResetColor();
    }

    protected virtual void InternalDisplay() { }

    public NavigationResult ExecuteOption(string option)
    {
        if (option == "back") return NavigationResult.Back();
        if (option == "exit") return NavigationResult.Exit();

        if (ContainsOption(option))
        {
            Console.Clear();
            return HandleOption(option);
        }

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("  Invalid option. Press any key...");
        Console.ResetColor();
        Console.ReadKey(true);
        return NavigationResult.None();
    }

    protected abstract NavigationResult HandleOption(string option);
}