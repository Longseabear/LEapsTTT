using Sirenix.OdinInspector;
using System;
using TTT.Rhythms;
using TTT.System;
using UnityEngine;

namespace TTT.Skills
{
    [Flags]
    public enum ControllSections
    {
        None = 0,

        Render = 1<<0,
        Interaction = 1<<1,
        EventPublish = 1<<2,
        GameStateUpdate = 1<<3,

        All = 0xf,
    }

    public abstract class SkillBase : ObjectEntity
    {
        [Serializable]
        public abstract class SkillParameter
        {
            public abstract SkillParameter Clone();
        }

        public static ControllSections SkillControllSection = ControllSections.All;
        [ShowInInspector] public ObjectEntityState State { get; protected set; }
        public MeasureTimer Timer { get; protected set; }

        public abstract SkillParameter GetParameter { get; }

        // Meta: 는 없는걸로 하자. Prefab 자체가 Meta data
        // Init: (위치 같은 런타임에 달라지는 정보)
        // 시점이 중요한 event는 fixed logic에서 Timer에 맞게 처리해야 됨
        // 자신 없으면 이벤트로 만들어서 뿌려.
        // 스킬은 "참조 가능한 글로벌"만 사용해야 됨

        public void Setup()
        {
            gameObject.SetActive(false);
            SetupInternal();
        }

        public void Initialize(SkillParameter parameter)
        {
            State = ObjectEntityState.Idle;
            InitializeInternal(parameter);
        }

        public void SetDefault()
        {
            State = ObjectEntityState.Idle;
            transform.position = Vector3.zero; 
            transform.rotation = Quaternion.identity;
            SetDefaultInternal();
        }

        public void Cast(MeasureTimer timer) 
        {
            State = ObjectEntityState.IsPlaying;
            Timer = timer;
            gameObject.SetActive(true);
            CastInternal();
        }
        public void ReleaseStart()
        {
            State = ObjectEntityState.IsReleasing;
            ReleaseInternal();
        }

        public override void Kill()
        {
            if (State == ObjectEntityState.IsKilled) return;
            State = ObjectEntityState.IsKilled;
            KillInternal();
        }

        public abstract void SetupInternal();
        public abstract void InitializeInternal(SkillParameter parameter);
        public abstract void SetDefaultInternal();
        public abstract void KillInternal();
        public abstract void CastInternal();
        public abstract void ReleaseInternal();
    }
}
