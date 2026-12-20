namespace TTT.Simulation
{
    public interface ISimulationable
    {
        bool IsPlaying { get; }
        void Simulate();
    }
}
