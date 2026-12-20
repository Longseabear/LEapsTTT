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
            if (Cell.AssignedPlayer == 0) GetComponent<Renderer>().material.color = _originColor;
            else if (Cell.AssignedPlayer == 1) GetComponent<Renderer>().material.color = Color.red;
            else if (Cell.AssignedPlayer == 2) GetComponent<Renderer>().material.color = Color.blue;
        }
    }
}
