using System.Collections.Generic;

namespace TTT.Simulation
{
    // Small groups of directors. Snapshot once per tick so callbacks can register or remove nodes.
    public sealed class SimulationGroup
    {
        private readonly HashSet<ISimulationable> _members = new();
        private readonly List<ISimulationable> _frame = new();

        public void Add(ISimulationable item) => _members.Add(item);
        public void Remove(ISimulationable item) => _members.Remove(item);

        public void Run()
        {
            _frame.Clear();
            foreach (var item in _members) _frame.Add(item);
            foreach (var item in _frame)
            {
                if (!item.IsPlaying) _members.Remove(item);
                else if (_members.Contains(item)) item.Simulate();
            }
        }
    }
}
