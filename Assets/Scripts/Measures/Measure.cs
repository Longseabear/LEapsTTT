using System;
using System.Collections.Generic;
using System.Linq;
using TTT.Actions;
using TTT.Common;
using TTT.Node;
using TTT.Players;
using TTT.Rhythms;
using TTT.System;
using TTT.System.LightweightSystems;
using UnityEngine;

namespace TTT.Measures
{


    // Measure와 Playable Director의 수명은 같음 (Measure = PlayableDirector = PlayableBehaviour 1:1매칭)
    // Measure는 한 단계에서 일어나는 모든 일의 총체
    [Serializable]
    public abstract partial class Measure : MonoBehaviour
    {
        public MeasureTimer Timer { get; protected set; }
        public string MeasureName { get; set; }
        public float MeasureStartPoint { get; protected set; } = 0.0f;
        public long IdentifierID { get; private set; }
        public LightweightSystemComponent[] Components { get; protected set; }
        public float LocalElapsedTime => Timer.ElapsedTime;
        public MeasureRuntimeData Runtime { get; private set; }

        public List<MeasureHelper> MeasureHelpers { get; private set; }

        public virtual void Awake()
        {
            MeasureHelpers = GetComponents<MeasureHelper>().ToList();
        }

        public LightweightSystemComponent ConnectPort(int port)
        {
            if(port < Components.Length) return Components[port];
            return null;
        }

        public void Setup(MeasureMeta meta)
        {
            IdentifierID = meta.Identifier == 0 ? IdentifierHelper.GetRandomIdentifier() : meta.Identifier;
            MeasureName = meta.MeasureName;
            MeasureStartPoint = meta.MeasureStartPoint;
            Runtime = new MeasureRuntimeData(null, null);
            Runtime.Setup(IdentifierID);

            // Meta data를 먼저 셋업
            MeasureHelpers.ForEach(item => item.OnSetup());
            SetupInternal(meta);
        }
        public abstract void SetupInternal(MeasureMeta meta);

        public abstract void PlayInternal();
        public void Play(ITimerable timer)
        {
            Timer = timer as MeasureTimer;
            gameObject.SetActive(true);

            // Play 전에 Meta data가 먼저 setup.
            MeasureHelpers.ForEach(item => item.OnPlay());
            PlayInternal();
        }

        public abstract void UnregisterSimulation();
        public abstract void Release();

        public void Kill()
        {
            MeasureHelpers.ForEach(item => item.OnKilled());
            KillInternal();
            gameObject.SetActive(false);
        }
        public virtual void KillInternal() { }
        public abstract void RegisterFlowNode(FlowNode node);
        public abstract void UnregisterFlowNode(FlowNode node);

        public abstract void OnNewGeneration();
        public virtual (Measure, MeasureRuntimeData) SetNextRuntime(Player attacker, Player defender)
        {
            Runtime = Runtime.Clone();
            Runtime.Attacker = attacker;
            Runtime.Defender = defender;
            Runtime.Next();

            OnNewGeneration();
            MeasureHelpers.ForEach(item => item.OnNewGeneration());
            return (this, Runtime);
        }
        public virtual void SetRuntime(MeasureRuntimeData data)
        {
            Runtime = data;
            OnNewGeneration();
        }

        public Simulation.StepEventTask RegisterStepEventTask(long target_step, Action @event)
        {
            var item = new Simulation.StepEventTask(Timer.MeasureToStep + target_step, @event);
            UltimateSimulationManager.Instance.RegisterStepEventTask(item);
            return item;
        }
        public Simulation.StepEventTask RegisterStepEventTask(long target_step, ActionEvent @event)
        {
            var item = new Simulation.StepEventTask(Timer.MeasureToStep + target_step, () =>
            {
                UltimateSimulationManager.Instance.RegisterEvent(@event);
            });
            UltimateSimulationManager.Instance.RegisterStepEventTask(item);
            return item;
        }
    }
}
