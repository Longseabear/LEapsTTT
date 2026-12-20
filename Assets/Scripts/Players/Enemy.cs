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
            if (p < 0.7f) return SimpleAttackMeasure;
            return Skills[UnityEngine.Random.Range(0, Skills.Length-1)];
        }
    }
}
