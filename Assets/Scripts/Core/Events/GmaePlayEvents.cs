using System.Collections.Generic;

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
                Cell latest = null;
                foreach (var line in WinningCells)
                foreach (var cell in line)
                    if (cell.AssignedPlayer == WinPlayer && (latest == null || cell.LastAssignedTime > latest.LastAssignedTime))
                        latest = cell;
                return latest;
            }
            public void Append(List<Cell> cells)
            {
                WinningCells.Add(cells);
            }
        }
    }
}
