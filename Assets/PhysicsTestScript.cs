using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using TMPro;
using TTT.Rhythms;
using UnityEngine;
using UnityEngine.PlayerLoop;

namespace TTT
{
    public struct RigidbodyInterpolationState
    {
        public Rigidbody rb;
        public Transform transform;
        public Vector3 preSimPosition;
        public Vector3 postSimPosition;
        public Quaternion preSimRotation;
        public Quaternion postSimRotation;
        public float InterpolationStartTick;
        public float InterpolationDeltaTick;

        public void reset()
        {
            preSimPosition = transform.position;
            postSimPosition = transform.position;
            preSimRotation = transform.rotation;
            postSimRotation = transform.rotation;
        }
    }
    public class PhysicsTestScript : MonoBehaviour
    {
        public Transform Object;
        public TextMeshProUGUI Text;

        public void Awake()
        {
            UnityEngine.Physics.simulationMode = SimulationMode.Script;
        }
        // Start is called before the first frame update
        void Start()
        {
            Timer = new MeasureRootTimer();
            Timer.Start();

            state.rb = Object.GetComponent<Rigidbody>();
            state.transform = Object.GetComponent<Rigidbody>().transform;

            var rb = Object.GetComponent<Rigidbody>();
            rb.Sleep();
            rb.position = Vector3.zero;
            rb.rotation = Quaternion.identity;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            Object.transform.position = Vector3.up * 3.5f;
            Object.transform.rotation = Quaternion.identity;
            UnityEngine.Physics.SyncTransforms();
            state.reset();
            Timer.Reset();
            accumulatedTime = 0;
            ScaledTime = 0;
            count = 0;
            rb.WakeUp();
            Object.GetComponent<Rigidbody>().AddForce(Vector3.down * Power, ForceMode.Impulse);
        }

        public int updateCount = 0;
        public int fixedUpdateCount = 0;


        [Range(0.02f, 5f)] // Slider 범위 설정 (0배속 ~ 5배속)
        [ShowInInspector] // Odin Inspector에 노출
        [OnValueChanged("UpdateTimeScale")]
        private float timeScale = 1f;

        MeasureRootTimer Timer;
        RigidbodyInterpolationState state;

        void UpdateTimeScale(float t)
        {
            Timer.SetTimeScale(t);
            Time.timeScale = Timer.TimeScale;
        }

        public float LastFixedUpdateTime = 0;

        public void FixedUpdate()
        {
            count++;

            act?.Invoke();

            state.transform.position = state.postSimPosition;
            state.transform.rotation = state.postSimRotation;

            state.preSimRotation = state.rb.rotation;
            state.preSimPosition = state.rb.position;
            state.InterpolationDeltaTick = 0.02f;
            state.InterpolationStartTick = Timer.ElapsedTime;

            Timer.UpdateTick();
            //Timer.UpdateTargetStep();
            UnityEngine.Physics.Simulate(0.02f);
            state.postSimPosition = state.rb.position;
            state.postSimRotation = state.rb.rotation;

            act = null;
            if (count <= 5) Debug.Log($"{count}: {state.preSimPosition}=>{state.rb.position} {state.rb.rotation}");
        }

        [Button]
        void TimeScaleMatching()
        {
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
        }

        int count = 0;
        [Button]
        public void TimeScaleZero()
        {
            Time.timeScale = 0;
        }

        public float Power =8f;

        public double ScaledTime = 0;
        public double accumulatedTime = 0;


        [OnValueChanged("InterpolationModeToggle")]
        public bool InterpolationMode = false;

        void InterpolationModeToggle()
        {
            if (InterpolationMode)
            {
                Object.GetComponent<Rigidbody>().interpolation = RigidbodyInterpolation.None;
            }
            else
            {
                Object.GetComponent<Rigidbody>().interpolation = RigidbodyInterpolation.Interpolate;
            }
        }

        public event Action act;

