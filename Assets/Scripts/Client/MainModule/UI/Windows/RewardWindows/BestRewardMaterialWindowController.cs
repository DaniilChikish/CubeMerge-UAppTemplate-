using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UApp.Client.UI.Components;
using UApp.Client.UI.Windows.Elements;
using UApp.Client.UI.Workers;
using UApp.Core.UI.Windows.Controllers;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UApp.Client.UI.Windows.RewardMaterialWindow
{
    /// <summary>
    /// Окно с отображением наград, но есть самая крутая награда, которая отображается по центру экрана
    /// А все второстепенные награды отображаются внизу окна
    ///
    /// Что бы сделать ту, или иную награду главное, просто передайте в списке наград Rewards ее первой
    /// </summary>
    public class BestRewardMaterialWindowController : BaseWindowController<BestRewardMaterialWindowController.Params>
    {
        public const string PrefabName = "BestRewardMaterialWindow";

        [Inject] private DiContainer _diContainer;
        [Inject] private IFlyRewardWorker _flyWorker;

        [Header("Best reward")]
        [SerializeField] private Transform _bestRewardCenterPoint;
        [SerializeField] private MaterialItemBehaviour _bestMaterialItemToInstance;
        [SerializeField] private Transform _bestRewardParent;
        
        [Tooltip("Анимация бампа материальчика по центру экрана")]
        [SerializeField] private float _bumpUpScale = 1.0f;
        [SerializeField] private float _bumpUpForNextItemTime = .5f;
        [SerializeField] private Ease BumpForNextItemEaseType;
        
        [Header("Your reward")]
        [SerializeField] private TextMeshProUGUI _rewardTxt;
        [SerializeField] private int _waitBeforePlayRewardTxt;     // 1000
        [SerializeField] private float _timeAnimationRewardTxt;    // 0.5
        
        [Header("Other rewards")]
        [SerializeField] private MaterialItemBehaviour _materialItemToInstance;
        [SerializeField] private RectTransform _rewardsParent;
        [SerializeField] private RectTransform _mainrewardDevider;

        [Tooltip("Анимация бампа маленького материальчика")]
        [SerializeField] private int _pauseBeforeSecondBump = 1;
        [SerializeField] private float _secondBeginBumpTime = 0.05f;
        [SerializeField] private float _secondEndBumpTime = 0.2f;
        [SerializeField] private Ease SecondBeginBumpEaseType;
        [SerializeField] private Ease SecondEndBumpEaseType;
        
        [Header("Tap to continue")]
        [SerializeField] private TextMeshProUGUI _tapToContinueTxt;
        [SerializeField] private int _waitBeforePlaytapToContinueTxt;    // 2000
        [SerializeField] private float _timeAnimationtapToContinueTxt;    // 0.5

        [SerializeField] private Button _closeWindowCollider;
        
        private List<MaterialItemBehaviour> _rewardItemList;
        private Sequence _animation;
        
        private Tweener _yourRewardAnimation;
        private Tweener _tapToContinueAnimation;
        
        public override void Initialize()
        {            
            _rewardItemList = new List<MaterialItemBehaviour>();
            
            _closeWindowCollider.onClick.AddListener(OnClickCloseWindow);
            
            base.Initialize();
        }
        
        protected override void BeforeOpenHook()
        {
            _closeWindowCollider.gameObject.SetActive(false);
                        
            CreateBestReward();
            BestRewardAnimation();
            
            BeginYourRewardTxtAnimation();      
            
            CreateOtherRewards();
            OtherRewardsAnimation();
            
            BeginTapToContinueAnimation();

            AllowCloseWindow();
        }

        private async void AllowCloseWindow()
        {
            await UniTask.Delay(1500); 
            
            _closeWindowCollider.gameObject.SetActive(true);
        }

        /// <summary>
        /// Создать самый главный материальчик и проиграть его аннимацию,
        /// который должен получить игрок
        /// </summary>
        private void CreateBestReward()
        {
            // Создать ID и количество материала
            var materialData = CustomParams.Contents[0];
            
            // Создать Item с ревардом
            var newItem = _diContainer.InstantiatePrefab(_bestMaterialItemToInstance, _bestRewardParent).GetComponent<MaterialItemBehaviour>();
            newItem.SetupEntity(materialData);
            newItem.SetupCount(materialData.Count);
            _rewardItemList.Add(newItem);
        }
        
        /// <summary>
        /// Проиграть аннимацию появление самого главного материальчика
        /// </summary>
        private void BestRewardAnimation()
        {
            if (_animation != null) {
                _animation.Kill();
                _animation = null;
            }
            
            // Позиционировать награду в точке вылета
            _rewardItemList[0].transform.position = new Vector3(_bestRewardCenterPoint.transform.position.x, 
                _bestRewardCenterPoint.transform.position.y, 
                _bestRewardCenterPoint.transform.position.z);

            // Задать стартовый скейл материальчика, который должен получить игрок
            _rewardItemList[0].transform.localScale = Vector3.zero;
           
           // Анимация бампа материальчика
           _animation = DOTween.Sequence()
               .Append(_rewardItemList[0].transform
                   .DOScale(_bumpUpScale, _bumpUpForNextItemTime)
                   .SetEase(BumpForNextItemEaseType)
                   .SetDelay(0.5f));
        }
        
        /// <summary>
        /// Запустить аннимацию с текстом Your reward
        /// </summary>
        private async void BeginYourRewardTxtAnimation()
        {
            if (_yourRewardAnimation != null) {
                _yourRewardAnimation.Kill();
                _yourRewardAnimation = null;
            }

            // 1. Прячем текст Reward
            ChangeAlphaRewardTxt(0);

            // 2. Ждем время
            await UniTask.Delay(_waitBeforePlayRewardTxt); 
            
            // 3. Проигрываем аннимацию
            _yourRewardAnimation = DOVirtual.Float(0f, 1f, _timeAnimationRewardTxt, value => ChangeAlphaRewardTxt(value))
                .SetEase(Ease.OutCubic);
            
            void ChangeAlphaRewardTxt(float alpha)
            {
                Color newChangeColor = _rewardTxt.color;
                newChangeColor.a = alpha;
                _rewardTxt.color = newChangeColor;
            }
        }
        
        /// <summary>
        /// Создать остальные награды, которые находятся ниже основной награды
        /// </summary>
        private void CreateOtherRewards()
        {
            for (int i = 1; i < CustomParams.Contents.Count; i++)
            {
                var materialData = CustomParams.Contents[i];

                // Создать Item с ревардом
                var newItem = _diContainer.InstantiatePrefab(_materialItemToInstance, _rewardsParent).GetComponent<MaterialItemBehaviour>();
                newItem.SetupEntity(materialData);
                newItem.SetupCount(materialData.Count);
                _rewardItemList.Add(newItem);
            }
            _mainrewardDevider.SetSiblingIndex((_rewardItemList.Count - 1) / 2);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_rewardsParent);
        }

        /// <summary>
        /// Проиграть анимацию появления итемов для остальных наград
        /// </summary>
        private void OtherRewardsAnimation()
        {
            var sequence = DOTween.Sequence();
            sequence.AppendInterval(1);
            for (int i = 1; i < _rewardItemList.Count; i++)
            {
                _rewardItemList[i].transform.localScale = Vector3.zero;
                // Анимация бампа материальчика

                sequence.Append(_rewardItemList[i].transform
                        .DOScale(1, _bumpUpForNextItemTime)
                        .SetEase(BumpForNextItemEaseType));
            }

            sequence.AppendInterval(_pauseBeforeSecondBump);

            for (int i = 0; i < _rewardItemList.Count; i++)
            {
                // Анимация бампа материальчика
                sequence.Append(_rewardItemList[i].transform
                        .DOScale(1.2f, _secondBeginBumpTime)
                        .SetEase(SecondBeginBumpEaseType))
                    .Append(_rewardItemList[i].transform
                            .DOScale(1f, _secondEndBumpTime)
                            .SetEase(SecondEndBumpEaseType)
                            .SetDelay(0.1f));
            }
            sequence.Play();
        }
        
        /// <summary>
        /// Запустить аннимацию с текстом Tap to continue
        /// </summary>
        private async void BeginTapToContinueAnimation()
        {
            if (_tapToContinueAnimation != null) {
                _tapToContinueAnimation.Kill();
                _tapToContinueAnimation = null;
            }

            // 1. Прячем текст
            ChangeAlphaRewardTxt(0);

            // 2. Ждем время
            await UniTask.Delay(_waitBeforePlaytapToContinueTxt); 
            
            // 3. Проигрываем аннимацию
            _tapToContinueAnimation = DOVirtual.Float(0f, 1f, _timeAnimationtapToContinueTxt, value => ChangeAlphaRewardTxt(value))
                .SetEase(Ease.OutCubic);
            
            void ChangeAlphaRewardTxt(float alpha)
            {
                Color newChangeColor = _tapToContinueTxt.color;
                newChangeColor.a = alpha;
                _tapToContinueTxt.color = newChangeColor;
            }
        }
        
        /// <summary>
        /// Игрок нажал на фейдер, что бы закрыть окно
        /// </summary>
        private void OnClickCloseWindow()
        {
            CustomParams.ViewParams.OnClick?.Invoke();

            GiveRewards();
            RemoveContentItems();
            
            FireClose();
        }

        /// <summary>
        /// Начислить игроку награду
        /// </summary>
        private void GiveRewards()
        {
            for (int i = 0; i < _rewardItemList.Count; i++)
            {
                Vector3 startPosition = _rewardItemList[i].transform.position;
                _flyWorker.CreateTask(CustomParams.Contents[i], CustomParams.MechanickTag, new FlyRewardViewParams(CustomParams.ViewParams).SetPosition(startPosition));
            }
        }
        
        /// <summary>
        /// Удалить все иконки, которые отображали награду игрока
        /// </summary>
        private void RemoveContentItems()
        {
            foreach (MaterialItemBehaviour item in _rewardItemList) {
                GameObject.Destroy(item.gameObject);
            }
            
            _rewardItemList.Clear();
        }

        /// <summary>
        /// Параметры для открытия окна
        /// </summary>
        public class Params : BaseWindowParams
        {
            /// <summary>
            /// Список айтемов, которые выкидываем в награду.
            /// </summary>
            public List<UnifiedStockableItemView> Contents;

            public string MechanickTag;
            public BestMaterialRewardParams ViewParams;
        }
    }
}