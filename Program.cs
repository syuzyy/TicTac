using TicTac.MenuImplementation;
using MenuLib;
namespace TicTac
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            AskUsername();
            var root = new MainMenu();
            MenuRunner.Run(root);
        }

        static void AskUsername()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("┌──────────────────────────┐");
                Console.WriteLine("│     Tic Tac Toe          │");
                Console.WriteLine("└──────────────────────────┘");
                Console.ResetColor();
                Console.WriteLine();
                Console.Write("  Enter your username: ");
                string? input = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    GameSession.Username = input;
                    return;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  Username cannot be empty. Press any key to try again...");
                Console.ResetColor();
                Console.ReadKey(true);
            }
        }
    }
}
