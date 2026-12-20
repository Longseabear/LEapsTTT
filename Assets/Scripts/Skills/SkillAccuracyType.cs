namespace TTT.Skills
{
    public interface ISkillAccuracy
    {
        public SkillAccuracyType GetAccuracy { get; }
    }
    public enum SkillAccuracyType
    {
        MISS_PHASE, OKEY_PHASE, COOL_PHASE, PERFECT_PHASE
    }
}