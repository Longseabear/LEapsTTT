using Sirenix.OdinInspector.Editor;
using UnityEngine;

namespace TTT.Skills
{
    public abstract class SkillMetaData : ScriptableObject
    {
        public string Name;
        public abstract SkillBase Instantiate();

        public abstract SkillBase.SkillParameter DefaultParameter { get; }
    }    
}