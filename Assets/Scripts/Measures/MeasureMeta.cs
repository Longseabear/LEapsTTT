using System;
using UnityEngine;

namespace TTT.Measures
{
    [Serializable]
    public class MeasureMeta : ScriptableObject
    {
        [SerializeReference] public Measure MeasurePrefab;
        public string MeasureName;
        public float MeasureStartPoint;
        public long Identifier;

        public MeasureMeta()
        {
        }
        public MeasureMeta(MeasureMeta node)
        {
        }
        public virtual Measure Build()
        {
            var measure = Instantiate(MeasurePrefab);
            measure.name = MeasureName;
            measure.Setup(this);
            measure.gameObject.SetActive(true);
            measure.gameObject.SetActive(false);
            return measure;
        }
    }

}
