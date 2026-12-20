using System;
using TTT.System;

namespace TTT.Common
{
    public struct TTTRandom
    {
        private readonly long _seed;

        public TTTRandom(long seed)
        {
            _seed = seed;
        }
        public TTTRandom(long id, long someVarianceData)
        {
            _seed = id ^ someVarianceData;
        }

        public static TTTRandom StepBasedRandom(long id)
        {
            return new TTTRandom(id ^ UltimateSimulationManager.Instance.GlobalStep);
        }

        public static TTTRandom SeedBasedRandom(long seed)
        {
            return new TTTRandom(seed);
        }

        public float NextFloat()
        {
            long hash = (_seed * 6364136223846793005L + 1442695040888963407L) & 0xFFFFFFFFFFFFL;
            return (float)(hash % 10000) / 10000f; // 0.0 ~ 1.0 범위
        }

        public int NextInt(int min, int max)
        {
            if (min >= max) throw new ArgumentException("min must be less than max");

            long hash = (_seed * 6364136223846793005L + 1442695040888963407L) & 0xFFFFFFFFFFFFL;
            return (int)(hash % (max - min)) + min;
        }
    }
}