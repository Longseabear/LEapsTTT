using Sirenix.OdinInspector;
using UnityEngine;

namespace TTT.System
{
    public class UltimateRuleManager : MonoBehaviour
    {
        [Header("Instance")]
        [ShowInInspector] public static UltimateRuleManager Instance;

        public void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }
    }
}