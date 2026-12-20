using TTT.Measures;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace TTT.Notes
{
    public struct FlowNodeClipInfo
    {
        public FlowNodeClipInfo(Measure parentMeasure, Playable playable, TimelineClip timelineClip, MeasureDirector director)
        {
            ParentMeasure = parentMeasure;
            Playable = playable;
            TimelineClip = timelineClip;
            Director = director;
        }
        public Measure ParentMeasure { get; }
        public Playable Playable { get; }
        public TimelineClip TimelineClip { get; }
        public MeasureDirector Director { get; }
    }
}
