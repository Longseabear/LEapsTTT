using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace TTT.Measures
{
    [Serializable, CreateAssetMenu(fileName = "Measure", menuName = "Measure/TimelineMeasure")]
    public class TimelineMeasureMeta : MeasureMeta
    {
        public TimelineAsset Assets;
        public DirectorWrapMode Mode;

        public TimelineMeasureMeta() { }
        public TimelineMeasureMeta(TimelineMeasureMeta node)
        {
            Assets = node.Assets;
            Mode = node.Mode;
        }
    }
}
