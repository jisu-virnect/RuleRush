using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

namespace RuleRush
{
    public interface IRuleService
    {
        RuleType CurrentRule { get; }
        string GetRuleText();
        bool IsTileValid(TileData tile);
        void ChangeToNextRule();
        List<TileData> GenerateValidBoard();
    }

    public class RuleService : IRuleService
    {
        public RuleType CurrentRule { get; private set; }
        
        private readonly List<RuleType> _allRules = new List<RuleType>
        {
            RuleType.RedOnly, RuleType.BlueOnly, RuleType.GreenOnly, RuleType.YellowOnly,
            RuleType.EvenOnly, RuleType.OddOnly, RuleType.FiveOrAbove, RuleType.ThreeOrBelow
        };

        private RuleType _previousRule;
        private System.Random _random = new System.Random();

        public RuleService()
        {
            // Start with random rule
            CurrentRule = _allRules[_random.Next(_allRules.Count)];
            _previousRule = CurrentRule;
        }

        public string GetRuleText()
        {
            return CurrentRule switch
            {
                RuleType.RedOnly => "빨강만 클릭!",
                RuleType.BlueOnly => "파랑만 클릭!",
                RuleType.GreenOnly => "초록만 클릭!",
                RuleType.YellowOnly => "노랑만 클릭!",
                RuleType.EvenOnly => "짝수만 클릭!",
                RuleType.OddOnly => "홀수만 클릭!",
                RuleType.FiveOrAbove => "5 이상만 클릭!",
                RuleType.ThreeOrBelow => "3 이하만 클릭!",
                _ => "알 수 없는 룰"
            };
        }

        public bool IsTileValid(TileData tile)
        {
            return CurrentRule switch
            {
                RuleType.RedOnly => tile.ColorId == ColorId.Red,
                RuleType.BlueOnly => tile.ColorId == ColorId.Blue,
                RuleType.GreenOnly => tile.ColorId == ColorId.Green,
                RuleType.YellowOnly => tile.ColorId == ColorId.Yellow,
                RuleType.EvenOnly => tile.Number % 2 == 0,
                RuleType.OddOnly => tile.Number % 2 == 1,
                RuleType.FiveOrAbove => tile.Number >= 5,
                RuleType.ThreeOrBelow => tile.Number <= 3,
                _ => false
            };
        }

        public void ChangeToNextRule()
        {
            var availableRules = _allRules.Where(r => r != _previousRule).ToList();
            
            // Prefer alternating between color and number rules if possible
            var isCurrentColorRule = IsColorRule(CurrentRule);
            var preferredRules = availableRules.Where(r => IsColorRule(r) != isCurrentColorRule).ToList();
            
            if (preferredRules.Count > 0)
            {
                availableRules = preferredRules;
            }

            _previousRule = CurrentRule;
            CurrentRule = availableRules[_random.Next(availableRules.Count)];
        }

        private bool IsColorRule(RuleType rule)
        {
            return rule == RuleType.RedOnly || rule == RuleType.BlueOnly || 
                   rule == RuleType.GreenOnly || rule == RuleType.YellowOnly;
        }

        public List<TileData> GenerateValidBoard()
        {
            List<TileData> tiles;
            int validCount;
            int attempts = 0;
            const int maxAttempts = 100; // Prevent infinite loop

            do
            {
                tiles = new List<TileData>();
                for (int i = 0; i < 16; i++)
                {
                    tiles.Add(new TileData(
                        _random.Next(1, 10),
                        (ColorId)_random.Next(0, 4)
                    ));
                }

                validCount = tiles.Count(IsTileValid);
                attempts++;
                
            } while ((validCount < 3 || validCount > 7) && attempts < maxAttempts);

            if (attempts >= maxAttempts)
            {
                Debug.LogWarning($"Could not generate valid board after {maxAttempts} attempts. Valid tiles: {validCount}");
            }

            return tiles;
        }
    }
}