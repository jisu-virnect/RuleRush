using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using System;

namespace RuleRush
{
    public class TileButton : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private TextMeshProUGUI _numberText;
        [SerializeField] private Image _backgroundImage;

        public IObservable<Unit> ButtonClick => _button.OnClickAsObservable();
        public Button Button => _button;
        public TextMeshProUGUI NumberText => _numberText;
        public Image BackgroundImage => _backgroundImage;

        private void Awake()
        {
            if (_button == null) _button = GetComponent<Button>();
            if (_numberText == null) _numberText = GetComponentInChildren<TextMeshProUGUI>();
            if (_backgroundImage == null) _backgroundImage = GetComponent<Image>();
        }
    }
}