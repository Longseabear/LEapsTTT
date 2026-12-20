using System;
using System.Collections.Generic;
using TTT.Actions;
using TTT.Common;
using TTT.Players;
using TTT.Rhythms;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TTT.Measures
{
    [Serializable]
    public class MeasureRuntimeData
    {
        public Player Attacker;
        public Player Defender;
        public int Generation;
        public long Identifier;

        public MeasureRuntimeData(Player attacker, Player defender)
        {
            Attacker = attacker;
            Defender = defender;
        }

        public MeasureRuntimeData(MeasureRuntimeData rhs)
        {
            Attacker = rhs.Attacker;
            Defender = rhs.Defender;
            Generation = rhs.Generation;
        }

        public void Setup(long MeasureID)
        {
            var generation = TTTRandom.SeedBasedRandom(MeasureID).NextInt(0, 1000000);
            Generation = generation;
        }

        public virtual void Next()
        {
            Generation++;
        }

        public virtual MeasureRuntimeData Clone()
        {
            return new MeasureRuntimeData(this);
        }
    }
}
