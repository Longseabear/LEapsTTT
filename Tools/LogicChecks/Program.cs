using System;
using System.Collections.Generic;
using TTT.Simulation;

internal static class Program
{
    private static int Main()
    {
        var tests = new Action[]
        {
            TaskOrder, WaitForDueStep, CancelAndRepeat, ClearPendingWork,
            ChildRegistration, StableFrame
        };
        foreach (var test in tests)
        {
            try { test(); Console.WriteLine($"PASS {test.Method.Name}"); }
            catch (Exception e) { Console.Error.WriteLine($"FAIL {test.Method.Name}: {e}"); return 1; }
        }
        return 0;
    }

    private static void TaskOrder()
    {
        var scheduler = new StepScheduler();
        string trace = "";
        scheduler.Enqueue(new StepEventTask(1, () => trace += "A"));
        scheduler.Enqueue(new StepEventTask(1, () => trace += "B"));
        scheduler.Enqueue(new Command(() => trace += "C"), 1);
        scheduler.Enqueue(new Command(() => trace += "D"), 1);
        scheduler.Run(1);
        Equal("BACD", trace);
    }

    private static void WaitForDueStep()
    {
        var scheduler = new StepScheduler();
        int count = 0;
        scheduler.Enqueue(new StepEventTask(4, () => scheduler.Enqueue(new Command(() => count++), 4)));
        scheduler.Run(3);
        Equal(0, count);
        scheduler.Run(4);
        Equal(1, count);
    }

    private static void CancelAndRepeat()
    {
        var scheduler = new StepScheduler();
        int count = 0;
        scheduler.Enqueue(new StepEventTask(0, () => count += 10) { Expired = true });
        scheduler.Enqueue(new Command(() => count++, 2), 0);
        scheduler.Run(0);
        Equal(1, count);
        scheduler.Run(1);
        scheduler.Run(2);
        Equal(2, count);
    }

    private static void ClearPendingWork()
    {
        var scheduler = new StepScheduler();
        int count = 0;
        scheduler.Enqueue(new StepEventTask(5, () => count++));
        scheduler.Enqueue(new Command(() => count++), 5);
        scheduler.Clear();
        scheduler.Run(5);
        Equal(0, count);
    }

    private static void ChildRegistration()
    {
        var group = new SimulationGroup();
        int count = 0;
        var child = new Participant(() => count++);
        Participant parent = null;
        parent = new Participant(() => { group.Remove(parent); group.Add(child); });
        group.Add(parent);
        group.Run();
        Equal(0, count);
        group.Run();
        Equal(1, count);
    }

    private static void StableFrame()
    {
        var group = new SimulationGroup();
        int count = 0;
        var member = new Participant(() => count++);
        group.Add(member);
        group.Add(member);
        group.Run();
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1000; i++) group.Run();
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Equal(1001, count);
        Equal(0L, allocated);
        member.IsPlaying = false;
        group.Run();
        member.IsPlaying = true;
        group.Run();
        Equal(1001, count);
    }

    private static void Equal<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new InvalidOperationException($"Expected {expected}, got {actual}");
    }

    private class Participant : ISimulationable
    {
        private readonly Action _simulate;
        public bool IsPlaying { get; set; } = true;
        public Participant(Action simulate) => _simulate = simulate;
        public void Simulate() => _simulate();
    }

    private class Command : IStepAction
    {
        private readonly Action _execute;
        private int _remaining;
        public Command(Action execute, int times = 1) { _execute = execute; _remaining = times; }
        public void Execute() { _execute(); _remaining--; }
        public bool IsFinish() => _remaining == 0;
    }
}
