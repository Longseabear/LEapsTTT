using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TTT.Node;
using TTT.Players;
using TTT.Rhythms;
using TTT.System;
using TTT.System.LightweightSystems;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace TTT.Measures
{
    public class TimelineMeasure : Measure
    {
        public TimelineMeasureMeta Meta { get; private set; }
        public TimelineAsset Assets { get; private set; }
        public MeasureDirector _measureDirector { get; protected set; }
        public DirectorWrapMode Mode { get; protected set; }

        public override void Awake()
        {
            base.Awake();

            var ports = GetComponentsInChildren<LightweightSystemPort>();
            Components = new LightweightSystemComponent[ports.Length == 0 ? 0 : ports.Max(item => item.PortNum) + 1];
            foreach (var port in ports)
            {
                Components[port.PortNum] = port.GetComponent<LightweightSystemComponent>();
            }
            _measureDirector = GetComponent<MeasureDirector>();
        }

        public override void SetupInternal(MeasureMeta meta)
        {
            if (meta is not TimelineMeasureMeta) throw new NotImplementedException("Need timeline measure meta!");

            Meta = meta as TimelineMeasureMeta;
            Assets = Meta.Assets;
            Mode = Meta.Mode;

            if(_measureDirector == null)
            {
                _measureDirector = UltimatePrefabManager.Instance.Instantiate<MeasureDirector>();
            }
            _measureDirector.Setup(this, Assets);
            _measureDirector.PlayableDirector.extrapolationMode = Mode;
            _measureDirector.OnFinish += Release;
        }

        public sealed override void PlayInternal()
        {
            UltimateSimulationManager.Instance.Register(_measureDirector);
            OnPlayMetaDataSetup();
            _measureDirector.Play();
        }


        public virtual void OnPlayMetaDataSetup()
        {
        }
        public virtual void OnAwakeMEtaDataSetup()
        {
        }

        public override void UnregisterSimulation()
        {
        }

        public override void Release()
        {
            Kill();
        }

        public override void RegisterFlowNode(FlowNode node)
        {

        }

        public override void UnregisterFlowNode(FlowNode node)
        {

        }
        public override void OnNewGeneration()
        {

        }
    }
}
