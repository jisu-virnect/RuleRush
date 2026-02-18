using System;
using System.Linq;
using UnityEngine;
using UniRx;
using Zenject;

namespace RuleRush
{
    public interface IGameViewModel : IInitializable, IDisposable
    {
        IReactiveProperty<int> TimeLeft { get; }
        IReactiveProperty<int> Score { get; }
        IReactiveProperty<int> Combo { get; }
        IReactiveProperty<int> BestScore { get; }
        IReactiveProperty<string> RuleText { get; }
        IReactiveProperty<GameState> State { get; }
        IReadOnlyReactiveCollection<TileData> Tiles { get; }

        IReactiveCommand<Unit> StartGameCommand { get; }
        IReactiveCommand<Unit> RestartGameCommand { get; }
        IReactiveCommand<int> TileClickCommand { get; }

    }

    public class GameViewModel : IGameViewModel
    {
        private readonly IRuleService _ruleService;
        private readonly IScoreService _scoreService;
        private readonly IGameFlowService _gameFlowService;

        private readonly ReactiveProperty<string> _ruleText = new ReactiveProperty<string>("");
        private readonly ReactiveCollection<TileData> _tiles = new ReactiveCollection<TileData>();
        private ReactiveCommand<Unit> _startGameCommand = new ReactiveCommand<Unit>();
        private ReactiveCommand<Unit> _restartGameCommand = new ReactiveCommand<Unit>();
        private ReactiveCommand<int> _tileClickCommand = new ReactiveCommand<int>();

        private readonly CompositeDisposable _disposables = new CompositeDisposable();

        public IReactiveProperty<int> TimeLeft => _gameFlowService.TimeLeft;
        public IReactiveProperty<int> Score => _scoreService.Score;
        public IReactiveProperty<int> Combo => _scoreService.Combo;
        public IReactiveProperty<int> BestScore => _scoreService.BestScore;
        public IReactiveProperty<string> RuleText => _ruleText;
        public IReactiveProperty<GameState> State => _gameFlowService.State;
        public IReadOnlyReactiveCollection<TileData> Tiles => _tiles;
        public IReactiveCommand<Unit> StartGameCommand => _startGameCommand;
        public IReactiveCommand<Unit> RestartGameCommand => _restartGameCommand;
        public IReactiveCommand<int> TileClickCommand => _tileClickCommand;


        public GameViewModel(IRuleService ruleService, IScoreService scoreService, IGameFlowService gameFlowService)
        {
            _ruleService = ruleService;
            _scoreService = scoreService;
            _gameFlowService = gameFlowService;
        }

        public void Initialize()
        {
            var canRunWhenEnded = _gameFlowService.State
                .Select(state => state == GameState.Ended)
                .DistinctUntilChanged();

            var canRunWhenPlaying = _gameFlowService.State
                .Select(state => state == GameState.Playing)
                .DistinctUntilChanged();

            _startGameCommand = canRunWhenEnded.ToReactiveCommand();

            _restartGameCommand = canRunWhenEnded.ToReactiveCommand();

            _startGameCommand
                .Subscribe(StartGame)
                .AddTo(_disposables);

            _restartGameCommand
                .Subscribe(RestartGame)
                .AddTo(_disposables);

            // Update rule text when rule changes
            _gameFlowService.OnRuleChange
                .Subscribe(OnRuleChanged)
                .AddTo(_disposables);

            _tileClickCommand = canRunWhenPlaying.ToReactiveCommand<int>();

            // Handle tile clicks
            _tileClickCommand
                .Subscribe(HandleTileClick)
                .AddTo(_disposables);

            // Initialize rule text
            _ruleText.Value = _ruleService.GetRuleText();
        }



        private void HandleTileClick(int index)
        {
            if (index < 0 || index >= _tiles.Count) return;

            var tile = _tiles[index];
            bool isCorrect = _ruleService.IsTileValid(tile);

            if (isCorrect)
            {
                // Correct answer: add score, increase combo, reroll this tile
                _scoreService.AddCorrectScore();
                tile.Reroll();

                // Trigger tile update in view
                _tiles[index] = tile;

                Debug.Log($"Correct! Score: {_scoreService.Score.Value}, Combo: {_scoreService.Combo.Value}");
            }
            else
            {
                // Wrong answer: reset combo, reduce time
                _scoreService.ResetCombo();
                _gameFlowService.ReduceTime(2);

                Debug.Log($"Wrong! Time reduced. Combo reset.");
            }
        }

        private void OnRuleChanged(Unit _ = default)
        {
            _ruleService.ChangeToNextRule();
            _ruleText.Value = _ruleService.GetRuleText();

            // Generate new board with 3-7 valid tiles
            var newTiles = _ruleService.GenerateValidBoard();

            _tiles.Clear();
            foreach (var tile in newTiles)
            {
                _tiles.Add(tile);
            }

            Debug.Log($"Rule changed to: {_ruleText.Value}");
        }

        private void StartGame(Unit _ = default)
        {
            _scoreService.ResetScore();

            // Generate initial board
            var initialTiles = _ruleService.GenerateValidBoard();
            _tiles.Clear();
            foreach (var tile in initialTiles)
            {
                _tiles.Add(tile);
            }

            _ruleText.Value = _ruleService.GetRuleText();
            _gameFlowService.StartGame();

            Debug.Log("Game Started!");
        }

        private void RestartGame(Unit _ = default)
        {
            _gameFlowService.EndGame();
            StartGame();
        }

        public void Dispose()
        {
            _disposables?.Dispose();
            _startGameCommand?.Dispose();
            _restartGameCommand?.Dispose();
            _ruleText?.Dispose();
            _tiles?.Dispose();
            _tileClickCommand?.Dispose();
        }
    }
}