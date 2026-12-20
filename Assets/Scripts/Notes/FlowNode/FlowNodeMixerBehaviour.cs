using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace TTT.Notes.FlowNode
{
    public class FlowNodeMixerBehaviour : PlayableBehaviour
    {
        public bool PrePlayMode { get; set; } = true;

        // NOTE: This function is called at runtime and edit time.  Keep that in mind when setting the values of properties.
        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            if (!PrePlayMode) return;

            int inputCount = playable.GetInputCount();

            for (int i = 0; i < inputCount; i++)
            {
                float inputWeight = playable.GetInputWeight(i);
                ScriptPlayable<FlowNodeBehaviour> inputPlayable = (ScriptPlayable<FlowNodeBehaviour>)playable.GetInput(i);
                FlowNodeBehaviour input = inputPlayable.GetBehaviour();

                if (input == null || input.node == null || input.node.State != Node.FlowNode.NodeState.IDLE) continue;

                double currentTime = playable.GetTime();
                double startTime = input.node.StartTime;
                if (startTime - Time.maximumDeltaTime <= currentTime && currentTime <= startTime)
                {
                    input.node.OnEnterReady();
                }
            }

        }
    }

}
