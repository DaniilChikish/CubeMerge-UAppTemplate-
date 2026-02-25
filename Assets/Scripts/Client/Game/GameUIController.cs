using Cysharp.Threading.Tasks;
using System;
using System.Linq;
using TMPro;
using UApp.Core.Main.Interfaces;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace CubeMerge.Game
{
    public class GameUIController : MonoBehaviour, IInitializableMono
    {
        [SerializeField] TextMeshProUGUI _highScore;
        [SerializeField] Button _boostButton;

        [Inject] MergeController _mergeController;
        [Inject] MergeBoosterController _mergeBoosterController;

        public void Initialize()
        {
            _mergeController.ActiveCubes.ObserveCountChanged().Subscribe(OnCountChanged).AddTo(this);
            _mergeBoosterController.IsAvailable.Subscribe(OnValueChanged).AddTo(this);

            _boostButton.onClick.AddListener(_mergeBoosterController.DoMerge);
        }

        public async UniTask InitializeAsync()
        {
        }

        private void OnCountChanged(int count)
        {
            var max = _mergeController.ActiveCubes.ToList().Max(x => x.Score);
            _highScore.text = max.ToString();
        }
        private void OnValueChanged(bool value)
        {
            _boostButton.interactable = value;
        }
        public void Dispose()
        {
            _boostButton.onClick.RemoveAllListeners();
        }
    }
}
