using System.Collections.Generic;

namespace TTT.Core
{
    public static class BoardExtensions
    {
        public static int GetWinner(this List<Cell> cells)
        {
            if (cells.Count < 3) return 0;
            int player = cells[0].AssignedPlayer;
            if (player == 0) return 0;

            for (int i = 1; i < cells.Count; i++)
            {
                if (cells[i].AssignedPlayer != player) return 0;
            }
            return player;
        }
    }
}
