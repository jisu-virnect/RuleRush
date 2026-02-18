using System;
using UnityEngine;
using UniRx;

namespace RuleRush
{
    public enum GameState
    {
        Playing,
        Ended
    }

    public interface IGameFlowService : IDisposable
    {
        IReactiveProperty<int> TimeLeft { get; }
        IReactiveProperty<GameState> State { get; }
        IObservable<Unit> OnRuleChange { get; }

        void StartGame();
        void EndGame();
        void ReduceTime(int seconds);
    }

    public class GameFlowService : IGameFlowService
    {
        private const int GAME_DURATION_SECONDS = 45;

        private readonly ReactiveProperty<int> _timeLeft = new ReactiveProperty<int>(GAME_DURATION_SECONDS);
        private readonly ReactiveProperty<GameState> _state = new ReactiveProperty<GameState>(GameState.Ended);
        private readonly Subject<Unit> _onRuleChange = new Subject<Unit>();

        private readonly CompositeDisposable _disposables = new CompositeDisposable();
        private float _nextRuleChangeTime;

        public IReactiveProperty<int> TimeLeft => _timeLeft;
        public IReactiveProperty<GameState> State => _state;
        public IObservable<Unit> OnRuleChange => _onRuleChange;

        public void StartGame()
        {
            _state.Value = GameState.Playing;
            _timeLeft.Value = GAME_DURATION_SECONDS;
            _nextRuleChangeTime = GetNextRuleChangeInterval();

            _disposables.Clear();

            // Main game timer - ticks every second
            Observable.Interval(TimeSpan.FromSeconds(1))
                .Where(_ => _state.Value == GameState.Playing)
                .Subscribe(_ =>
                {
                    _timeLeft.Value--;

                    // Check rule change timing
                    float gameTime = GAME_DURATION_SECONDS - _timeLeft.Value;
                    if (gameTime >= _nextRuleChangeTime)
                    {
                        _onRuleChange.OnNext(Unit.Default);
                        _nextRuleChangeTime = gameTime + GetNextRuleChangeInterval();
                    }

                    // End game when time runs out
                    if (_timeLeft.Value <= 0)
                    {
                        EndGame();
                    }
                })
                .AddTo(_disposables);
        }

        private float GetNextRuleChangeInterval()
        {
            float gameTime = GAME_DURATION_SECONDS - _timeLeft.Value;

            if (gameTime < 15f)
            {
                return 5f; // 0-15s: change every 5 seconds
            }
            else if (gameTime < 30f)
            {
                return 4f; // 15-30s: change every 4 seconds
            }
            else
            {
                return 3f; // 30-45s: change every 3 seconds
            }
        }

        public void EndGame()
        {
            _state.Value = GameState.Ended;
            _disposables.Clear();
        }

        public void ReduceTime(int seconds)
        {
            _timeLeft.Value = Mathf.Max(0, _timeLeft.Value - seconds);
            if (_timeLeft.Value <= 0)
            {
                EndGame();
            }
        }

        public void Dispose()
        {
            _disposables?.Dispose();
            _timeLeft?.Dispose();
            _state?.Dispose();
            _onRuleChange?.Dispose();
        }
    }
}