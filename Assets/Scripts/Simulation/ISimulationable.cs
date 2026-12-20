using System;
using System.Diagnostics.Tracing;
using TTT.Rhythms;
using TTT.System;

namespace TTT.Simulation
{
    public class StepEventTask : IComparable<StepEventTask>
    {
        public bool Expired { get; set; }
        public long TargetStep { get; }
        public Action Task { get; }
        public int Order { get; set; }

        public StepEventTask(long targetStep, Action task)
        {
            TargetStep = targetStep;
            Task = task;
            Order = 0;
            Expired = false;
        }

        public static StepEventTask After(long step, Action task)
        {
            return new StepEventTask(UltimateSimulationManager.Instance.MeasureTimer.Step + step, task);
        }

        public int CompareTo(StepEventTask other)
        {
            int frameComparison = TargetStep.CompareTo(other.TargetStep);
            if (frameComparison == 0)
            {
                return other.Order.CompareTo(Order);
            }
            return frameComparison;
        }
    }

    public interface ISimulationable
    {
        //public ITimerable Timer { get; set; }
        public bool IsPlaying { get; }
        public void Simulate();
    }
}
