using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Collections.Generic;
using TMPro;
using UApp.Client.UI.Components;
using UApp.Client.UI.Windows.Elements;
using UApp.Client.UI.Workers;
using UApp.Core.UI;
using UApp.Core.UI.Windows.Controllers;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UApp.Client.UI.Windows.RewardMaterialWindow
{
    /// <summary>
    /// Окно с аннимацией отображения материальчика и начисление награды игроку
    /// Текущее окно должен открывать BaseRewardMaterialManager
    /// </summary>
    public class RewardMaterialWindowController : BaseWindowController<RewardMaterialWindowController.Params>
    {
        public const string PrefabName = "RewardMaterialWindow";

        [Header("RewardTxt")]
        [SerializeField] private string _keySfxOnRewardAppeared;

        [Header("RewardTxt")]
        [SerializeField] private TextMeshProUGUI _rewardTxt;
        [SerializeField] private int _waitBeforePlayRewardTxt;    // 1600
        [SerializeField] private float _timeAnimationRewardTxt;    // 0.5
        //[SerializeField] private Image _bgLRewardTxt;
        //[SerializeField] private Image _bgRRewardTxt;

        [Header("Rewards")]
        [SerializeField] private Transform _rewardCenterPoint;

        [Tooltip("Небольшое перемещение вверх, перед стартом полета")]
        [SerializeField] [Range(0.1f, 1f)] private float _offsetMoveUp = 1.0f;
        [SerializeField] private float _offsetMoveUpTime = 1.0f;

        [Tooltip("Скейл материальчика, когда он долетает в таргет")]
        [SerializeField] private float _flyTime = 1.0f;
        [SerializeField] private float _finishFlyScale = .5f;

        [Tooltip("Анимация бампа материальчика по центру экрана")]
        [SerializeField] private float _bumpDownScale = .8f;
        [SerializeField] private float _bumpDownTime = .5f;
        [SerializeField] private float _bumpUpScale = 1.0f;
        [SerializeField] private float _bumpUpTime = .5f;
        [SerializeField] private float _bumpUpForNextItemTime = .5f;
        [SerializeField] private Ease BumpEaseType;
        [SerializeField] private Ease BumpForNextItemEaseType;

        [Header("Параметры анимации, как будет лететь материальчик в таргет")]
        [SerializeField] private float A_Deg = 135f;
        [SerializeField] private float A_Length = 0.35f;
        [SerializeField] private float B_Deg = 155f;
        [SerializeField] private float B_Length = 0.8f;

        [Space(20)]
        [Header("CollectBttn")]
        [SerializeField] private Button _collectBttn;
        [SerializeField] private TextMeshProUGUI _collectTxt;
        [SerializeField] private Image _collectBttnBg;
        [SerializeField] private int _waitBeforePlayShowBttns;     // 2200
        [SerializeField] private float _timeAnimationShowBttns;    // 1.5

        [SerializeField] private MaterialItemBehaviour _materialItemToInstance;
        [SerializeField] private Transform _rewardParent;

        public event Action<RewardMaterialWindowController> RewardAnimationCompelete;
        
        private DiContainer _diContainer;
        private IFlyRewardWorker _flyWorker;
        private IUISoundAdapter _soundAdapter;
        
        private List<MaterialItemBehaviour> _rewardItemList;

        private Tweener _rewardTxtAnimation;
        private Tweener _showButtonsAnimation;
        private Tweener _showRewardsAnimation;

        private Sequence _animation;

        private int _nextContentIndex;
        private UnifiedStockableItemView _activeReward;
        private MaterialItemBehaviour _materialItem;

        [Inject]
        private void Inject(DiContainer diContainer, IFlyRewardWorker flyWorker, IUISoundAdapter soundAdapter)
        {
            _diContainer = diContainer;
            _flyWorker = flyWorker;
            _soundAdapter = soundAdapter;
        }

        public override void Initialize()
        {
            _rewardItemList = new List<MaterialItemBehaviour>();
            base.Initialize();
        }

        protected override void BeforeOpenHook()
        {
            EnableBttnListeners(true);

            _nextContentIndex = 0;                    // индекс отображаемой награды
            CreateReward();                          // создать награду, которую получит игрок

            BeginRewardTitleAnimation();             // запустить аннимацию с текстом reward
            BeginShowButtonsAnimation();             // запустить аннимацию с кнопками
        }

        /// <summary>
        /// Создать материальчик и проиграть его аннимацию, который должен получить игрок
        /// </summary>
        private void CreateReward()
        {
            // Создать ID и количество материала
            _activeReward = CustomParams.Contents[_nextContentIndex];

            // Создать Item с ревардом
            _materialItem = _diContainer.InstantiatePrefab(_materialItemToInstance, _rewardParent).GetComponent<MaterialItemBehaviour>();

            _materialItem.SetupEntity(_activeReward);
            _materialItem.SetupCount(_activeReward.Count);
            _rewardItemList.Add(_materialItem);

            // Проиграть анимацию
            if (_nextContentIndex == 0)
            {
                FirstRewardAnimation(_materialItem.transform);    // анимация для первого реварда
            }
            else
            {
                NextRewardAnimation(_materialItem.transform);     // анимация для последующих ревардов
            }

            _nextContentIndex++;
        }

        private void OnRewardAppeared()
        {
            if(!string.IsNullOrEmpty(_keySfxOnRewardAppeared))
                _soundAdapter.PlaySoundWindow(SoundTypeEvent.BattleWin.ToString());
        }

        /// <summary>
        /// Проиграть аннимацию появление материалов
        /// </summary>
        private void FirstRewardAnimation(Transform rewardTransform)
        {
            if (_animation != null)
            {
                _animation.Kill();
                _animation = null;
            }

            // Позиционировать награду в точке вылета
            rewardTransform.position = new Vector3(CustomParams.ViewParams.Position.x, CustomParams.ViewParams.Position.y, rewardTransform.position.z);

            var rewardPosition = rewardTransform.position;

            // Задать стартовый скейл материальчика, который должен получить игрок
            var startFlyScale = CustomParams.ViewParams.StartFlyScale;
            rewardTransform.localScale = new Vector3(startFlyScale, startFlyScale, startFlyScale);

            // Анимация небольшого подьема вверх, перед полетом в центр экрана
            var offsetY = (rewardTransform as RectTransform).sizeDelta.y * _offsetMoveUp;
            var offsetStartFlyPosition = new Vector3(rewardPosition.x, rewardPosition.y + offsetY, rewardPosition.z);

            var autoGetReward = CustomParams.ViewParams.AutoGetReward;

            OnRewardAppeared();

            _collectBttn.gameObject.SetActive(!autoGetReward);

            _animation = DOTween.Sequence()
                    .Append(rewardTransform
                        .DOMove(offsetStartFlyPosition, _offsetMoveUpTime)
                        .SetEase(Ease.Linear)
                        .OnComplete(() =>
                        {
                            // Анимация полета материальчика в центр экрана
                            _animation = DOTween.Sequence()
                            .Append(rewardTransform
                                    .DOPath(
                                        AnimationBezierPath(TrimZ(rewardPosition),
                                            TrimZ(_rewardCenterPoint.position)), _flyTime,
                                        PathType.CubicBezier, PathMode.Ignore, 5, Color.cyan)
                                    .SetSpeedBased().SetEase(Ease.Linear))

                                .Join(rewardTransform
                                    .DOScale(_finishFlyScale, _flyTime)
                                    .SetEase(Ease.Linear))
                                .OnComplete(() =>
                                {
                                    // Анимация бампа материальчика
                                    _animation = DOTween.Sequence()
                                        .Append(rewardTransform
                                            .DOScale(_bumpDownScale, _bumpDownTime)
                                            .SetEase(Ease.Linear))
                                        .Append(rewardTransform
                                            .DOScale(_bumpUpScale, _bumpUpTime)
                                            .SetEase(BumpEaseType))
                                        .OnComplete(() =>
                                        {
                                            if (autoGetReward)
                                            {
                                                _animation = DOTween.Sequence()
                                                    .SetDelay(1f)
                                                    .OnComplete(() =>
                                                    {
                                                        OnClickCollectBttn();
                                                    });
                                            }
                                        });
                                });
                        }));
        }

        /// <summary>
        /// Проиграть аннимацию появление второго и последующих материалов
        /// </summary>
        private void NextRewardAnimation(Transform rewardTransform)
        {
            if (_animation != null)
            {
                _animation.Kill();
                _animation = null;
            }

            // Позиционировать награду в точке вылета
            rewardTransform.position = _rewardCenterPoint.position;

            // Задать стартовый скейл материальчика, который должен получить игрок
            rewardTransform.localScale = Vector3.zero;

            var autoGetReward = CustomParams.ViewParams.AutoGetReward;

            _collectBttn.gameObject.SetActive(!autoGetReward);

            // Анимация бампа материальчика
            _animation = DOTween.Sequence()
                .Append(rewardTransform
                    .DOScale(_bumpUpScale, _bumpUpForNextItemTime)
                    .SetEase(BumpForNextItemEaseType))
                    .OnComplete(() =>
                    {
                        if (autoGetReward)
                        {
                            _animation = DOTween.Sequence()
                                .SetDelay(1f)
                                .OnComplete(() =>
                                {
                                    OnClickCollectBttn();
                                });
                        }
                    });
        }

        /// <summary>
        /// Метот, который вернет траэкторию по кривой Бизье
        /// </summary>
        private Vector3[] AnimationBezierPath(Vector3 start, Vector3 end)
        {
            Vector3 Vbase = end - start;
            Vector3 AV;
            Vector3 BV;
            if (end.x > start.x)
            {
                AV = ((Quaternion.AngleAxis(-A_Deg, Vector3.forward) * Vbase.normalized) * (Vbase.magnitude * A_Length));
                BV = ((Quaternion.AngleAxis(-B_Deg, Vector3.forward) * Vbase.normalized) * (Vbase.magnitude * B_Length));
            }
            else
            {
                AV = ((Quaternion.AngleAxis(A_Deg, Vector3.forward) * Vbase.normalized) * (Vbase.magnitude * A_Length));
                BV = ((Quaternion.AngleAxis(B_Deg, Vector3.forward) * Vbase.normalized) * (Vbase.magnitude * B_Length));
            }

            Vector3 A = AV + start;
            Vector3 B = BV + end;

            return new[] { end, A, B };
        }

        /// <summary>
        /// устанавливает значение по оси Z в 0 для корретной работы твинов по скорости
        /// </summary>
        /// <param name="value">вектор, который нужно корректировать</param>
        /// <returns>откорректированый вектор</returns>
        private Vector3 TrimZ(Vector3 value)
        {
            return new Vector3(value.x, value.y, 0);
        }

        /// <summary>
        /// Запустить аннимацию с текстом reward
        /// </summary>
        private async void BeginRewardTitleAnimation()
        {
            if (_rewardTxtAnimation != null)
            {
                _rewardTxtAnimation.Kill();
                _rewardTxtAnimation = null;
            }

            // 1. Прячем текст Reward
            ChangeAlphaRewardTxt(0);

            // 2. Ждем время
            await UniTask.Delay(_waitBeforePlayRewardTxt);

            // 3. Проигрываем аннимацию
            _rewardTxtAnimation = DOVirtual.Float(0f, 1f, _timeAnimationRewardTxt, value => ChangeAlphaRewardTxt(value))
                .SetEase(Ease.OutCubic);

            void ChangeAlphaRewardTxt(float alpha)
            {
                Color newChangeColor = _rewardTxt.color;
                newChangeColor.a = alpha;
                _rewardTxt.color = newChangeColor;

                //Color newchangeColorbgL = _bgLRewardTxt.color;
                //newchangeColorbgL.a = alpha;
                //_bgLRewardTxt.color = newchangeColorbgL;

                //Color newchangeColorbgR = _bgRRewardTxt.color;
                //newchangeColorbgR.a = alpha;
                //_bgRRewardTxt.color = newchangeColorbgR;
            }
        }

        /// <summary>
        /// Запустить аннимацию с отображением кнопок
        /// </summary>
        private async void BeginShowButtonsAnimation()
        {
            if (_showButtonsAnimation != null)
            {
                _showButtonsAnimation.Kill();
                _showButtonsAnimation = null;
            }

            SetAlphaButtons(0);

            // 2. Ждем время
            await UniTask.Delay(_waitBeforePlayShowBttns);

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

            if (_materialItem != null)
            {
                GameObject.Destroy(_materialItem.gameObject);
                _materialItem = null;
            }

            if (_nextContentIndex < CustomParams.Contents.Count)
            {
                CreateReward();  // Создать награду, которую получит игрок
            }
            else
            {
                EnableBttnListeners(false);
                FireClose();
            }
        }

        /// <summary>
        /// Создать материальчик, который появится в центре окна и полетит в каунтер склада
        /// </summary>
        protected void GiveReward()
        {
            Dictionary<string, int> reward = new Dictionary<string, int>();
            reward.Add(_activeReward.Name,
                       _activeReward.Count);

            Vector3 startPosition = _materialItem.transform.position;

            if (CustomParams.Contents.Count > 1)
                startPosition = _collectBttn.transform.position;

            CustomParams.ViewParams.OnComplete = () => RewardAnimationCompelete?.Invoke(this);
            
            _flyWorker.CreateTask(_activeReward, CustomParams.MechanickTag, 
                new FlyRewardViewParams(CustomParams.ViewParams).SetPosition(startPosition));

            //if (_activeReward.Item3 == EntryType.Unit)
            //    signalBus.Fire<PutOnStockUnitSignal>();
        }

        /// <summary>
        /// Повесить/снять слушатель события клика по кнопкам "Получить" или "Удвоить награду"
        /// </summary>
        private void EnableBttnListeners(bool enable)
        {
            _collectBttn.onClick.RemoveListener(OnClickCollectBttn);

            if (enable)
            {
                _collectBttn.onClick.AddListener(OnClickCollectBttn);
            }
        }

        protected override void AfterCloseHook()
        {
            EnableBttnListeners(false);
            base.AfterCloseHook();
        }

        public class Params : BaseWindowParams
        {
            /// <summary>
            /// Список айтемов, которые выкидываем в награду.
            /// </summary>
            public List<UnifiedStockableItemView> Contents;

            public string MechanickTag;
            public MaterialRewardParams ViewParams;
        }
    }
}