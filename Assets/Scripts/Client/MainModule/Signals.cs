using UApp.Client.UI.Components;
using UApp.Client.UI.HUD.HintClouds.Params;
using UApp.Core.UI.HUD;
using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace UApp.Client.Signals
{
    public class LoadingScreenCompletedSignal
    {

    }

    public class SocialConnectedSignal
    {
        public string IdName;
        public string Id;

        public SocialConnectedSignal(string idName, string id)
        {
            Id = id;
            IdName = idName;
        }
    }

    /// <summary>
    /// Сигнал о смене аватара
    /// </summary>
    public class AvatarPlayerChanged
    {
        public readonly string AvatarKey;

        public AvatarPlayerChanged(string avatarKey)
        {
            AvatarKey = avatarKey;
        }
    }

    public class PlayerReadyToBattleSignal
    {
        public readonly int UserID;

        public PlayerReadyToBattleSignal(int userID)
        {
            UserID = userID;
        }
    }

    public class DeleteProfileSignal
    {
        public Action<bool> Result;
    }

    /// <summary>
    /// Сигнал нужно фаерить, если необходимо забрать материал у игрока
    /// Передаем Dictionary<string, int>, где ключ - ItemID, значение - количество штук сколько нужно забрать.
    /// Передаем стартовую позицию, где будет отображено визуальное снятие материала
    /// </summary>
    public class SpentSignal
    {
        /// <summary>
        /// Список айтемов, которые тратим
        /// </summary>
        public IEnumerable<KeyValuePair<string, int>> Materials;
        public string MechanickTag;

        /// <summary>
        /// Позиция старта анимации выкидывания в экранных координатах.
        /// </summary>
        public Vector3 StartPosition;

        /// <summary>
        /// Таргет для материала, который будем тратить
        /// </summary>
        [CanBeNull]
        public IResourceTargetComponent ResourceTargetComponent;

        public SpentSignal
        (
            IEnumerable<KeyValuePair<string, int>> materials,
            [NotNull] string mechanickTag,
            Vector3 startPosition,
            IResourceTargetComponent resourceTargetComponent = null
        )
        {
            if (string.IsNullOrEmpty(mechanickTag))
                throw new Exception("mechanickTag can't be null");
            Materials = materials;
            MechanickTag = mechanickTag;
            StartPosition = startPosition;
            ResourceTargetComponent = resourceTargetComponent;
        }
    }


    /// <summary>
    /// Сигнал на визуальное отображение и(опционально) выполнение транзакции получение сущностей
    /// </summary>
    public class RewardSignal
    {
        /// <summary>
        /// Список сущностей, которые выкидываем в награду.
        /// То есть, это награда, которую получит игрок
        /// </summary>
        public IEnumerable<UnifiedStockableItemView> Reward { get; private set; }

        /// <summary>
        /// Метка механики/сущности-источники транзакции
        /// </summary>
        public string MechanickTag { get; private set; }

        /// <summary>
        /// Содержит параметры отображения для обработчика(<see cref="IRewardWorker"/>)
        /// </summary>
        public RewardViewParams Params { get; private set; }

        // CONSTRUCTOR
        public RewardSignal(UnifiedStockableItemView reward, [NotNull] string mechanickTag, RewardViewParams @params)
            : this(new List<UnifiedStockableItemView> { reward }, mechanickTag, @params)
        {
        }

        public RewardSignal(IEnumerable<UnifiedStockableItemView> reward, [NotNull] string mechanickTag, RewardViewParams @params)
        {
            Reward = reward;
            MechanickTag = mechanickTag;
            Params = @params;
        }

        public RewardSignal SetParams(RewardViewParams rewardParam)
        {
            Params = rewardParam;
            return this;
        }
    }

    /// <summary>
    /// Материальчик, который создается в момент, когда игрок, что то получает
    /// и после этот материальчик летит в таргет
    ///
    /// Так вот этот сигнал создается, когда материальчик создался и начал летесть,
    /// и когда этот материальчик долетел
    /// </summary>
    public class StartOrFinishFlyResourceSignal
    {
        /// <summary>
        /// Указываем состояния материальчика. Он только начал лететь, или материальчик долетел
        /// </summary>
        public StateFly state;

        /// <summary>
        /// Указываем группу HUD, куда возможно полетит материальчик
        /// </summary>
        public HudGroup group;

        /// <summary>
        /// Цель куда полетит материальчик
        /// </summary>
        public IResourceTargetComponent target;

        /// <summary>
        /// Ид материальчика, который полетит в таргет
        /// </summary>
        public string materialId;
        /// <summary>
        /// Количество материальчика, который полетит в таргет
        /// </summary>
        public int materialCount;

        public StartOrFinishFlyResourceSignal(StartOrFinishFlyResourceSignal.StateFly state, HudGroup group, IResourceTargetComponent target, string materialId, int materialCount)
        {
            this.state = state;
            this.group = group;
            this.target = target;
            this.materialId = materialId;
            this.materialCount = materialCount;
        }

        public enum StateFly
        {
            Start,
            Finish
        }
    }

    /// <summary>
    /// Сигнал о том, что нужно показать Hint
    /// </summary>
    public class HintCloudSignal
    {
        public IHintParam Param { get; }
        public string HintCloudId { get; }
        /// <summary>
        /// Относиться ли данный хинт к GUI или к HUD
        /// </summary>
        public bool IsGuiHint { get; }

        /// <summary>
        /// хинт не будет закрываться если кликнуть в его пределах
        /// </summary>
        public bool DontCloseInBounds { get; }
        /// <summary>
        /// Трансформ обьекта чьим потомком нуно сделать хинт. Используется вместо IsGuiHint
        /// </summary>
        public RectTransform CustomParent { get; }
        /// <summary>
        /// Указать инстанс GameObject-а, по которому игрок кликнул, что бы вызвать текущий хинт
        /// Что имеется ввиду. Игрок нажимает на иконку, и вызывает хинт, но нажав еще
        /// раз на эту же иконку, мы будем понимать, что он хочет 2-м и более кликом вызвать один и тот же хинт
        /// И если нам нужно, что бы по клику на одну и ту же иконку, не открывать один и тот же хинт,
        /// нужно передать инстанс таргета
        /// </summary>
        public int InstanceTargetId { get; }

        public HintCloudSignal(string hintCloudId, IHintParam param, int instanceTargetId = 0, RectTransform parent = null, bool dontCloseInBounds = false)
        {
            Param = param;
            HintCloudId = hintCloudId;
            InstanceTargetId = instanceTargetId;
            CustomParent = parent;
            DontCloseInBounds = dontCloseInBounds;
        }

        public HintCloudSignal(string hintCloudId, IHintParam param, int instanceTargetId, bool isGuiHint, bool dontCloseInBounds = false)
        {
            Param = param;
            HintCloudId = hintCloudId;
            IsGuiHint = isGuiHint;
            InstanceTargetId = instanceTargetId;
            CustomParent = null;
            DontCloseInBounds = dontCloseInBounds;
        }
    }

    /// <summary>
    /// Сигнал, котрий означає, що контент в банку і акцій був змінений
    /// </summary>
    public class BankOffersUpdated
    {

    }

    /// <summary>
    ///  Сигнал о переключении режима джойстика
    /// </summary>
    public class JoystickToggleSignal
    {
        public readonly bool State;

        public JoystickToggleSignal(bool state)
        {
            State = state;
        }
    }

    /// <summary>
    ///  Сигнал о том, что игрок вошел в зону какой-то карты
    /// </summary>
    public class PlayerMapChangedSignal
    {
        public readonly string MapID;
        public readonly string ZoneID;
        public readonly bool IsInitial;

        public PlayerMapChangedSignal(string mapID, string zoneID, bool isInitial)
        {
            MapID = mapID;
            ZoneID = zoneID;
            IsInitial = isInitial;
        }
    }

    /// <summary>
    ///  Сигнал для запуска аудио файла с позиции игрока
    /// </summary>
    public class PlayerPlayMiscSoundSignal
    {
        public readonly string SoundName;
        public readonly bool Loop;

        public PlayerPlayMiscSoundSignal(string soundName, bool loop)
        {
            SoundName = soundName;
            Loop = loop;
        }
    }

    public class PlayerStopMiscSoundSignal
    {
        public readonly bool Instant;
        public PlayerStopMiscSoundSignal(bool instant)
        {
            Instant = instant;
        }
    }

    /// <summary>
    /// Сигнал о изменении состояния склада
    /// ! Ненадежно. Использовать только для логики вью !
    /// </summary>
    public class StockChangedSignal
    {
        public string Id;
        public int Count;

        public StockChangedSignal(string id, int count)
        {
            Id = id;
            Count = count;
        }
    }
}
