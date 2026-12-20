using UnityEngine;

namespace TTT.Core.Events
{
    public static class CellEvents
    {
        public class OnMouseEnterCell : Event
        {
            public readonly Cell Cell;
            public readonly Vector2 MousePosition;
            public readonly float Time;
            public OnMouseEnterCell(Cell cell, Vector2 position, float time)
            {
                Cell = cell;
                MousePosition = position;
                Time = time;
            }
        }
        public class OnMouseExitCell : Event
        {
            public readonly Cell Cell;
            public readonly Vector2 MousePosition;
            public readonly float Time;
            public OnMouseExitCell(Cell cell, Vector2 position, float time)
            {
                Cell = cell;
                MousePosition = position;
                Time = time;
            }
        }
        public class OnMouseDownCell : Event
        {
            public readonly Cell Cell;
            public readonly Vector2 MousePosition;
            public readonly float Time;
            public OnMouseDownCell(Cell cell, Vector2 position, float time)
            {
                Cell = cell;
                MousePosition = position;
                Time = time;
            }
        }
    }
}
