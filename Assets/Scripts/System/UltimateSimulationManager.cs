using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using TTT.Actions;
using TTT.Assets.Scripts.Common;
using TTT.Measures;
using TTT.Players;
using TTT.Rhythms;
using TTT.Simulation;
using UnityEngine;
using Timer = TTT.Rhythms.Timer;

namespace TTT.System
{
    public struct TuningParameter
    {
        public float FirstRotationImpulseCoefficient;
    }

    [RequireComponent(typeof(Timer)), DefaultExecutionOrder(UpdateOrderConstant.SCRIPT_SIMULATOR_ORDER)]
    public class UltimateSimulationManager : MonoBehaviour
    {
        [Flags]
        public enum SimulationOptions
        {
            None = 0,
            Default = 1 << 0,
            AddNewMeasure = 1 << 1,
            FixedUpdateOn = 1 << 2,
            UpdateMeasure = 1 << 3,
            WinScene = FixedUpdateOn | UpdateMeasure,
            All = 0xff
        }

        public static UltimateSimulationManager Instance { get; private set; }
        public static TuningParameter Params => Instance.TuningParameter;
        [ShowInInspector] public TuningParameter TuningParameter;
        [ShowInInspector] public SimulationOptions Options = SimulationOptions.All;
        public List<MeasureMeta> DefaultMeasures = new();

        internal MatchSession Session { get; private set; }
        public Timer Timer { get; private set; }
        public ITimerable MainTimer => Timer;
        public MeasureRootTimer MeasureTimer => Session?.Clock;
        public MeasureRootTimer UnscaledMeasureTimer { get; } = new();
        public long GlobalStep => MeasureTimer?.Step ?? 0;
        public int ProcessedMeasure => Session?.MeasureIndex ?? 0;
        public Measure MainPlayingMeasure => Session?.Current;
        [ShowInInspector] public SimulationParam SimulationParam => Session?.Recording;
        [ShowInInspector] public bool IsPlaying { get; set; }
        private SimulationMode _previousMode;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Timer = GetComponent<Timer>();
            _previousMode = UnityEngine.Physics.simulationMode;
            UnityEngine.Physics.simulationMode = SimulationMode.Script;
        }

        private void OnDestroy()
        {
            if (Instance != this) return;
            UnityEngine.Physics.simulationMode = _previousMode;
            Instance = null;
        }

        internal void Initialize(Player first, Player second)
        {
            Timer.Reset();
            UnscaledMeasureTimer.Reset();
            Options = SimulationOptions.All;
            Session = new MatchSession(first, second);
            Session.Start(DefaultMeasures);
            IsPlaying = true;
        }

        internal void Clear()
        {
            IsPlaying = false;
            Session?.Dispose();
            Session = null;
            Options = SimulationOptions.All;
        }

        public void Register(ISimulationable item) => Session.Directors.Add(item);
        public void Unregister(ISimulationable item) => Session?.Directors.Remove(item);
        public void RegisterSimulationTimeLogic(ISimulationable item) => Session.BeforePhysics.Add(item);
        public void UnregisterSimulationTimeLogic(ISimulationable item) => Session?.BeforePhysics.Remove(item);
        public void RegisterStepEventTask(StepEventTask task) => Session.Scheduler.Enqueue(task);
        public void RegisterEvent(ActionEvent action) => Session.Schedule(action);

        private void FixedUpdate()
        {
            if ((Options & SimulationOptions.FixedUpdateOn) == 0) return;
            UnscaledMeasureTimer.AdvanceStep();
            if (!IsPlaying || Session == null) return;
            Session.FixedStep();
            UnityEngine.Physics.Simulate(Time.fixedDeltaTime);
        }

        private void Update()
        {
            UnscaledMeasureTimer.UpdateTick();
            UnscaledMeasureTimer.SetElappsedTime();
            if (!IsPlaying || Session == null || (Options & SimulationOptions.UpdateMeasure) == 0) return;
            Session.Update((Options & SimulationOptions.AddNewMeasure) != 0);
        }
    }
}
