using TTT.Rhythms;
using UnityEngine;

namespace TTT.Common
{
    public static class TimerExtension
    {
        public static long TimeToStep(this float t)
        {
            return (long)Mathf.Round(t / MeasureRootTimer.STEP_TO_SECOND);
        }


    }
}