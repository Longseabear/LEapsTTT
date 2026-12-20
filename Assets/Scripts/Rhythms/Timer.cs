using Sirenix.OdinInspector;
using System;
using TTT.Assets.Scripts.Common;
using TTT.Common;
using TTT.System;
using Unity.VisualScripting;
using UnityEngine;

namespace TTT.Rhythms
{
    public interface ITimerable
    {
        public float StartTime { get; set; }
        public float ElapsedTime { get; }
        public float TimeScale { get; }

        public string StringFormat()
        {
            TimeSpan timeSpan = TimeSpan.FromSeconds(ElapsedTime);

            string timeString = string.Format("{0:D2}:{1:D2}:{2:D2}.{3:D3}",
                timeSpan.Hours,
                timeSpan.Minutes,
                timeSpan.Seconds,
                timeSpan.Milliseconds);

            return timeString;
        }

        public ITimerable MakeSubTimer(float _startTime)
        {
            return new SubTimer(this, _startTime);
        }
    }

    [DefaultExecutionOrder(UpdateOrderConstant.SCRIPT_TIMER_ORDER)]
    public class Timer : MonoBehaviour, ITimerable
    {
        public float StartTime { get; set; }
        public float ElapsedTime { get; private set; }
        [ShowInInspector] public float TimeScale { get; set; } = 1.0f;
        
        private bool isPaused = false;

        public void Start()
        {
            StartTime = 0;
            ElapsedTime = 0;
            isPaused = false;
        }

        public void Update()
        {
            if (!isPaused)
            {
                ElapsedTime += Time.deltaTime * TimeScale;
            }
        }

        public void Pause()
        {
            isPaused = true;
        }

        public void Resume()
        {
            isPaused = false;
        }

        public void Reset()
        {
            StartTime = 0;
            ElapsedTime = 0;
            isPaused = false;
        }

        public override string ToString()
        {
            return (this as ITimerable).StringFormat();
        }

        public SubTimer MakeSubTimer(float deltaTime)
        {
            return new SubTimer(this, ElapsedTime + deltaTime);
        }
    }

    public class SubTimer : ITimerable
    {
        public float StartTime { get; set; }
        public float ElapsedTime => Timer.ElapsedTime - StartTime;
        public float TimeScale => Timer.TimeScale;
        public ITimerable Timer { get; set; }

        public SubTimer(ITimerable timer, float startTime)
        {
            Timer = timer;
            StartTime = startTime;
        }
        public override string ToString()
        {
            return (this as ITimerable).StringFormat();
        }
    }
    public class InstanceTimer : ITimerable
    {
        public float StartTime { get; set; }
        public float ElapsedTime => Timer.ElapsedTime - StartTime;
        public float TimeScale => Timer.TimeScale;
        public ITimerable Timer { get; private set; }

        public InstanceTimer(float deltaTime)
        {
            Timer = UltimateSimulationManager.Instance.Timer;
            StartTime = Timer.ElapsedTime + deltaTime;
        }
        public override string ToString()
        {
            return (this as ITimerable).StringFormat();
        }
    }

    public class MeasureTimer : ITimerable
    {
        public float StartTime {get; set;}
        public float ElapsedTime => Timer.ElapsedTime - StartTime;
        public float TimeScale => Timer.TimeScale;
        public MeasureRootTimer Timer { get; set; }

        public int Measure { get; private set; }
        public long Step => Timer.Step - StartStep;
        public long Tick => Timer.Tick - StartTick;

        public long GlobalStep => Timer.Step;

        public long MeasureToStep => Measure * MeasureRootTimer.MEASURE_TO_STEP;

        public long StartStep { get; private set; }
        public long StartTick { get; private set; }

        public MeasureTimer MakeSubMeasureTimer(float timeOffset)
        {
            var timer = new MeasureTimer(Timer, Measure);
            timer.StartTime += timeOffset;
            return timer;
        }

        public MeasureTimer(MeasureRootTimer timer)
        {
            Timer = timer;
            Measure = 0;

            StartTick = timer.Tick;
            StartStep = timer.Step;

            StartTime = timer.Step * MeasureRootTimer.STEP_TO_SECOND;
        }

        public MeasureTimer(MeasureRootTimer timer, int StartMeasureIndex)
        {
            Timer = timer;
            Measure = StartMeasureIndex;
            StartTime = Measure * MeasureRootTimer.MEASURE_TO_SECOND;

            StartTick = Measure * MeasureRootTimer.MEASURE_TO_TICK;
            StartStep = Measure * MeasureRootTimer.MEASURE_TO_STEP;
        }
        public override string ToString()
        {
            return (this as ITimerable).StringFormat();
        }
    }

    // Update가 되지 않는 timer (수동)
    public class MeasureRootTimer : ITimerable
    {
        // 1Tick    => 0.02 * 0.01초 => FixedDeltaTime 단계를 100개로 양자화 => Timesclae 0%~100%까지만 가능. 
        // 1Step    => 0.02초 (100 tick)
        // 1Measure => 2초 (100 step / 10000 tick)
        public const float TICK_TO_SECOND = 0.02f * 0.01f;
        public const float STEP_TO_SECOND = 0.02f;
        public const float MEASURE_TO_SECOND = 2;
        public const long MEASURE_TO_TICK = 10000;
        public const long MEASURE_TO_STEP = 100;
        public const long STEP_TO_TICK = 100;

        public float StartTime { get; set; }
        public float ElapsedTime { get; private set; }
        [ShowInInspector] public float TimeScale { get; private set; } = 1.0f;

        private bool isPaused = false;

        public long Tick { get; private set; } = 0;
        public long TickStep { get; private set; } = 100;
        public long LastTick { get; private set; } = 0;

        public float DeltaTime => (Tick - LastTick) * TICK_TO_SECOND;
        public long Step { get; private set; }
        public long LastStep => LastTick / STEP_TO_TICK;
        public long Measure => Step / 100;

        public void AdvanceStep()
        {
            Step++;
        }

        public void SetTimeScale(float t)
        {
            TickStep = (int)Mathf.Round(t * 100);
            TimeScale = TickStep / 100f;

            Time.timeScale = t;
        }

        public void Start()
        {
            StartTime = 0;
            isPaused = false;
            Step = 0;
            LastTick = 0;
            Tick = 0;
            ElapsedTime = 0;
        }

        // Warning: 반드시 Time.DetlaTime을 건드리면 안됨.
        public void UpdateTick()
        {
            LastTick = Tick;
            Tick = Step * STEP_TO_TICK + (long)Mathf.Round((Time.time - Time.fixedTime)/TICK_TO_SECOND);
        }
        public void SetElappsedTime()
        {
            ElapsedTime = (Step - 1) * STEP_TO_SECOND + Time.time - Time.fixedTime;
        }

        public void Pause()
        {
            isPaused = true;
        }

        public void Resume()
        {
            isPaused = false;
        }

        public void Reset()
        {
            StartTime = 0;
            Tick = 0;
            Step = 0;
            ElapsedTime = 0;
            LastTick = 0;
            isPaused = false;
        }

        public override string ToString()
        {
            return (this as ITimerable).StringFormat();
        }
    }
}