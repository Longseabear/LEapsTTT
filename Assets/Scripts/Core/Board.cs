using System;
using System.Collections.Generic;
using System.Linq;
using TTT.Core.Events;
using UnityEngine;

namespace TTT.Core
{
    [Serializable]
    public class Board : ISubscriber<CellEvents.OnMouseDownCell>
    {
        public static readonly Vector2Int BoardMaxSize = new Vector2Int(5, 5);
        public static readonly Vector2Int CenterPivot = BoardMaxSize / 2;
        public static readonly Vector2Int InitialOpened = new Vector2Int(3, 3);
        private readonly Cell[,] _cells = new Cell[BoardMaxSize.y, BoardMaxSize.x];
        private readonly List<Cell[]> _lines = new List<Cell[]>();
        private readonly List<Cell> _lineBuffer = new List<Cell>(BoardMaxSize.x);

        public Publisher<CellEvents.OnMouseDownCell> CellClickEvent { get; } = new Publisher<CellEvents.OnMouseDownCell>();
        public Cell this[int y, int x] => _cells[y + CenterPivot.y, x + CenterPivot.x];
        public Cell this[Vector2Int index] => this[index.y, index.x];

        public Board()
        {
            foreach (int y in GetY())
            foreach (int x in GetX())
            {
                var cell = new Cell(new Vector2Int(x, y))
                {
                    IsEnabled = Math.Abs(x) <= InitialOpened.x / 2 && Math.Abs(y) <= InitialOpened.y / 2
                };
                _cells[y + CenterPivot.y, x + CenterPivot.x] = cell;
                cell.MouseEvents.OnMouseDown.Subscribe(this);
            }

            // Cache geometry only. Cell ownership and the enabled area change during play.
            foreach (int y in GetY()) _lines.Add(Line(y, -CenterPivot.x, 0, 1));
            foreach (int x in GetX()) _lines.Add(Line(-CenterPivot.y, x, 1, 0));
            for (int b = 1 - BoardMaxSize.x; b <= 0; b++) _lines.Add(Line(CenterPivot.y, b, -1, 1));
            for (int b = 0; b < BoardMaxSize.x; b++) _lines.Add(Line(CenterPivot.y, b, -1, -1));
        }

        private Cell[] Line(int y, int x, int dy, int dx)
        {
            var line = new List<Cell>(BoardMaxSize.x);
            for (int i = 0; i < BoardMaxSize.x; i++, y += dy, x += dx)
                if (IsValidIndex(y, x)) line.Add(this[y, x]);
            return line.ToArray();
        }

        public IEnumerable<int> GetX() => Enumerable.Range(-CenterPivot.x, BoardMaxSize.x);
        public IEnumerable<int> GetY() => Enumerable.Range(-CenterPivot.y, BoardMaxSize.y);
        public IEnumerable<Cell> GetAllCell()
        {
            foreach (var cell in _cells) yield return cell;
        }

        public void Recieve(CellEvents.OnMouseDownCell data) => CellClickEvent.Notify(data);

        public bool IsValidIndex(Vector2Int pos) => IsValidIndex(pos.y, pos.x);
        public bool IsValidIndex(int y, int x) =>
            (uint)(y + CenterPivot.y) < BoardMaxSize.y && (uint)(x + CenterPivot.x) < BoardMaxSize.x;

        private IEnumerable<Cell> EnabledLine(int direction, int offset)
        {
            if ((uint)offset >= BoardMaxSize.x) yield break;
            foreach (var cell in _lines[direction * BoardMaxSize.x + offset])
                if (cell.IsEnabled) yield return cell;
        }

        public IEnumerable<Cell> GetActivatedHorizontalCells(int y) => EnabledLine(0, y + CenterPivot.y);
        public IEnumerable<Cell> GetActivatedVerticalCells(int x) => EnabledLine(1, x + CenterPivot.x);
        public IEnumerable<Cell> GetActivatedSlashCells(int b) => EnabledLine(2, b + BoardMaxSize.x - 1);
        public IEnumerable<Cell> GetActivatedBackSlashCells(int b) => EnabledLine(3, b);

        public bool TryGetWin(out GamePlayEvents.WinData result)
        {
            result = null;
            foreach (var line in _lines)
            {
                _lineBuffer.Clear();
                foreach (var cell in line)
                    if (cell.IsEnabled) _lineBuffer.Add(cell);

                int winner = _lineBuffer.GetWinner();
                if (winner <= 0) continue;
                result ??= new GamePlayEvents.WinData();
                result.WinPlayer = winner;
                result.Append(new List<Cell>(_lineBuffer));
            }
            return result != null;
        }

        public GamePlayEvents.WinData CheckFinish() =>
            TryGetWin(out var result) ? result : new GamePlayEvents.WinData();
    }
}
