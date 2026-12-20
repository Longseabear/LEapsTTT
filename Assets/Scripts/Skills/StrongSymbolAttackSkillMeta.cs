using UnityEngine;

namespace TTT.Skills
{
    [CreateAssetMenu(fileName = "StrongSymbolAttackSkillMeta", menuName = "Skill")]
    public class StrongSymbolAttackSkillMeta : SkillMetaData
    {
        public StrongSymbolAttackSkill Prefab;
        public Vector3 DownSpeed = new Vector3(0, -10, 0);

        public override SkillBase.SkillParameter DefaultParameter => new StrongSymbolAttackSkill.Parameter();
        public override SkillBase Instantiate()
        {
            var item = Instantiate(Prefab) as StrongSymbolAttackSkill;
            item._FinalState.velocity = DownSpeed; 
            return item;
        }
    }
}