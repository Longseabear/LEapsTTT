using System.Collections.Generic;
using TTT.Common;
using TTT.System.LightweightSystems;
using UnityEngine;

namespace TTT.Measures
{
    public abstract class MeasureHelper : MonoBehaviour
    {
        public Measure Measure { get; private set; }
        public LightweightSystemComponent[] Components => Measure.Components;

        public void Awake()
        {
            Measure = GetComponent<Measure>();
        }

        // Warmup time에 한번
        public abstract void OnSetup();
        // Play
        public abstract void OnPlay();
        // 완전 끝났을 때
        public abstract void OnKilled();
        // 매 초기화 시
        public abstract void OnNewGeneration();

        public long Identifier => IdentifierHelper.GetIdentifier(Measure, GetType().Name);
    }
}
