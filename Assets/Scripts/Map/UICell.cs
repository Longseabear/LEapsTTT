using Sirenix.OdinInspector;
using System;
using TTT.Core;
using TTT.GameObjects;
using TTT.System;
using UnityEngine;

namespace TTT.Map
{
    public class UICell : MonoBehaviour
    {
        [ShowInInspector] public Cell Cell { get; private set; }

        private Material _material { get; set; }

        private UltimateSimulationManager SM => UltimateSimulationManager.Instance;

        private Color _originColor;
        private int _lastPlayer = -1;

        public void Awake()
        {
            _material = GetComponent<Renderer>().material;
            _originColor = _material.color;
        }

        public void Initialize(Cell cell)
        {
            Cell = cell;
            gameObject.SetActive(Cell.IsEnabled);
        }

        void OnMouseEnter()
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Cell.OnMouseEnter(mousePosition, SM.MainTimer.ElapsedTime);
        }

        void OnMouseExit()
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Cell.OnMouseExit(mousePosition, SM.MainTimer.ElapsedTime);
        }

        void OnMouseDown()
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Cell.OnMouseDown(mousePosition, SM.MainTimer.ElapsedTime);
        }

        public void LateUpdate()
        {
            if (Cell == null || _lastPlayer == Cell.AssignedPlayer) return;
            _lastPlayer = Cell.AssignedPlayer;
            _material.color = _lastPlayer switch { 1 => Color.red, 2 => Color.blue, _ => _originColor };
        }
    }
}
