using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TTT
{
    public class TestParticleSystem : MonoBehaviour
    {
        public GameObject sprites;
        public ParticleSystem system;
        // Start is called before the first frame update
        void Start()
        {
            StartCoroutine(WaitForIt());
        }

        IEnumerator WaitForIt()
        {
            yield return new WaitForSeconds(1.0f);
            sprites.gameObject.SetActive(false);
            system.Emit(9999);
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
