using System;
using TTT.Measures;

namespace TTT.Players
{
    [Serializable]
    public class Enemy : Player
    {
        public Enemy(PlayerMeta playerMeta) : base(playerMeta)
        {
        }
        public override Measure EvaluateAttackMeasure()
        {
            float p = UnityEngine.Random.Range(0f, 1f);
            if (Skills.Length == 0 || p < 0.7f) return SimpleAttackMeasure;
            return Skills[UnityEngine.Random.Range(0, Skills.Length)];
        }
    }
}
