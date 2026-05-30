namespace TicTac
{
    public class GameScene
    {
        private GameBoard _board;
        private bool _vsComputer;
        private char _player1Marker;
        private char _player2Marker;
        private int _currentPlayer;
        private int _cursorIndex;
        private ComputerPlayer _computer;

        public GameScene(bool vsComputer, char player1Marker)
        {
            _board = new GameBoard();
            _vsComputer = vsComputer;
            _player1Marker = player1Marker;
            _player2Marker = player1Marker == 'X' ? 'O' : 'X';
            _currentPlayer = 1;
            _cursorIndex = 4;

            if (_vsComputer)
                _computer = new ComputerPlayer(_player2Marker, _player1Marker);
        }

        public void Run()
        {
            while (true)
            {
                Render();

                if (_board.CheckWinner() != ' ')
                {
                    ShowResult(_board.CheckWinner());
                    return;
                }

                if (_board.IsFull())
                {
                    ShowDraw();
                    return;
                }

                if (_vsComputer && _currentPlayer == 2)
                {
                    int move = _computer.GetMove(_board);
                    _board.PlaceMarker(move, _player2Marker);
                    _currentPlayer = 1;
                }
                else
                {
                    HandleInput();
                }
            }
        }

        private void Render()
        {
            Console.Clear();

            string p1Name = GameSession.Username;
            string p2Name = _vsComputer ? "Computer" : "Player2";
            char currentMarker = _currentPlayer == 1 ? _player1Marker : _player2Marker;
            string currentName = _currentPlayer == 1 ? p1Name : p2Name;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{p1Name} ({_player1Marker}) vs {p2Name} ({_player2Marker})");
            Console.ResetColor();

            _board.Display(_cursorIndex, showCursor: _currentPlayer == 1 || !_vsComputer);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Current Turn: {(_currentPlayer == 1 ? p1Name : p2Name)} ({currentMarker})");
            Console.ResetColor();
            Console.WriteLine("Use Arrow Keys ↑↓←→ to navigate, Enter to place " + currentMarker);
            Console.ResetColor();
        }

        private void HandleInput()
        {
            var key = Console.ReadKey(true);
            char marker = _currentPlayer == 1 ? _player1Marker : _player2Marker;

            switch (key.Key)
            {
                case ConsoleKey.UpArrow:
                    if (_cursorIndex >= 3) _cursorIndex -= 3;
                    break;
                case ConsoleKey.DownArrow:
                    if (_cursorIndex <= 5) _cursorIndex += 3;
                    break;
                case ConsoleKey.LeftArrow:
                    if (_cursorIndex % 3 != 0) _cursorIndex--;
                    break;
                case ConsoleKey.RightArrow:
                    if (_cursorIndex % 3 != 2) _cursorIndex++;
                    break;
                case ConsoleKey.Enter:
                    if (_board.PlaceMarker(_cursorIndex, marker))
                        _currentPlayer = _currentPlayer == 1 ? 2 : 1;
                    break;
            }
        }

        private void ShowResult(char winner)
        {
            Console.Clear();
            _board.Display(-1, false);

            string winnerName = winner == _player1Marker
                ? GameSession.Username
                : (_vsComputer ? "Computer" : "Player2");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  {winnerName} ({winner}) wins!");
            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  Press any key to return to menu...");
            Console.ResetColor();
            Console.ReadKey(true);
        }

        private void ShowDraw()
        {
            Console.Clear();
            _board.Display(-1, false);

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  It's a draw!");
            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  Press any key to return to menu...");
            Console.ResetColor();
            Console.ReadKey(true);
        }
    }
}