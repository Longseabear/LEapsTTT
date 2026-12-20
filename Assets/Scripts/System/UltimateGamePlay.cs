using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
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
    [RequireComponent(typeof(Timer), typeof(UIBoard))]
    public class UltimateGamePlay : MonoBehaviour
    {
        public static UltimateGamePlay Instance { get; private set; }
        public CameraDirector CameraDirector;
        public event Action Clearing;
        private Player _first, _second;
        private MatchSession Session => UltimateSimulationManager.Instance?.Session;

        [ShowInInspector] public UIBoard UIBoard { get; private set; }
        [ShowInInspector] public Measure CurrentMeasure => Session?.Current;
        [ShowInInspector] public Player Attacker => Session?.Attacker;
        [ShowInInspector] public Player Defender => Session?.Defender;
        public Board Board => UIBoard.Board;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            UIBoard = GetComponent<UIBoard>();
        }

        public void NewGame(Player first, Player second)
        {
            if (first == null || second == null || first == second)
                throw new ArgumentException("A match needs two distinct players.");

            ClearGame();
            _first = first;
            _second = second;
            try
            {
                UltimateSimulationManager.Instance.Initialize(first, second);
            }
            catch
            {
                ClearGame();
                throw;
            }
        }

        public void ClearGame()
        {
            if (Session == null) return;
            Clearing?.Invoke();
            UltimateSimulationManager.Instance.Clear();
            UltimatePrefabManager.Instance.ReleaseAll();
            UltimateSkillManager.Instance.Clear();
            UltimateAnimationManager.Instance.ReleaseActive();
        }

        public Player GetPlayer(int id) => id switch
        {
            1 => _first,
            2 => _second,
            _ => throw new ArgumentOutOfRangeException(nameof(id))
        };

        [Button("Clear Board")]
        public void ClearBoard()
        {
            foreach (var symbol in UltimatePrefabManager.Instance.GetActiveInstances<Symbol>()) symbol.Release();
        }

        [Button("WinPlanDebug")]
        private void WinPlanDebug(int direction, int x, Color color)
        {
            IEnumerable<Cell> cells = direction switch
            {
                1 => Board.GetActivatedVerticalCells(x),
                2 => Board.GetActivatedHorizontalCells(x),
                3 => Board.GetActivatedSlashCells(x),
                4 => Board.GetActivatedBackSlashCells(x),
                _ => Array.Empty<Cell>()
            };
            foreach (var cell in cells)
                UIBoard.CellToUICell[cell].GetComponent<Renderer>().material.color = color;
        }
    }
}
