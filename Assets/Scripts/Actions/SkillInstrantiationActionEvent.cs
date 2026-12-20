using System;
using TTT.Rhythms;
using TTT.Skills;
using TTT.System;
using UnityEngine;

namespace TTT.Actions
{
    public class SkillInstrantiationActionEvent : ActionEvent
    {
        public long SkillID;
        [SerializeReference] public SkillBase.SkillParameter Parameter;
        public SkillBase SkillBase { get; private set; } = null;

        public SkillInstrantiationActionEvent(long id, SkillBase.SkillParameter parameter)
        {
            SkillID = id;
            Parameter = parameter;
        }

        public override void Cancle()
        {
            SkillBase?.Kill();
        }

        public override void Execute()
        {
            MeasureTimer Timer = new MeasureTimer(UltimateSimulationManager.Instance.MeasureTimer);
            SkillBase = UltimateSkillManager.Instance.Get(SkillID);
            SkillBase.SetDefault();
            SkillBase.Initialize(Parameter);
            SkillBase.Cast(Timer);
        }
    }
}
