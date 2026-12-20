

using UnityEngine;
using TTT.Core.Events;
using System;
using TTT.System;

namespace TTT.UIEvents
{
    public class PrefabManagerEvents
    {
        public class PrefabManagerEvent : TTT.Core.Events.Event
        {
            public Type MainType { get; private set; }
            public PrefabPoolable PrefabObject { get; private set; }
            public float EventOccurTime { get; private set; }

            public PrefabManagerEvent(PrefabPoolable prefabObject, float eventOccurTime)
            {
                MainType = prefabObject.GetType();

                PrefabObject = prefabObject;
                EventOccurTime = eventOccurTime;
            }
        }

        public class PrefabCreationEvent : PrefabManagerEvent { public PrefabCreationEvent(PrefabPoolable prefabObject, float eventOccurTime) : base(prefabObject, eventOccurTime) { } };
        public class PrefabInitializedEvent : PrefabManagerEvent { public PrefabInitializedEvent(PrefabPoolable prefabObject, float eventOccurTime) : base(prefabObject, eventOccurTime) { } };
        public class PrefabReleasedEvent : PrefabManagerEvent { public PrefabReleasedEvent(PrefabPoolable prefabObject, float eventOccurTime) : base(prefabObject, eventOccurTime) { } };
        public class PrefabDestoryedEvent : PrefabManagerEvent { public PrefabDestoryedEvent(PrefabPoolable prefabObject, float eventOccurTime) : base(prefabObject, eventOccurTime) { } };

    }
}