using System;
using System.Collections.Generic;

namespace TTT.Simulation
{
    public interface IStepAction
    {
        void Execute();
        bool IsFinish();
    }

    public sealed class StepEventTask
    {
        public bool Expired { get; set; }
        public long TargetStep { get; }
        public Action Task { get; }

        public StepEventTask(long targetStep, Action task)
        {
            TargetStep = targetStep;
            Task = task ?? throw new ArgumentNullException(nameof(task));
        }
    }

    // One instance per match. Timing comes from the caller, never the Unity clock.
    public sealed class StepScheduler
    {
        private readonly SortedSet<(long Step, long Order, StepEventTask Task)> _tasks = new();
        private readonly SortedSet<(long Step, long Order, IStepAction Action)> _actions = new();
        private long _order;

        // Timeline callbacks historically run newest first on ties. Their actions run FIFO.
        public void Enqueue(StepEventTask task) => _tasks.Add((task.TargetStep, -_order++, task));
        public void Enqueue(IStepAction action, long step) => _actions.Add((step, _order++, action));

        public void Run(long step)
        {
            while (_tasks.Count != 0)
            {
                var next = _tasks.Min;
                if (next.Step > step) break;
                _tasks.Remove(next);
                if (!next.Task.Expired) next.Task.Task();
            }

            while (_actions.Count != 0)
            {
                var next = _actions.Min;
                if (next.Step > step) break;
                _actions.Remove(next);
                next.Action.Execute();
                if (!next.Action.IsFinish()) Enqueue(next.Action, step + 1);
            }
        }

        public void Clear()
        {
            _tasks.Clear();
            _actions.Clear();
        }
    }
}
