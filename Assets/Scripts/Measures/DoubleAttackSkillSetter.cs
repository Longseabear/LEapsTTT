using System;
using System.Collections.Generic;
using System.Linq;
using TTT.Common;
using TTT.GameObjects;
using TTT.Skills;
using UnityEngine;

namespace TTT.Measures
{
    public class DoubleAttackSkillSetter : MeasureHelper
    {
        public List<UICellMeta> UICells = new List<UICellMeta>();
        public List<SkillMeta> SkillMetas = new List<SkillMeta>();

        public override void OnKilled()
        {
        }

        public override void OnNewGeneration()
        {
            foreach (var meta in SkillMetas) meta?.Unbind();
        }

        public override void OnPlay()
        {
        }

        public Action<MetadataComponent> BindSkillParameter(SkillMeta skillMeta, int port)
        {
            if (skillMeta.SkillBase is not StrongSymbolAttackSkill) throw new InvalidCastException("Need Strong symbol attack skill!");

            return (MetadataComponent component) =>
            {
                StrongSymbolAttackSkill.Parameter parameter = new StrongSymbolAttackSkill.Parameter();
                parameter.PlayerID = Measure.Runtime.Attacker.PlayerID;
                parameter.CreatedSymbolID = IdentifierHelper.GetIdentifier(Measure, port, Measure.Runtime.Generation);
                parameter.Position = (component as UICellMeta).TargetCell.transform.position;

                skillMeta.Bind(parameter);
            };
        }


        public override void OnSetup()
        {
            SkillMetas = Components.Select(component => component.GetMetaDataComponent<SkillMeta>()).ToList();
            UICells = Components.Select(component => component.GetMetaDataComponent<UICellMeta>()).ToList();

            for (int i = 0; i < SkillMetas.Count; i++) SkillMetas[i]?.WarmUp(Identifier + i); // Helper Identifier + Port

            for (int i=0; i<SkillMetas.Count; i++)
            {
                if (SkillMetas[i] == null || UICells[i] == null) continue;
                UICells[i].OnMetaDataReady += BindSkillParameter(SkillMetas[i], i);
            }
        }
    }
}
