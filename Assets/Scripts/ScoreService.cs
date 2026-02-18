using System;
using UnityEngine;
using UniRx;
using Zenject;

namespace RuleRush
{
    public interface IScoreService : IDisposable
    {
        IReactiveProperty<int> Score { get; }
        IReactiveProperty<int> Combo { get; }
        IReactiveProperty<int> BestScore { get; }

        void AddCorrectScore();
        void ResetCombo();
        void ResetScore();
        void SaveBestScore();
    }

    public class ScoreService : IScoreService
    {
        private const string BEST_SCORE_KEY = "RuleRush_BestScore";

        private readonly ReactiveProperty<int> _score = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _combo = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _bestScore = new ReactiveProperty<int>(0);

        private readonly CompositeDisposable _disposables = new CompositeDisposable();

        public IReactiveProperty<int> Score => _score;
        public IReactiveProperty<int> Combo => _combo;
        public IReactiveProperty<int> BestScore => _bestScore;

        public ScoreService()
        {
            LoadBestScore();

            // Auto-save best score when current score exceeds it
            _score.Subscribe(currentScore =>
            {
                if (currentScore > _bestScore.Value)
                {
                    _bestScore.Value = currentScore;
                    SaveBestScore();
                }
            }).AddTo(_disposables);
        }

        public void AddCorrectScore()
        {
            // Base score: +10, Combo bonus: +2 per combo
            int baseScore = 10;
            int comboBonus = _combo.Value * 2;
            int totalScore = baseScore + comboBonus;

            _score.Value += totalScore;
            _combo.Value++;

            // Combo milestone bonuses
            CheckComboMilestone();
        }

        private void CheckComboMilestone()
        {
            int currentCombo = _combo.Value;

            if (currentCombo == 10)
            {
                _score.Value += 50;
                Debug.Log("Combo 10 Bonus: +50");
            }
            else if (currentCombo == 20)
            {
                _score.Value += 120;
                Debug.Log("Combo 20 Bonus: +120");
            }
        }

        public void ResetCombo()
        {
            _combo.Value = 0;
        }

        public void ResetScore()
        {
            _score.Value = 0;
            _combo.Value = 0;
        }

        private void LoadBestScore()
        {
            _bestScore.Value = PlayerPrefs.GetInt(BEST_SCORE_KEY, 0);
        }

        public void SaveBestScore()
        {
            PlayerPrefs.SetInt(BEST_SCORE_KEY, _bestScore.Value);
            PlayerPrefs.Save();
        }

        public void Dispose()
        {
            _disposables?.Dispose();
            _score?.Dispose();
            _combo?.Dispose();
            _bestScore?.Dispose();
        }
    }
}