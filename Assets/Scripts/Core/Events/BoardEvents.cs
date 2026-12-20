namespace TTT.Core.Events
{
    public static class BoardEvents
    {   
        public class CellClickEvent : Event
        {
            public readonly Cell SelectedCell;
            public readonly float GlobalTime;

            public CellClickEvent(Cell cell, float globalTime)
            {
                SelectedCell = cell;
                GlobalTime = globalTime;
            }
        }
    }
}
