using UnityEngine;

namespace TTT.Core.Events
{
    public static class MouseEvents
    {
        public struct MouseEvent
        {
            public Vector2 MousePositionScreen;
            public Vector3 MousePositionWorld;
            public float Time;
            public MouseEvent(Vector2 position, Vector3 hitPosition, float time)
            {
                MousePositionScreen = position;
                MousePositionWorld = hitPosition;
                Time = time;
            }
        }
        public class OnMouseDown : Event
        {
            public MouseEvent MouseEvent { get; private set; }

            public OnMouseDown(MouseEvent mouseEvent)
            {
                MouseEvent = mouseEvent;
            }
            public OnMouseDown(Vector2 position, Vector3 hitPosition, float time)
            {
                MouseEvent = new MouseEvent(position, hitPosition, time);
            }
        }
    }
}
