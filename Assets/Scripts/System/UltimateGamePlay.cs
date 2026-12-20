using Sirenix.OdinInspector;
using System;
using TTT.CameraUtils;
using TTT.Core;
using TTT.GameObjects;
using TTT.Map;
using TTT.Measures;
using TTT.Players;
using UnityEngine;
using Timer = TTT.Rhythms.Timer;

namespace TTT.System
{
    [RequireComponent(typeof(Timer)), RequireComponent(typeof(UIBoard))]
    public partial class UltimateGamePlay : MonoBehaviour
    {
        public static UltimateGamePlay Instance { get; private set; }
        public CameraDirector CameraDirector;

        [ShowInInspector] public UIBoard UIBoard { get; private set; }
        [ShowInInspector] public Measure CurrentMeasure { get; set; }
        [ShowInInspector] public Player Attacker { get; set; }
        [ShowInInspector] public Player Defender { get; set; }

        
        public Board Board => UIBoard.Board;
        public void ClearGame()
        {
            UltimateSimulationManager.Instance.Clear();
            UltimateAnimationManager.Instance.Clear();

            UltimateSimulationManager.Instance.IsPlaying = false;
        }
        public void NewGame(Player player1, Player player2)
        {
            UltimateSimulationManager.Instance.IsPlaying = true;

            UltimateAnimationManager.Instance.Initialize();
            try
            {
                UltimateSimulationManager.Instance.Initialize(player1, player2);
            }catch (Exception e)
            {
                Debug.LogError("StartFail!");
                throw new Exception("Start Fail", e);
            }
        }

        public void OnValidate()
        {
            UIBoard = GetComponent<UIBoard>();
        }

        public void Initialize()
        {
            UIBoard = GetComponent<UIBoard>();
        }

        public Player GetPlayer(int id)
        {
            if (Attacker.PlayerID == id) return Attacker;
            else return Defender;
        }

        public void PlayerSwap()
        {
            var tmp = Attacker;
            Attacker = Defender;
            Defender = tmp;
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
            Initialize();
        }
    }

    // Debug
    public partial class UltimateGamePlay : MonoBehaviour
    {
        [Button("WinPlanDebug")]
        void WinPlanDebug(int direction, int x, Color color)
        {
            if(direction == 1)
            {
                foreach (var cell in Board.GetActivatedVerticalCells(x))
                {
                    cell.IsEnabled = true;
                    UIBoard.CellToUICell[cell].enabled = true;
                    UIBoard.CellToUICell[cell].GetComponent<Renderer>().material.color = color;
                };
            }

            else if(direction == 2)
            {
                foreach (var cell in Board.GetActivatedHorizontalCells(x))
                {
                    cell.IsEnabled = true;
                    UIBoard.CellToUICell[cell].enabled = true;
                    UIBoard.CellToUICell[cell].GetComponent<Renderer>().material.color = color;
                };
            }else if(direction == 3)
            {
                foreach (var cell in Board.GetActivatedSlashCells(x))
                {
                    cell.IsEnabled = true;
                    UIBoard.CellToUICell[cell].enabled = true;
                    UIBoard.CellToUICell[cell].GetComponent<Renderer>().material.color = color  ;
                };
            }
            else if (direction == 4)
            {
                foreach (var cell in Board.GetActivatedBackSlashCells(x))
                {
                    cell.IsEnabled = true;
                    UIBoard.CellToUICell[cell].enabled = true;
                    UIBoard.CellToUICell[cell].GetComponent<Renderer>().material.color = color;
                };
            }
        }

        [Button("Clear Board")]
        public void ClearBoard()
        {
            Debug.Log($"Request Clear Board {UltimatePrefabManager.Instance.GetActiveInstances<Symbol>().Count}");
            UltimatePrefabManager.Instance.GetActiveInstances<Symbol>().ForEach(symbol => symbol.Release());
            // UIBoard.Initialize();
        }
    }
}
