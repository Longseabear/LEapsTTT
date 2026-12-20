using Sirenix.OdinInspector;
using System;
using TTT.Core.Events;
using UnityEngine;

namespace TTT.Core
{
    [Serializable]
    public class Cell
    {
        [ShowInInspector] public bool IsAssigned => CellAssignedInfo != null;
        [ShowInInspector] public bool IsEnabled { get; set; } = false;

        // Cell Assigned Information
        public class CellAssignedInformation
        {
            public CellAssignedInformation(int player, float lastAssignedTime, GameObject symbolObject, int priority)
            {
                Player = player;
                LastAssignedTime = lastAssignedTime;
                SymbolObject = symbolObject;
                Priority = priority;
            }
            public int Player { get; private set; }

            public float LastAssignedTime { get; private set; }
            public GameObject SymbolObject { get; private set; }
            public int Priority { get; private set; }

        }

        public CellAssignedInformation CellAssignedInfo { private get; set; } = null;
        public int AssignedPlayer => CellAssignedInfo?.Player ?? 0;
        public float LastAssignedTime => CellAssignedInfo?.LastAssignedTime ?? -1;
        public GameObject AssignedObject => CellAssignedInfo?.SymbolObject ?? null;

        public class MouseEventPunlisher
        {
            public Publisher<CellEvents.OnMouseDownCell> OnMouseDown;
            public Publisher<CellEvents.OnMouseEnterCell> OnMouseEnter;
            public Publisher<CellEvents.OnMouseExitCell> OnMouseExit;
            public MouseEventPunlisher()
            {
                OnMouseDown = new Publisher<CellEvents.OnMouseDownCell>();
                OnMouseEnter = new Publisher<CellEvents.OnMouseEnterCell>();
                OnMouseExit = new Publisher<CellEvents.OnMouseExitCell>();
            }

            public void SubscribeAll(object instance)
            {
                if(instance is ISubscriber<CellEvents.OnMouseEnterCell> mouseEnterSubscriber)
                {
                    OnMouseEnter.Subscribe(mouseEnterSubscriber);
                }

                if (instance is ISubscriber<CellEvents.OnMouseDownCell> mouseDownSubscriber)
                {
                    OnMouseDown.Subscribe(mouseDownSubscriber);
                }

                if (instance is ISubscriber<CellEvents.OnMouseExitCell> mouseExitSubscriber)
                {
                    OnMouseExit.Subscribe(mouseExitSubscriber);
                }
            }
        }

        public MouseEventPunlisher MouseEvents { get; private set; }
        public Vector2Int Position { get; private set; }

        public Cell(Vector2Int position)
        {
            MouseEvents = new MouseEventPunlisher();

            CellAssignedInfo = null;
            IsEnabled = false;
            Position = position;
        }

        public void OnMouseEnter(Vector2 position, float eventtime)
        {
            MouseEvents.OnMouseEnter.Notify(new CellEvents.OnMouseEnterCell(this, position, eventtime));
        }

        public void OnMouseExit(Vector2 position, float eventtime)
        {
            MouseEvents.OnMouseExit.Notify(new CellEvents.OnMouseExitCell(this, position, eventtime));
        }

        public void OnMouseDown(Vector2 position, float eventtime)
        {
            MouseEvents.OnMouseDown.Notify(new CellEvents.OnMouseDownCell(this, position, eventtime));
        }
    }
}
