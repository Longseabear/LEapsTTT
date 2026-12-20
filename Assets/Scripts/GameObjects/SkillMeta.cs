using Sirenix.OdinInspector;
using TTT.Rhythms;
using TTT.Skills;
using TTT.System;
using UnityEngine;

namespace TTT.GameObjects
{
    public class SkillMeta : MetadataComponent
    {
        public long Identifier { get; private set; }
        
        public SkillBase SkillBase;
        public bool NeedWarmup = false;

        [OnValueChanged("SetDefaultParameter")]
        public SkillPrefab SkillPrefab = SkillPrefab.Count;
        [SerializeReference] public SkillBase.SkillParameter Parameter;

        public void SetDefaultParameter()
        {
            Parameter = UltimateSkillManager.Instance.skillArray[(int)SkillPrefab].DefaultParameter;
        }

        public void Awake()
        {
            SkillBase = GetComponentInChildren<SkillBase>();
        }

        public void WarmUp(long SkillIdentifier)
        {
            Identifier = SkillIdentifier;
            if (NeedWarmup)
            {
                SkillBase = UltimateSkillManager.Instance.WarmUp(Identifier, SkillPrefab);
                SkillBase.transform.parent = transform;
            }
            else
            {
                SkillBase = UltimateSkillManager.Instance.WarmUp(Identifier, SkillBase);
            }
        }

        public void Unbind() => Parameter = null;

        public void Bind(SkillBase.SkillParameter param)
        {
            Parameter = param;
            OnDataReady();
        }

        public void Cast(MeasureTimer Timer)
        {
            SkillBase.Setup();
            SkillBase.Initialize(Parameter);
            SkillBase.Cast(Timer);
        }
    }
}
