using Cinemachine;
using DG.Tweening;
using TTT.Core.Events;
using TTT.Rhythms;
using TTT.System;
using UnityEngine;

namespace TTT
{
    // Only the presentation owns the temporary camera and slow motion.
    internal sealed class WinSequence
    {
        private readonly UltimateGamePlay _game;
        private readonly UltimateSimulationManager _simulation;
        private readonly CinemachineVirtualCamera _camera;
        private readonly float _impulse;
        private Sequence _sequence;
        private MeasureRootTimer _clock;
        private float _speed;
        private int _priority;
        private Transform _lookAt;
        private UltimateSimulationManager.SimulationOptions _options;
        public bool IsActive => _sequence != null;

        public WinSequence(UltimateGamePlay game, UltimateSimulationManager simulation,
            CinemachineVirtualCamera camera, float impulse)
        {
            _game = game;
            _simulation = simulation;
            _camera = camera;
            _impulse = impulse;
        }

        public void Play(GamePlayEvents.WinData result)
        {
            var target = result.GetWinningCell()?.AssignedObject;
            if (target == null || IsActive) return;
            _clock = _simulation.MeasureTimer;
            _speed = Time.timeScale;
            _options = _simulation.Options;
            _simulation.Options = UltimateSimulationManager.SimulationOptions.WinScene;
            if (_camera != null)
            {
                _priority = _camera.Priority;
                _lookAt = _camera.LookAt;
                _camera.Priority = 20;
                _camera.LookAt = target.transform;
            }

            if (target.TryGetComponent<Renderer>(out var renderer)) renderer.material.color = Color.green;
            if (target.TryGetComponent<Rigidbody>(out var body)) body.AddForce(Vector3.up * _impulse, ForceMode.Impulse);
            Debug.Log($"Winner {result.WinPlayer}");

            _sequence = DOTween.Sequence()
                .Append(SpeedTween(_speed * 0.5f))
                .AppendInterval(0.5f)
                .AppendCallback(() => { _game.ClearBoard(); RestoreCamera(); })
                .Append(SpeedTween(_speed))
                .AppendInterval(0.5f)
                .OnKill(Restore);
        }

        private Tween SpeedTween(float target) =>
            DOTween.To(() => _clock.TimeScale, _clock.SetTimeScale, target, 0.5f).SetEase(Ease.OutExpo);

        private void RestoreCamera()
        {
            if (_camera == null) return;
            _camera.Priority = _priority;
            _camera.LookAt = _lookAt;
        }

        private void Restore()
        {
            _sequence = null;
            RestoreCamera();
            _clock.SetTimeScale(_speed);
            if (_simulation != null) _simulation.Options = _options;
        }

        public void Cancel() => _sequence?.Kill();
    }
}
