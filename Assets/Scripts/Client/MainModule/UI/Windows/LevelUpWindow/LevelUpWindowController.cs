using System.Collections.Generic;
using TMPro;
using UApp.Client.DataModels.Private;
using UApp.Client.Managers;
using UApp.Client.UI.Components;
using UApp.Client.UI.Windows.Elements;
using UApp.Client.UI.Workers;
using UApp.Client.Utility;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Services.Assets;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UApp.Client.UI.Windows
{
    internal class LevelUpWindowController : BaseLevelUpWindowController
    {
        [SerializeField] private Image _playerAvatar;
        [SerializeField] private TextMeshProUGUI _playerName;
        [SerializeField] private TextMeshProUGUI _levelTxt;
        [SerializeField] private TextMeshProUGUI _expTxt;
        [SerializeField] private Slider _currentExpSlider;
        [SerializeField] private MaterialItemBehaviour _materialItemToInstance;
        [SerializeField] private RectTransform _rewardsParent;
        private DiContainer _diContainer;
        private ISpriteAtlasProvider _spriteAtlasProvider;
        private IPublicModelProvider _publicModelProvider;
        private IRuntimeModelProvider _privateModelProvider;
        private IStockManager _stockManager;
        private IFlyRewardWorker _flyWorker;
        private LevelingManager _levelManager;
        private List<MaterialItemBehaviour> _rewardItemList = new List<MaterialItemBehaviour>();
        private List<UnifiedStockableItemView> _rewardsCortege;

        [Inject]
        private void Inject(
            DiContainer diContainer,
            ISpriteAtlasProvider atlasProvider,
            IPublicModelProvider publicModelProvider,
            IRuntimeModelProvider privateModelProvider,
            IStockManager stockManager,
            IFlyRewardWorker flyWorker,
            LevelingManager levelManager)
        {
            _diContainer = diContainer;
            _spriteAtlasProvider = atlasProvider;
            _publicModelProvider = publicModelProvider;
            _privateModelProvider = privateModelProvider;
            _stockManager = stockManager;
            _flyWorker = flyWorker;
            _levelManager = levelManager;
        }

        /// <summary>
        /// Обновить текст уровня игрока
        /// </summary>
        protected override void UpdateLevelTxt()
        {
            _levelTxt.text = CustomParams.Level.ToString();
        }

        public override void ConfirmLevelUp()
        {
            _levelManager.ConfirmLevelUp();
        }
        protected override void InitReward()
        {
            _rewardsCortege = UnifiedStockableItemView.ConvertCurrency(_levelManager.GetRewardForLevel());
        }
        protected override void CreateReward()
        {
            foreach (var entry in _rewardsCortege)
            {
                if (entry.Name != CurrencyName.Experience)
                {
                    // Создать Item с ревардом
                    var newItem = _diContainer.InstantiatePrefab(_materialItemToInstance, _rewardsParent).GetComponent<MaterialItemBehaviour>();
                    newItem.SetupEntity(entry);
                    newItem.SetupCount(entry.Count);
                    _rewardItemList.Add(newItem);
                }
            }
        }
        public override void GiveRewardToPlayer()
        {
            for (int i = _rewardItemList.Count - 1; i >= 0; i--)
            {
                Vector3 startPosition = _rewardItemList[i].transform.position;
                _flyWorker.CreateTask(_rewardsCortege[i], PrefabName, new FlyRewardViewParams().SetPosition(startPosition));
                Destroy(_rewardItemList[i].gameObject);
                _rewardItemList.RemoveAt(i);
            }
        }

        protected override void InitContent()
        {
            var player = _privateModelProvider.Get<PlayerModel>();
            _playerAvatar.sprite = _spriteAtlasProvider.GetPlayerAvatar(player.Customisation.Avatar);
            _playerName.text = player.Account.PlayerName;

            var expForLevel = _levelManager.NextLevelExp();
            var currentExp = _stockManager.Currency.Count(CurrencyName.Experience);
            _currentExpSlider.value = currentExp / expForLevel;
            _expTxt.text = "EXP: " + currentExp.ToString();
        }
    }
}
