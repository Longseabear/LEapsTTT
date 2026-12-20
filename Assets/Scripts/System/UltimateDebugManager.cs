using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using TTT.Actions;
using TTT.Animations;
using TTT.GameObjects;
using TTT.Players;
using TTT.Rhythms;
using TTT.Simulation;
using TTT.Skills;
using UnityEngine;

namespace TTT.System
{
    public class UltimateDebugManager : MonoBehaviour
    {
        [Header("Instance")]
        [InfoBox("F1: ClearBoard", InfoMessageType.Info)]
        [ShowInInspector] public static UltimateDebugManager Instance;

        public Transform DebugSphere;

        public IRenderableObject RenderPlayable;

        public TextMeshProUGUI Text;
        public bool DebugTestMode = false;

        public Symbol symbolObject;

        public List<string> DebugString;

        [Range(0.02f, 4f), OnValueChanged("SetTimeScale")]
        public float DebugTimeScale = 1.0f;
        public void SetTimeScale(float timeScale)
        {
            UltimateSimulationManager.Instance.MeasureTimer?.SetTimeScale(Mathf.Clamp(timeScale, 0.02f, 4f));
        }

        public void Play(IRenderableObject renderObject = null)
        {
            if(renderObject != null)
            {
                RenderPlayable = renderObject;
            }

            if (RenderPlayable == null) return;

            if (RenderPlayable is InstanceAnimationBase AnimationPlayMode)
            {
                if (RenderPlayable.State == ObjectEntityState.IsKilled) AnimationPlayMode.Play(null);
                else RenderPlayable.ReleaseStart();
            }
            else if (RenderPlayable is SkillBase Skill)
            {
                if (RenderPlayable.State == ObjectEntityState.IsKilled)
                {
                    Skill.Setup();
                    Skill.Initialize(Skill.GetParameter);
                    Skill.Cast(new MeasureTimer(UltimateSimulationManager.Instance.UnscaledMeasureTimer));
                }
                else RenderPlayable.ReleaseStart();
            }
        }

        public void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            DebugString = new List<string>();
        }


        public int Count = 0;

        public void Update()
        {
            if (DebugTestMode)
            {
                var simule = UltimateSimulationManager.Instance;
                var timer = simule.UnscaledMeasureTimer;
                Text.text = $"UpdateCount: {Time.time}\tDeltaTime: {Time.deltaTime}\tFixedDeltaTime: {Time.fixedDeltaTime} TimeScale: {Time.timeScale}\n" +
                    $"Tick: {timer.Tick}/tTickStep: {timer.TickStep}";

                Text.text = string.Join("\n", DebugString); 
            }

            if (Input.GetKeyDown(KeyCode.F1))
            {
                UltimateGamePlay.Instance.ClearBoard();
            }else if (Input.GetKeyDown(KeyCode.F2))
            {
                UltimateSimulationManager.Instance.IsPlaying = !UltimateSimulationManager.Instance.IsPlaying;
            }
            else if (Input.GetKeyDown(KeyCode.Space) && RenderPlayable != null)
            {
                Play();
            }
            else if (Input.GetKeyDown(KeyCode.Tab))
            {
                DebugTestMode = !DebugTestMode;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                SetTimeScale(Time.timeScale - 0.1f);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                SetTimeScale(Time.timeScale + 0.1f);
            }
            else if (Input.GetKeyDown(KeyCode.F5))
            {
                var GM = UltimateGamePlay.Instance;
                UltimateGamePlay.Instance.NewGame(GM.GetPlayer(1), GM.GetPlayer(2));
            }
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                UltimateSimulationManager.Instance.Options = UltimateSimulationManager.SimulationOptions.Default;
            }
            else if (Input.GetKeyDown(KeyCode.F6))
            {
                var GM = UltimateGamePlay.Instance;
                UltimateGamePlay.Instance.ClearGame();
            }else if (Input.GetKeyDown(KeyCode.Z) && UltimateSimulationManager.Instance.IsPlaying)
            {
                var symbol = ObjectEntity.GetObject<Symbol>(123);
                if (symbol != null) symbol.Kill();
                UltimateSimulationManager.Instance.RegisterStepEventTask(new StepEventTask(UltimateSimulationManager.Instance.GlobalStep + 1, ()=> UltimateSimulationManager.Instance.RegisterEvent(new SimplePlaceActionEvent(123, 1, Vector3.up * 1.5f, 8))));
                Count = 0;
            }else if (Input.GetKeyDown(KeyCode.X))
            {
                var symbol = Instantiate(symbolObject);
                symbol.transform.position = Vector3.up * 1.5f;
                symbol.Rigidbody.velocity = Vector3.down * 8;
            }
        }

        public void FixedUpdate()
        {
            Count++;
            var symbol = ObjectEntity.GetObject<Symbol>(123);
            if(symbol != null && Count <= 10)
            {
                Debug.Log($"{Count}: {symbol.transform.position} {symbol.transform.rotation} {symbol.Rigidbody.transform.position} {symbol.Rigidbody.rotation}" +
                    $"{symbol.Rigidbody.velocity} {symbol.Rigidbody.angularVelocity} {symbol.Rigidbody.inertiaTensor} {symbol.Rigidbody.inertiaTensorRotation}");
            }
        }
    }

}
