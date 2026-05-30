using TicTac;

namespace MenuLib;
public static class MenuRunner
{
    private static readonly MenuStack _stack = new MenuStack();

    public static void Run(Menu root)
    {
        _stack.Push(root);
        while (_stack.Count > 0)
        {
            var current = _stack.Peek();
            current.Display();
            Console.Write("\n  Select: ");
            var input = Console.ReadLine()?.Trim() ?? "";

            var result = current.ExecuteOption(input);
            switch (result.Type)
            {
                case NavigationResultType.None: break;
                case NavigationResultType.GoTo:
                    _stack.Push(result.Menu!);
                    break;
                case NavigationResultType.Wait:
                    Console.WriteLine("Waiting..., Press any key to continue...");
                    Console.ReadKey();
                    break;
                case NavigationResultType.Back:
                    if (_stack.Count > 1) _stack.Pop();
                    break;
                case NavigationResultType.Exit:
                    return;
            }
        }
    }
}
