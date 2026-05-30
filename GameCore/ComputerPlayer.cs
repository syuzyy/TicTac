namespace TicTac
{
    public class ComputerPlayer
    {
        private char _marker;
        private char _opponentMarker;

        public ComputerPlayer(char marker, char opponentMarker)
        {
            _marker = marker;
            _opponentMarker = opponentMarker;
        }

        public int GetMove(GameBoard board)
        {
            int move = FindBestMove(board, _marker);
            if (move != -1) return move;

            move = FindBestMove(board, _opponentMarker);
            if (move != -1) return move;

            if (board.IsCellEmpty(4)) return 4;

            int[] corners = { 0, 2, 6, 8 };
            foreach (var c in corners)
                if (board.IsCellEmpty(c)) return c;

            for (int i = 0; i < 9; i++)
                if (board.IsCellEmpty(i)) return i;

            return -1;
        }

        private int FindBestMove(GameBoard board, char marker)
        {
            int[][] lines = new int[][]
            {
            new[] {0,1,2}, new[] {3,4,5}, new[] {6,7,8},
            new[] {0,3,6}, new[] {1,4,7}, new[] {2,5,8},
            new[] {0,4,8}, new[] {2,4,6}
            };

            foreach (var line in lines)
            {
                int markerCount = 0, emptyIndex = -1;
                foreach (var idx in line)
                {
                    if (board.GetCell(idx) == marker) markerCount++;
                    else if (board.IsCellEmpty(idx)) emptyIndex = idx;
                }
                if (markerCount == 2 && emptyIndex != -1)
                    return emptyIndex;
            }
            return -1;
        }
    }
}
