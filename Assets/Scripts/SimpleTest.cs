
using Cinemachine;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using TTT.Core;
using TTT.Node;
using TTT.Players;
using TTT.Rhythms;
using TTT.System;
using UnityEngine;
using UnityEngine.Assertions;
using ProgressBar = TTT.UI.ProgressBar;

namespace TTT
{
    class SimpleTest : MonoBehaviour
    {
        public TextMeshProUGUI Text;
        public ProgressBar ProgressBar;

        public PlayerMeta Player1Meta;
        public PlayerMeta Player2Meta;

        [PropertyRange(1f, 1000f)]
        [OnValueChanged("OnBPMChanged")]
        public float BPM = 60;

        [OnValueChanged("TextVisualize")]
        public int ROI_index;
        public TextMeshProUGUI Text2;

        private FlowNode _ROI_node = null;

        public CinemachineVirtualCamera _virtualCamera;

        public float forceAmount = 10.0f;

        void TextVisualize()
        {
            _ROI_node = System.UltimateFlowManager.Instance[ROI_index] as FlowNode;
        }

        private void OnBPMChanged()
        {
            _count = (int)Mathf.Ceil((NodeProcessor.Timer.ElapsedTime * BPM) / 60f - 1);
            SetNextTriggerTime();
        }

        private void SetNextTriggerTime()
        {
            nextTriggerTime = (float)(_count + 1) * (60f / BPM);
        }

        [ShowInInspector] private float nextTriggerTime;
        private int _count = 0;

        public float StartScale = 1.0f;
        
        [SerializeReference] public NodeProcessor NodeProcessor;

        void OnMeasureChanged(FlowNode node)
        {
            if(node is INormalizedValue inode)
            {
                ProgressBar.Bind(inode);
            }
        }

        //public async void Update()
        //{
        //    //Text.text = NodeProcessor.Timer.ToString() + $" Bit: {_count}";
        //    Text.text = $"{UltimateSimulationManager.Instance.SimulationParam.ProcessedFrame}/{UltimateSimulationManager.Instance.SimulationParam.ProcessedMeasure} : {UltimateSimulationManager.Instance.SimulationParam.MainTimer.ToString()}";
        //}

        private void Start()
        {
            UltimateGamePlay.Instance.NewGame(new Hero(Player1Meta), new Enemy(Player2Meta));
            UltimateSimulationManager.Instance.MeasureTimer.SetTimeScale(StartScale);
            //await MyUniTask();
        }

        [Button]
        void MoveCamera(Transform LookAt)
        {

        }
        private async UniTask SimpleWinPlay()
        {

            var result = UltimateGamePlay.Instance.UIBoard.Board.CheckFinish();

            if (result.WinPlayer > 0)
            {
                var simulationTimer = UltimateSimulationManager.Instance.MeasureTimer;
                UltimateSimulationManager.Instance.Options = UltimateSimulationManager.SimulationOptions.WinScene;
                DOTween.To(() => simulationTimer.TimeScale, x => simulationTimer.SetTimeScale(x), 0.5f, 0.5f).SetEase(Ease.OutExpo); 

                Cell cell = result.GetWinningCell();

                Assert.IsNotNull(cell.AssignedObject, "Assigned object can't be null (logically)");

                _virtualCamera.Priority = 20;
                _virtualCamera.LookAt = cell.AssignedObject.transform;
                cell.AssignedObject.GetComponent<Renderer>().material.color = Color.green; // for test
                cell.AssignedObject.GetComponent<Rigidbody>().AddForce(Vector3.up * forceAmount, ForceMode.Impulse);


                Debug.Log($"Winner {result.WinPlayer}");
                await UniTask.Delay(1000);
                UltimateGamePlay.Instance.ClearBoard();
                _virtualCamera.Priority = 0;

                DOTween.To(() => simulationTimer.TimeScale, x => simulationTimer.SetTimeScale(x), 1.0f, 0.5f).SetEase(Ease.InExpo);
                await UniTask.Delay(1000);
                UltimateSimulationManager.Instance.Options = UltimateSimulationManager.SimulationOptions.All;
                Debug.Log("Game Finish. ");
            }
        }

        bool _isProcessing = false;
        public async void Update()
        {
            Text.text = UltimateSimulationManager.Instance.MainTimer.ToString();
            Text2.text = UltimateSimulationManager.Instance.MainPlayingMeasure?.LocalElapsedTime.ToString() ?? "Stoped";

            if (_isProcessing) return;
            _isProcessing = true;

            try
            {
                await SimpleWinPlay();
            }
            finally
            {
                _isProcessing = false;
            }

        }
    }
}
