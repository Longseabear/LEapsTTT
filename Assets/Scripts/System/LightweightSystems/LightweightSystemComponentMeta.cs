using System.Collections.Generic;
using UnityEngine;
using static TTT.System.LightweightSystems.LightweightSystemComponent;

namespace TTT.System.LightweightSystems
{
    [CreateAssetMenu(fileName = "LightweightSystemMetaData", menuName = "LightweightSystemMetaData")]
    public class LightweightSystemComponentMeta : ScriptableObject
    {
        [SerializeField] public List<LightweightComponentItem> LightweightDataList = new List<LightweightComponentItem>();
    }
}