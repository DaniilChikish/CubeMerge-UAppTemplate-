using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UApp.Client.DataModels.Public;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Locits;
using UApp.Core.Main.Interfaces;
using UApp.Core.UI.Components;
using UnityEngine;
using Utility;
using Zenject;

namespace UApp.Core.UI.HUD.Controllers
{
    /// <summary>
    /// Контроллер экрана загрузки. Является частью HUD. Скрывается пока не нужен.
    /// </summary>
    public class LoadingScreenController : BaseLoadingScreenController
    {
        /// <summary>
        /// Строка с советами
        /// </summary>
        [SerializeField] private BindLocale _tips;
        /// <summary>
        /// Чтобы управлять прозрачностью типсы
        /// </summary>
        [SerializeField] private CanvasGroup _tipsCanvasGroup;
        /// <summary>
        /// Чтобы размер подложки обновить
        /// </summary>
        [SerializeField] private RectTransform _tipsLayoutRect;
        /// <summary>
        /// Контейнер для текст мешей с ID игрока
        /// </summary>
        [SerializeField] private CanvasGroup _userIDContainer;
        /// <summary>
        /// Текст "ИД Игрока"
        /// </summary>
        [SerializeField] private BindLocale _userIdLable;
        /// <summary>
        /// Строка ид игрока
        /// </summary>
        [SerializeField] private TextMeshProUGUI _userId;

        /// <summary>
        /// Сколько по времени скрывается подсказка.
        /// </summary>
        [SerializeField, Range(0.0f, 1.0f)] private float _fadeTipsDuration = 0.3f;

        /// <summary>
        /// Тип затухания и появления подсказки.
        /// </summary>
        [SerializeField] private Ease _fadeTipsEaseType = Ease.Linear;

        /// <summary>
        /// Как часто в секундах меняются подсказки.
        /// </summary>
        [SerializeField, Range(3.0f, 10.0f)] private float _tipsChangeInterval = 5.0f;

        [Inject] private IAuthenticationManager _authManager;
        [Inject] private ILockitsManager _lockitsManager;
        [Inject] private IPublicModelProvider _publicModelProvider;
        //[Inject] private TutorialManager _tutorialManager;
        
        /// <summary>
        /// Список с подсказками
        /// </summary>
        private List<LoadingTipsData> _loadingTipsList;
        
        //private LoadingTipsPublicModel _loadingTipsPublicModel;
        
        private Sequence _changeSequence;

        protected async override UniTask BeforeOpen()
        {
            EnableUserIDField(false);
            _tipsCanvasGroup.alpha = 0;

            await UniTask.WaitUntil(_lockitsManager.IsInitialized);

            ShowUserIDAsync();
            
            //await UniTask.WaitUntil(_publicModelProvider.IsInitialized);

            // 1. Модель, которая хранит в себе локали, которые будут отображатся в подсказке
            //_loadingTipsPublicModel = publicModelProvider.Get<LoadingTipsPublicModel>();

            //await UniTask.WaitWhile(() => _loadingTipsPublicModel.Currencys == null);

            InitializeLoadingTips();

            StartChangeTips();
        }

        private async void ShowUserIDAsync()
        {
            await UniTask.WaitUntil(() => _authManager.IsAuthenticated);

            _userIdLable.Localize("userid");
            _userId.text = _authManager.UserHash.ToString();
            FadeOutIDField();
        }

        /// <summary>
        /// Инициализация загрузочных локалей
        /// </summary>
        private void InitializeLoadingTips()
        {
            // 2. Создать список, который будет хранить все подсказки,
            // которые будут отображатся на экране загрузки
            _loadingTipsList = new List<LoadingTipsData>();

            //// 3. Перебираем модель и вытаскиваем те локали, которые будут отображатся на экране загрузки
            //foreach (int key in _loadingTipsPublicModel.Currencys.Keys)
            //{
            //    // TODO в этом месте добавить проверку на то, если нужно какие 
            //    // TODO то уникальные локали отображать

            //    _loadingTipsList.Add(_loadingTipsPublicModel.Currencys[key]);
            //}
            for (int i = 0; i < 10; i++)
            {
                _loadingTipsList.Add(new LoadingTipsData() { text = $"loading_tips:{i}" });
            }

            // 4. Перемешать местами массив с локалями подсказок
            _loadingTipsList = ExtendedListOperation.ShuffleList(_loadingTipsList);
        }

        /// <summary>
        /// Сменяет типсу, в подсказках
        /// </summary>
        private void StartChangeTips()
        {
            int i = 0;
            _changeSequence = DOTween.Sequence()
                .Append(_tipsCanvasGroup
                    .DOFade(0, _fadeTipsDuration)
                    .SetEase(_fadeTipsEaseType))
                .AppendCallback(() =>
                {
                    var s = _loadingTipsList[i].text;
                    _tips.Localize(s);
                    i++;
                    if (i >= _loadingTipsList.Count)
                    {
                        i = 0;    // если мы перебрали все подсказки, то начинаем перебирать список сначала
                    }
                })
                .Append(_tipsCanvasGroup
                    .DOFade(1, _fadeTipsDuration)
                    .SetEase(_fadeTipsEaseType))
                .AppendInterval(_tipsChangeInterval)
                .SetLoops(-1);
        }

        protected override void AfterClose()
        {
            base.AfterClose();
            _changeSequence.Kill();

            //SignalBus.Fire(new LoadingScreenCompletedSignal());
        }

        /// <summary>
        /// Включить или выключить контейнер ID игрока
        /// </summary>
        /// <param name="enable"></param>
        private void EnableUserIDField(bool enable)
        {
            _userIDContainer.gameObject.SetActive(enable);
        }

        /// <summary>
        /// Сперва назначается прозрачный цвет подложке и текст мешам
        /// после чего запускаем сиквенс fadingOut для всех прозрачных элементов
        /// </summary>
        private void FadeOutIDField()
        {
            _userIDContainer.alpha = 0;
            EnableUserIDField(true);
            _userIDContainer.DOFade(1, _fadeTipsDuration);
        }
    }
}
