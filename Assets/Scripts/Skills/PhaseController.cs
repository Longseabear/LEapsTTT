using System.Collections.Generic;
using TTT.Common;
using TTT.Rhythms;

namespace TTT.Skills
{
    public class PhaseController
    {
        public MeasureTimer MeasureTimer { get; private set; }
        public List<(long Step, int Phase)> Phases { get; set; }
        private int CurrentPhaseIndex { get; set; } = 0;
        public PhaseController(MeasureTimer Timer) 
        {
            MeasureTimer = Timer;
            Phases = new List<(long Step, int Phase)>();
            CurrentPhaseIndex = 0;
        }

        public void Initialize(MeasureTimer Timer)
        {
            CurrentPhaseIndex = 0;
            MeasureTimer = Timer;
        }

        public void AddPhase(float t, int Phase)
        {
            Phases.Add((t.TimeToStep(), Phase));
        }
        public void Sort()
        {
            Phases.Sort();
        }
        public void SetPhase(long step, int Phase)
        {
            Phases.Add((step, Phase));
        }
        public void Reset()
        {
            CurrentPhaseIndex = 0;
        }
        public int GetPhase()
        {
            if (MeasureTimer == null) return 0;
            while(CurrentPhaseIndex + 1 < Phases.Count && Phases[CurrentPhaseIndex + 1].Step <= MeasureTimer.Step)
            {
                CurrentPhaseIndex++;
            }
            return Phases[CurrentPhaseIndex].Phase;
        }
    }
}