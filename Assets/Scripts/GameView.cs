using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using Zenject;

namespace RuleRush
{
    public class GameView : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI _ruleText;
        [SerializeField] private TextMeshProUGUI _scoreText;
        [SerializeField] private TextMeshProUGUI _comboText;
        [SerializeField] private TextMeshProUGUI _timeLeftText;
        [SerializeField] private TextMeshProUGUI _bestScoreText;
        [SerializeField] private GridLayoutGroup _tileGrid;
        [SerializeField] private Button _startButton;
        [SerializeField] private Button _restartButton;
        [SerializeField] private GameObject _endGamePanel;
        [SerializeField] private TextMeshProUGUI _finalScoreText;
        
        [Header("Tile Prefab")]
        [SerializeField] private TileButton _tilePrefab;
        
        private IGameViewModel _gameViewModel;
        private readonly CompositeDisposable _disposables = new CompositeDisposable();
        private readonly List<TileButton> _tileButtons = new List<TileButton>();
        private bool _hasGameStarted;
        
        // Color palette for tiles
        private readonly Color[] _tileColors = 
        {
            Color.red,      // Red
            Color.blue,     // Blue
            Color.green,    // Green
            Color.yellow    // Yellow
        };

        [Inject]
        public void Initialize(IGameViewModel gameViewModel)
        {
            _gameViewModel = gameViewModel;
            SetupUI();
            BindViewModel();
        }

        private void SetupUI()
        {
            // Create tile buttons
            CreateTileButtons();
            
            // Setup button events
            _startButton.OnClickAsObservable()
                .Subscribe(_ =>
                {
                    _hasGameStarted = true;
                    _gameViewModel.StartGameCommand.Execute(default);
                })
                .AddTo(_disposables);

            _restartButton.OnClickAsObservable()
                .Subscribe(_ =>
                {
                    _hasGameStarted = true;
                    _gameViewModel.RestartGameCommand.Execute(default);
                })
                .AddTo(_disposables);
            
            // Initially show start button, hide end game panel
            _hasGameStarted = false;
            _endGamePanel.SetActive(false);
        }

        private void CreateTileButtons()
        {
            // Clear existing tiles
            foreach (Transform child in _tileGrid.transform)
            {
                if (Application.isPlaying)
                    Destroy(child.gameObject);
                else
                    DestroyImmediate(child.gameObject);
            }
            _tileButtons.Clear();

            // Create 16 tile buttons for 4x4 grid
            for (int i = 0; i < 16; i++)
            {
                var tileButton = Instantiate(_tilePrefab, _tileGrid.transform);
                _tileButtons.Add(tileButton);
                
                // Capture index for closure
                int index = i;
                tileButton.ButtonClick.Subscribe(_ => _gameViewModel.TileClickCommand.Execute(index)).AddTo(_disposables);
            }
        }

        private void BindViewModel()
        {
            // Bind UI text to reactive properties
            _gameViewModel.RuleText
                .Subscribe(text => _ruleText.text = text)
                .AddTo(_disposables);
                
            _gameViewModel.Score
                .Subscribe(score => _scoreText.text = $"Score: {score}")
                .AddTo(_disposables);
                
            _gameViewModel.Combo
                .Subscribe(combo => _comboText.text = $"Combo: {combo}")
                .AddTo(_disposables);
                
            _gameViewModel.TimeLeft
                .Subscribe(time => _timeLeftText.text = $"Time: {time}")
                .AddTo(_disposables);
                
            _gameViewModel.BestScore
                .Subscribe(best => _bestScoreText.text = $"Best: {best}")
                .AddTo(_disposables);

            _gameViewModel.StartGameCommand.CanExecute
                .Subscribe(canExecute => _startButton.interactable = canExecute)
                .AddTo(_disposables);

            // Handle game state changes
            _gameViewModel.State
                .Subscribe(OnGameStateChanged)
                .AddTo(_disposables);

            // Update tile visuals when tiles change
            _gameViewModel.Tiles
                .ObserveAdd()
                .Subscribe(add => UpdateTileVisual(add.Index, add.Value))
                .AddTo(_disposables);
                
            _gameViewModel.Tiles
                .ObserveReplace()
                .Subscribe(replace => UpdateTileVisual(replace.Index, replace.NewValue))
                .AddTo(_disposables);
        }

        private void UpdateTileVisual(int index, TileData tileData)
        {
            if (index < 0 || index >= _tileButtons.Count) return;
            
            var tileButton = _tileButtons[index];
            
            // Set number text
            tileButton.NumberText.text = tileData.Number.ToString();
            
            // Set background color based on ColorId
            tileButton.BackgroundImage.color = _tileColors[(int)tileData.ColorId];
        }

        private void OnGameStateChanged(GameState state)
        {
            bool isPlaying = state == GameState.Playing;
            bool isEnded = state == GameState.Ended;
            
            // Enable/disable tile buttons based on game state
            foreach (var tileButton in _tileButtons)
            {
                tileButton.Button.interactable = isPlaying;
            }
            
            // Show/hide UI elements
            _startButton.gameObject.SetActive(!isPlaying);
            _endGamePanel.SetActive(_hasGameStarted && isEnded);
            
            // Update final score when game ends
            if (_hasGameStarted && isEnded)
            {
                _finalScoreText.text = $"Final Score: {_gameViewModel.Score.Value}\nBest Score: {_gameViewModel.BestScore.Value}";
            }
        }

        private void OnDestroy()
        {
            _disposables?.Dispose();
        }
    }
}