using System.Collections.Generic;
using System.Linq;
using TTT.Core;

namespace TTT.Core.Events
{
    public class GamePlayEvents
    {
        public class WinData : Event
        {
            public int WinPlayer = 0;
            public List<List<Cell>> WinningCells { get; private set; } = new List<List<Cell>>();
            public Cell GetWinningCell()
            {
                return WinningCells.SelectMany(list => list).OrderByDescending(cell => cell.LastAssignedTime).FirstOrDefault();
            }
            public void Append(List<Cell> cells)
            {
                WinningCells.Add(cells);
            }
        }
    }
}
