using Sirenix.OdinInspector;
using System.Collections.Generic;
using TTT.Core;
using UnityEngine;

namespace TTT.Map
{
    // Cell => UICell 쿼리 지원
    // Global point 좌표 => 가장 가까운 cell 좌표 지원
    public class UIBoard : MonoBehaviour
    {
        [SerializeField, ShowInInspector] public Board Board { get; private set; }

        public UICell CellPrefab;

        public Dictionary<Cell, UICell> CellToUICell { get; private set; }

        public float boardTopHeight;
        public Vector3 boardLeftBottom, boardRightTop;
        public Vector3 boardStride;

        [Button("Initialize")]
        public void Initialize()
        {
            // Create Cell Object
            var cellObject = this.transform.Find("Cells");
            if (cellObject != null)
            {
                if (Application.isPlaying) Destroy(cellObject.gameObject);
                else DestroyImmediate(cellObject.gameObject);
            }
            cellObject = new GameObject($"Cells").transform;
            cellObject.parent = this.transform;

            Board = new Board();
            CellToUICell = new Dictionary<Cell, UICell>();

            foreach (var y in Board.GetY())
            {
                foreach (var x in Board.GetX())
                {
                    var cell = Instantiate<UICell>(CellPrefab, new Vector3(x, CellPrefab.transform.position.y, y), Quaternion.identity, cellObject);
                    cell.Initialize(Board[y, x]);
                    cell.gameObject.name = $"Cell({y},{x})";
                    CellToUICell[Board[y, x]] = cell;

                }
            }

            UICell centerCell = CellToUICell[Board[0, 0]];
            var renderer = centerCell.GetComponent<Renderer>();
            Bounds bounds = renderer.bounds;

            Vector2Int leftBottomIndex = -Board.CenterPivot;
            Vector2Int rightTopIndex = Board.BoardMaxSize - Board.CenterPivot - new Vector2Int(1, 1);

            UICell lbCell = CellToUICell[Board[leftBottomIndex]];
            UICell rtCell = CellToUICell[Board[rightTopIndex]];

            boardLeftBottom = lbCell.transform.position + bounds.min;
            boardRightTop = rtCell.transform.position + bounds.max;

            boardTopHeight = boardLeftBottom.y = boardRightTop.y = centerCell.transform.position.y + bounds.max.y;
            boardStride = bounds.size;
            boardStride.y = 0;
        }

        public UICell GetNearnestUICell(Vector3 position)
        {
            Vector3 normalCoord = (position - boardLeftBottom);
            Vector2Int integerCoordinate = new Vector2Int((int)Mathf.Floor(normalCoord.x / boardStride.x), (int)Mathf.Floor(normalCoord.z / boardStride.z));
            var boardCoord = integerCoordinate - Board.CenterPivot;
            if (!Board.IsValidIndex(boardCoord)) return null;
            return CellToUICell.GetValueOrDefault(Board[boardCoord], null);
        }

        public void Start()
        {
            Initialize();
        }
    }
}
