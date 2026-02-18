using System;
using UnityEngine;

namespace RuleRush
{
    public enum ColorId
    {
        Red,
        Blue,
        Green,
        Yellow
    }

    public enum RuleType
    {
        // Color rules
        RedOnly,
        BlueOnly,
        GreenOnly,
        YellowOnly,
        
        // Number rules
        EvenOnly,
        OddOnly,
        FiveOrAbove,
        ThreeOrBelow
    }

    [Serializable]
    public class TileData
    {
        public int Number { get; set; } // 1~9
        public ColorId ColorId { get; set; }

        public TileData(int number, ColorId colorId)
        {
            Number = number;
            ColorId = colorId;
        }

        public void Reroll()
        {
            Number = UnityEngine.Random.Range(1, 10);
            ColorId = (ColorId)UnityEngine.Random.Range(0, 4);
        }
    }
}
