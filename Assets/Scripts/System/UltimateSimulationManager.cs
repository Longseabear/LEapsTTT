using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TTT.Actions;
using TTT.Assets.Scripts.Common;
using TTT.Common;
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
        public static TuningParameter Params => UltimateSimulationManager.Instance.TuningParameter;

        [Flags]
        public enum SimulationOptions
        {
            None,
            Default = 1<<0, 
            AddNewMeasure = 1<<1,
            FixedUpdateOn = 1<<2,
            UpdateMeasure = 1<<3,

            WinScene = FixedUpdateOn | UpdateMeasure,
            All = 0xff
        }
        [ShowInInspector] public SimulationOptions Options = SimulationOptions.All;
        [ShowInInspector] public TuningParameter TuningParameter;
        public ITimerable MainTimer { get; set; }
        public MeasureRootTimer MeasureTimer { get; private set; }

        public long GlobalStep => MeasureTimer?.Step ?? 0;

        public MeasureRootTimer UnscaledMeasureTimer { get; private set; }
        public static UltimateSimulationManager Instance { get; private set; }

        public static float OneMeasureBaseTime = 2f;
        [ShowInInspector, ShowIf("@this.SimulationParam != null")] public SimulationParam SimulationParam { get; private set; }

        public List<MeasureMeta> DefaultMeasures = new List<MeasureMeta>();
        public Timer Timer { get; private set; }


        public int CurrentMeasureIndex => (int)(MeasureTimer.Tick / MeasureRootTimer.MEASURE_TO_TICK);
        public float MeasureStartTime => ProcessedMeasure * UltimateSimulationManager.OneMeasureBaseTime;
        public float NextMeasureStartTime => (ProcessedMeasure + 1) * UltimateSimulationManager.OneMeasureBaseTime;
        public int ProcessedMeasure = 0;
                
        public Measure MainPlayingMeasure;
        public Measure PendingMeasures;
        public HashSet<Measure> PlayedMeasure { get; private set; }
        
        // Simulation Addon
        public HashSet<ISimulationable> SimulatableInstance { get; private set; }
        public HashSet<ISimulationable> PreSimulationTimeLogics { get; private set; }


        public void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            UnityEngine.Physics.simulationMode = SimulationMode.Script;

            Timer = GetComponent<Timer>();
        }

        [Button("Set Default Simulation Param")]
        public void InitializeSimulationParam(PlayerMeta player, PlayerMeta enemy)
        {
            Timer.Reset();

            var GM = UltimateGamePlay.Instance;

            SimulationParam = new SimulationParam(player, enemy);
            SimulatableInstance = new HashSet<ISimulationable>();
            PreSimulationTimeLogics = new HashSet<ISimulationable>();
            ProcessedMeasure = 0;
        }
        public void Clear()
        {
            if (SimulationParam != null)
            {
                foreach(var item in SimulationParam.Events)
                {
                    item.Event.Cancle();
                }
            }

            MainPlayingMeasure = null;
            PendingMeasures = null;
            EventQueue = null;
            PreSimulationTimeLogics = null;

            if (PlayedMeasure != null)
            {
                foreach (var measure in PlayedMeasure) measure.Kill();
            }

            PlayedMeasure = null;
            MeasureTimer = null;
        }
       

        public void Initialize(Player player, Player player2)
        {
            Clear();

            InitializeSimulationParam(player.Meta, player2.Meta);

            MeasureTimer = new MeasureRootTimer();
            UnscaledMeasureTimer = new MeasureRootTimer();

            MainTimer = GetComponent<Timer>();
            PlayedMeasure = new HashSet<Measure>();
            StepEventTasks = new SortedSet<StepEventTask>();
            TargetStepTaskOrder = 0;

            UltimateGamePlay.Instance.Attacker = player;
            UltimateGamePlay.Instance.Defender = player2;
            UltimateGamePlay.Instance.Attacker.Initialize(1);
            UltimateGamePlay.Instance.Defender.Initialize(2);            

            EventQueue = new EventPriorityQueue();
            PendingMeasures = null;

            var targetMeasure = UltimateGamePlay.Instance.Attacker.EvaluateAttackMeasure();
            MainPlayingMeasure = targetMeasure.SetNextRuntime(player, player2).Item1;
            MainPlayingMeasure.Play(new MeasureTimer(MeasureTimer, 0));
            PlayedMeasure.Add(MainPlayingMeasure);
            UltimateGamePlay.Instance.CurrentMeasure = MainPlayingMeasure;

            
            foreach (var measureMeta in DefaultMeasures)
            {
                var measure = measureMeta.Build();
                measure.Play(new MeasureTimer(MeasureTimer, 0));
                PlayedMeasure.Add(measure);
            }

        }

        public void Register(ISimulationable simulationable)
        {
            SimulatableInstance.Add(simulationable);
        }
        public void Unregister(ISimulationable simulationable)
        {
            SimulatableInstance.Remove(simulationable);
        }

        // Measure 단위로 계속 진행되는 구조
        // Measure => Measure 생성 => ...
        // Measure Unit은 2s.. 

        public void OneFrameSimulation()
        {

            if (ProcessedMeasure < CurrentMeasureIndex)
            {
                // 평가 & 새로운 Measure 추가
                // 1) 이벤트가 없으면 플레이어 교대 후 선택
                ProcessedMeasure++;

                if (PendingMeasures != null)
                {
                    PlayedMeasure.Add(PendingMeasures);
                    MainPlayingMeasure = PendingMeasures;
                    PendingMeasures = null;
                }
                else
                {
                    if((Options & SimulationOptions.AddNewMeasure) != 0)
                    {
                        UltimateGamePlay.Instance.PlayerSwap();
                        var nextMeasure = UltimateGamePlay.Instance.Attacker.EvaluateAttackMeasure();
                        MainPlayingMeasure = nextMeasure.SetNextRuntime(UltimateGamePlay.Instance.Attacker, UltimateGamePlay.Instance.Defender).Item1;
                        MainPlayingMeasure.Play(new MeasureTimer(MeasureTimer, ProcessedMeasure));
                        PlayedMeasure.Add(MainPlayingMeasure);
                    }
                }
            }
            
            SimulatableInstance.RemoveWhere(s => !s.IsPlaying);
            foreach (var instance in SimulatableInstance) instance.Simulate();
        }

        [ShowInInspector]
        public bool IsPlaying { get; set; } = true;

        public EventPriorityQueue EventQueue;
        public SortedSet<StepEventTask> StepEventTasks;
        public int TargetStepTaskOrder = 0;


        public void RegisterEvent(ActionEvent action)
        {
            var item = (TargetStep: MeasureTimer.Step, Event: action);
            SimulationParam.Events.Add(new SimualtionItem(MeasureTimer.Step, action));
            EventQueue.Enqueue(item.Event, item.TargetStep);
        }

        public void RegisterStepEventTask(StepEventTask Event)
        {
            Event.Order = TargetStepTaskOrder++;
            StepEventTasks.Add(Event);
        }

        public void RegisterSimulationTimeLogic(ISimulationable @object)
        {
            PreSimulationTimeLogics.Add(@object);
        }
        public void UnregisterSimulationTimeLogic(ISimulationable @object)
        {
            PreSimulationTimeLogics.Remove(@object);
        }

        public void FixedUpdate()
        {
            if ((Options & SimulationOptions.FixedUpdateOn) == 0) return;

            UnscaledMeasureTimer.AdvanceStep();

            if (SimulationParam == null || !IsPlaying) return;

            // Fixed Update Logics
            PreSimulationTimeLogics.RemoveWhere(e => !e.IsPlaying);
            foreach (var instance in PreSimulationTimeLogics) instance.Simulate();

            // Target step task
            while (StepEventTasks.Count > 0 && StepEventTasks.Min.TargetStep <= MeasureTimer.Step)
            {
                var item = StepEventTasks.Min;
                StepEventTasks.Remove(item);

                if (!item.Expired)
                {
                    item.Task?.Invoke();
                }
            }

            while(EventQueue.Count > 0 && EventQueue.PeekPriority() <= MeasureTimer.Step)
            {
                var item = EventQueue.Dequeue();
                item.Event.Execute();

                Debug.Log($"Occur Event {item.Event.GetType().Name}");

                if (!item.Event.IsFinish())
                {
                    item.Priority++;
                    EventQueue.Enqueue(item);
                }
            }

            MeasureTimer.AdvanceStep();
            // Custom Simulation Step
            UnityEngine.Physics.Simulate(Time.fixedDeltaTime); // 0.02f 고정이어야 함
        }

        public void Update()
        {
            UnscaledMeasureTimer.UpdateTick();
            UnscaledMeasureTimer.SetElappsedTime();

            if (SimulationParam == null || !IsPlaying || (Options & SimulationOptions.UpdateMeasure) == 0) return;
            MeasureTimer.UpdateTick();
            MeasureTimer.SetElappsedTime();
            OneFrameSimulation();
            //UpdateCount++;
        }
    }
}