        // Update is called once per frame
        void Update()
        {
            //updateCount++;

            //accumulatedTime += Time.deltaTime * Timer.TimeScale;
            //while (accumulatedTime >= 0.02f)
            //{
            //    accumulatedTime -= 0.02f;
            //    Timer.UpdateTick();
            //    Timer.UpdateTargetStep();

            //    state.preSimRotation = state.rb.rotation;
            //    state.preSimPosition = state.rb.position;
            //    state.InterpolationDeltaTick = 0.02f;
            //    state.InterpolationStartTick = Timer.ElapsedTime;
            //    if (updateMode == 0) UnityEngine.Physics.Simulate(0.02f);
            //    else if (updateMode == 1) UnityEngine.Physics.Simulate(1f);
            //    else if (updateMode == 2) UnityEngine.Physics.Simulate(Time.fixedDeltaTime * Time.timeScale);
            //    else if (updateMode == 3) UnityEngine.Physics.Simulate(Time.fixedDeltaTime);
            //    state.postSimPosition = state.rb.position;
            //    state.postSimRotation = state.rb.rotation;

            //    if (Timer.CurrentStep < 5)
            //    {
            //        
            //    }
            //}

            //ScaledTime += Time.deltaTime * (double)Timer.TimeScale;
            //float t = (float)(Time.time - Time.fixedTime) / state.InterpolationDeltaTick;
            //if (InterpolationMode && count > 10)
            //{
            //    if(t <= 1)
            //    {
            //        state.transform.SetPositionAndRotation(
            //            Vector3.Lerp(state.preSimPosition, state.postSimPosition, t),
            //            Quaternion.Lerp(state.preSimRotation, state.postSimRotation, t)
            //            );
            //    }
            //}

            Text.text = $"{ScaledTime}\nUpdateCount: {updateCount}\tFixedUpdateCount: {fixedUpdateCount}\nTime: {Time.time}\tDeltaTime: {Time.deltaTime}\tFixedDeltaTime: {Time.fixedDeltaTime}\tUnscaledFixedDeltaTime: {Time.fixedUnscaledDeltaTime} TimeScale: {Time.timeScale}";
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                var rb = Object.GetComponent<Rigidbody>();
                rb.position = Vector3.zero;
                rb.rotation = Quaternion.identity;
                rb.velocity = Vector3.down * 8f;
                rb.angularVelocity = Vector3.zero;
                Object.transform.position = Vector3.up * 3.5f;
                Object.transform.rotation = Quaternion.identity;
                rb.MovePosition(rb.position);
                rb.MoveRotation(rb.rotation);

                state.reset();
                Timer.Reset();
                accumulatedTime = 0;
                ScaledTime = 0;
                count = 0;
            }
            else if(Input.GetKeyDown(KeyCode.Alpha2))
            {
                act += () =>
                {
                    var rb = Object.GetComponent<Rigidbody>();
                    rb.position = Vector3.zero;
                    rb.rotation = Quaternion.identity;
                    rb.velocity = Vector3.down * 8f;
                    rb.angularVelocity = Vector3.zero;
                    Object.transform.position = Vector3.up * 3.5f;
                    Object.transform.rotation = Quaternion.identity;
                    rb.MovePosition(rb.position);
                    rb.MoveRotation(rb.rotation);
                    state.reset();
                    Timer.Reset();
                    accumulatedTime = 0;
                    ScaledTime = 0;
                    count = 0;

                    Debug.Log("called reset!!!!!!!!!");
                };

                state.reset();
                Timer.Reset();
                accumulatedTime = 0;
                ScaledTime = 0;
                count = 0;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                act += () =>
                {
                    var rb = Object.GetComponent<Rigidbody>();
                    rb.position = Vector3.zero;
                    rb.rotation = Quaternion.identity;
                    rb.velocity = Vector3.down * 8f;
                    rb.angularVelocity = Vector3.zero;
                    Object.transform.position = Vector3.up * 3.5f;
                    Object.transform.rotation = Quaternion.identity;
                    rb.MovePosition(rb.position);
                    rb.MoveRotation(rb.rotation);
                    accumulatedTime = 0;
                    ScaledTime = 0;
                    count = 0;
                };

                state.reset();
                Timer.Reset();
            }

        }

        public int updateMode = 0;

        public List<Transform> transforms;


    }
}
