using System;
using Event = TTT.Core.Events.Event;

namespace TTT.Actions
{

    [Serializable]
    public abstract class ActionEvent : Event, TTT.Simulation.IStepAction
    {
        public abstract void Execute();
        public abstract void Cancle();
        public virtual bool IsFinish() => true;
    }
}
