using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UApp.Client.UI.Components;
using UApp.Client.UI.Windows.Elements;
using UApp.Client.UI.Workers;
using UApp.Client.Utility;
using UApp.Core.Main.Interfaces;
using UApp.Core.UI.Components;
using UApp.Core.UI.Windows.Controllers;
using UnityEngine;
using UnityEngine.UI;
using Utility.Extensions;
using Zenject;

namespace UApp.Client.UI.Windows.RewardMaterialWindow
{
    /// <summary>
    /// Вікно з нагородою і кастомним заголовком
    /// Нагороди розміщуємо в 2 лінії. У верхній лінії обьекти трішки більші ніж в другій
    /// В першу лінію розміщюємо юніти xp coins
    /// </summary>
    public class RewardMaterialTitleWindowController : BaseWindowController<RewardMaterialTitleWindowController.Params>
    {
        public const string PrefabName = "RewardMaterialTitleWindow";

        private DiContainer _diContainer;
        private ISoundAdapter _soundAdapter;
        
        [SerializeField] private GameObject _confetti;
        [SerializeField] private BindLocale _title;

        [SerializeField] float _itemBumpInterval = .2f;

        [Header("CollectBttn")]
        [SerializeField] private Button _collectBttn;
        [SerializeField] private TextMeshProUGUI _collectTxt;
        [SerializeField] private Image _collectBttnBg;
        [SerializeField] private float _timeAnimationShowBttns;    // 1.5
        
        [SerializeField] private MaterialItemBehaviour _materialItemToInstance;
        [SerializeField] private MaterialItemBehaviour _bigMaterialItemToInstance;
        [SerializeField] private Transform _rewardParent;
        [SerializeField] private Transform _bigRewardParent;

        
        
        private Tweener _showButtonsAnimation;

        private List<MaterialItemBehaviour> _instants;
        private IFlyRewardWorker _flyWorker;

        [Inject]
        private void Inject(DiContainer diContainer, ISoundAdapter soundAdapter, IFlyRewardWorker flyWorker)
        {
            _diContainer = diContainer;
            _soundAdapter = soundAdapter;
            _flyWorker = flyWorker;
        }
        
        public override void Initialize()
        {
            _instants = new List<MaterialItemBehaviour>();
            
            base.Initialize();
        }

        protected override void BeforeOpenHook()
        {
            EnableBttnListeners(true);
            
            CreateRewards();                          // создать награду, которую получит игрок
            
            _confetti.SetActive(false);
            
            _title.Localize(CustomParams.ViewParams.TitleKey);
        }

        /// <summary>
        /// Создать материальчик и проиграть его аннимацию, который должен получить игрок
        /// </summary>
        private async void CreateRewards()
        {
            var delay = 0f;

            //айтеми які з юнітами будуть в першому рядку
            var specItems = new List<string>
            {
                CurrencyName.Hard,
                CurrencyName.Experience,
                CurrencyName.Soft
            };

            foreach (var specItem in specItems)
            {
                var count = CustomParams.Contents.Where(x => x.Name == specItem).Sum(x => x.Count);
                if (count > 0)
                {
                    CreateItem(UnifiedStockableItemView.CurrencyItemView(specItem, count), true, delay += _itemBumpInterval);
                }
            }

            foreach (var entity in CustomParams.Contents.Where(x => !specItems.Contains(x.Name)))
            {
                CreateItem(entity, false, delay += _itemBumpInterval);
            }

            BeginShowButtonsAnimation(delay + _itemBumpInterval); // запустить аннимацию с кнопками
            await UniTask.Delay(TimeSpan.FromSeconds(delay));

            _confetti.SetActive(true);
        }

        private void CreateItem(UnifiedStockableItemView itemView, bool big, float animDelay)
        {
            var itemPrefab = big ? _bigMaterialItemToInstance : _materialItemToInstance;
                
            var parent = big ? _bigRewardParent : _rewardParent;
            
            var materialItem = _diContainer.InstantiatePrefab(itemPrefab, parent).GetComponent<MaterialItemBehaviour>();
            materialItem.SetupEntity(itemView);
            materialItem.SetupCount(itemView.Count);
            _instants.Add(materialItem);
            
            materialItem.transform.localScale = Vector3.zero;
            materialItem.transform.DOScale(Vector3.one, .5f).SetDelay(animDelay).SetEase(Ease.OutBack);
        }

        /// <summary>
        /// Запустить аннимацию с отображением кнопок
        /// </summary>
        private async void BeginShowButtonsAnimation(float delay)
        {
            if (_showButtonsAnimation != null) {
                _showButtonsAnimation.Kill();
                _showButtonsAnimation = null;
            }
            
            SetAlphaButtons(0);
            
            // 2. Ждем время
            await UniTask.Delay(TimeSpan.FromSeconds(delay)); 
            
            // 3. Проигрываем аннимацию
            _showButtonsAnimation = DOVirtual.Float(0f, 1f, _timeAnimationShowBttns, value => SetAlphaButtons(value))
                .SetEase(Ease.OutCubic);
            
            void SetAlphaButtons(float alpha)
            {
                Color color = _collectTxt.color;
                color.a = alpha;
                _collectTxt.color = color;
            
                color = _collectBttnBg.color;
                color.a = alpha;
                _collectBttnBg.color = color;
            }
            
        }
        
        /// <summary>
        /// Игрок нажал на кнопку "Забрать награду"
        /// </summary>
        private void OnClickCollectBttn()
        {
            CustomParams.ViewParams.OnClick?.Invoke();
            GiveReward();
            
            _bigRewardParent.DestroyChildren();
            _rewardParent.DestroyChildren();
            _instants.Clear();
            
            EnableBttnListeners(false);
            FireClose();
        }
        
        /// <summary>
        /// Создать материальчик, который появится в центре окна и полетит в каунтер склада
        /// </summary>
        protected void GiveReward()
        {
            foreach (var item in _instants)
            {
                var reward = CustomParams.Contents.First((x) => x.Name == item.MaterialId);

                var startPosition = item.transform.position;

                _flyWorker.CreateTask(reward, CustomParams.MechanickTag, new FlyRewardViewParams(CustomParams.ViewParams).SetPosition(startPosition));
            }
        }
        
        /// <summary>
        /// Повесить/снять слушатель события клика по кнопкe "Получить"
        /// </summary>
        private void EnableBttnListeners( bool enable )
        {
            _collectBttn.onClick.RemoveListener( OnClickCollectBttn );
            
            if (enable) {
                _collectBttn.onClick.AddListener( OnClickCollectBttn );
            }
        }
        
        protected override void AfterCloseHook()
        {
            EnableBttnListeners(false);
            base.AfterCloseHook();
        }

        /// <summary>
        /// Параметры для открытия окна
        /// </summary>
        public class Params : BaseWindowParams
        {
            /// <summary>
            /// Список айтемов, которые выкидываем в награду.
            /// </summary>
            public IEnumerable<UnifiedStockableItemView> Contents;

            public string MechanickTag;
            public MaterialTitleRewardParams ViewParams;
        }
    }
}