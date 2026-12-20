using Cinemachine;
using TMPro;
using TTT.Players;
using TTT.System;
using UnityEngine;

namespace TTT
{
    // Scene bindings live here. MatchSession owns the runtime state of one game.
    public sealed class MatchController : MonoBehaviour
    {
        [SerializeField] private PlayerMeta Player1Meta;
        [SerializeField] private PlayerMeta Player2Meta;
        [SerializeField] private CinemachineVirtualCamera _virtualCamera;
        [SerializeField] private float forceAmount = 10f;
        [SerializeField, Min(0.01f)] private float StartScale = 1f;
        [SerializeField] private TextMeshProUGUI Text;
        [SerializeField] private TextMeshProUGUI Text2;

        private UltimateGamePlay _game;
        private UltimateSimulationManager _simulation;
        private WinSequence _win;
        private float _nextLabelRefresh;

        private void Start()
        {
            _game = UltimateGamePlay.Instance;
            _simulation = UltimateSimulationManager.Instance;
            _win = new WinSequence(_game, _simulation, _virtualCamera, forceAmount);
            _game.Clearing += _win.Cancel;
            _game.NewGame(new Hero(Player1Meta), new Enemy(Player2Meta));
            _simulation.MeasureTimer.SetTimeScale(StartScale);
        }

        private void OnDestroy()
        {
            if (_game != null) _game.Clearing -= _win.Cancel;
            _win?.Cancel();
        }

        private void Update()
        {
            if (!_simulation.IsPlaying || _simulation.MeasureTimer == null) return;
            if (Time.unscaledTime >= _nextLabelRefresh)
            {
                _nextLabelRefresh = Time.unscaledTime + 0.1f;
                if (Text != null) Text.text = _simulation.MainTimer.ToString();
                if (Text2 != null) Text2.SetText("{0:3}", _simulation.MainPlayingMeasure.LocalElapsedTime);
            }
            if (!_win.IsActive && _game.Board.TryGetWin(out var result))
                _win.Play(result);
        }
    }
}
