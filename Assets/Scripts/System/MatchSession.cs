using System;
using System.Collections.Generic;
using TTT.Actions;
using TTT.Measures;
using TTT.Players;
using TTT.Rhythms;
using TTT.Simulation;
using UnityEngine;

namespace TTT.System
{
    // A session owns every measure it builds, including skills that were never selected.
    internal sealed class MatchSession : IDisposable
    {
        private readonly List<Measure> _ownedMeasures = new();
        public readonly MeasureRootTimer Clock = new();
        public readonly StepScheduler Scheduler = new();
        public readonly SimulationGroup BeforePhysics = new();
        public readonly SimulationGroup Directors = new();
        public readonly SimulationParam Recording;
        public Player Attacker { get; private set; }
        public Player Defender { get; private set; }
        public Measure Current { get; private set; }
        public int MeasureIndex { get; private set; }

        public MatchSession(Player first, Player second)
        {
            Attacker = first;
            Defender = second;
            Recording = new SimulationParam(first.Meta, second.Meta);
        }

        public void Start(IEnumerable<MeasureMeta> defaults)
        {
            Attacker.Initialize(1, Build);
            Defender.Initialize(2, Build);
            PlayTurn();
            foreach (var meta in defaults) Build(meta).Play(new MeasureTimer(Clock, 0));
        }

        private Measure Build(MeasureMeta meta)
        {
            var measure = meta.Build();
            _ownedMeasures.Add(measure);
            return measure;
        }

        private void PlayTurn()
        {
            Current = Attacker.EvaluateAttackMeasure();
            Current.SetNextRuntime(Attacker, Defender);
            Current.Play(new MeasureTimer(Clock, MeasureIndex));
        }

        public void Update(bool allowNewTurns)
        {
            Clock.UpdateTick();
            Clock.SetElappsedTime();
            int target = (int)(Clock.Tick / MeasureRootTimer.MEASURE_TO_TICK);
            if (MeasureIndex < target)
            {
                MeasureIndex++;
                if (allowNewTurns)
                {
                    (Attacker, Defender) = (Defender, Attacker);
                    PlayTurn();
                }
            }
            Directors.Run();
        }

        public void Schedule(ActionEvent action)
        {
            Recording.Events.Add(new SimualtionItem(Clock.Step, action));
            Scheduler.Enqueue(action, Clock.Step);
        }

        public void FixedStep()
        {
            BeforePhysics.Run();
            Scheduler.Run(Clock.Step);
            Clock.AdvanceStep();
        }

        public void Dispose()
        {
            Scheduler.Clear();
            foreach (var measure in _ownedMeasures)
            {
                if (measure == null) continue;
                if (measure.gameObject.activeSelf) measure.Kill();
                UnityEngine.Object.Destroy(measure.gameObject);
            }
            _ownedMeasures.Clear();
            foreach (var entry in Recording.Events) entry.Event.Cancle();
            Recording.Events.Clear();
        }
    }
}
