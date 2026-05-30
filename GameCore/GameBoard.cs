namespace TicTac
{
    public class GameBoard
    {
        private char[] _cells;

        public GameBoard()
        {
            _cells = new char[9];
            for (int i = 0; i < 9; i++)
                _cells[i] = ' ';
        }

        public char GetCell(int index) => _cells[index];

        public bool IsCellEmpty(int index) => _cells[index] == ' ';

        public bool PlaceMarker(int index, char marker)
        {
            if (index < 0 || index > 8 || !IsCellEmpty(index))
                return false;
            _cells[index] = marker;
            return true;
        }

        public bool IsFull()
        {
            foreach (var c in _cells)
                if (c == ' ') return false;
            return true;
        }

        public char CheckWinner()
        {
            int[][] lines = new int[][]
            {
            new[] {0,1,2}, new[] {3,4,5}, new[] {6,7,8},
            new[] {0,3,6}, new[] {1,4,7}, new[] {2,5,8},
            new[] {0,4,8}, new[] {2,4,6}
            };

            foreach (var line in lines)
            {
                if (_cells[line[0]] != ' ' &&
                    _cells[line[0]] == _cells[line[1]] &&
                    _cells[line[1]] == _cells[line[2]])
                    return _cells[line[0]];
            }
            return ' ';
        }

        public void Display(int cursorIndex, bool showCursor)
        {
            Console.WriteLine();
            for (int row = 0; row < 3; row++)
            {
                Console.Write("  ");
                for (int col = 0; col < 3; col++)
                {
                    int idx = row * 3 + col;
                    char cell = _cells[idx];
                    string display = cell == ' ' ? (idx + 1).ToString() : cell.ToString();

                    if (showCursor && idx == cursorIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write($"[{display}]");
                        Console.ResetColor();
                    }
                    else if (cell == 'X')
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($" {display} ");
                        Console.ResetColor();
                    }
                    else if (cell == 'O')
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write($" {display} ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write($" {display} ");
                        Console.ResetColor();
                    }

                    if (col < 2)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("|");
                        Console.ResetColor();
                    }
                }
                Console.WriteLine();

                if (row < 2)
                {
                    Console.Write("  ");
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("-----------");
                    Console.ResetColor();
                }
            }
            Console.WriteLine();
        }

        public void Reset()
        {
            for (int i = 0; i < 9; i++)
                _cells[i] = ' ';
        }
    }
}
