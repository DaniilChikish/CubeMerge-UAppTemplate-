using UApp.Core.Main;
using NaughtyAttributes;
using System;
using UnityEngine;
using Utility;

namespace UApp.Client.Managers
{
    public class GameManager : BaseGameManager
    {
        protected override void Awake()
        {
            base.Awake();
        }

        protected virtual void OnDestroy()
        {
        }

        private void Update()
        {
            if (OverrideServerTime)
                OverridedServerTime += Time.deltaTime;
        }

        [InfoBox("Реализации различных переключателей для дебага в редакторе. В отличии от SROptions значения полей можно менять и в режиме редактирования и в рантайме и доступны они сразу при старте.", EInfoBoxType.Warning)]
        public bool PullDataOnInit;
        public bool PullDataOnSignal;
        public bool EditorUnitBehaviors;
        public bool ForcedShowDailyBonus;

        public bool OverrideServerTime;

        [SerializeField]
        [Tooltip("x- Day, y- Hour, z- Mins")]
        [ShowIf("OverrideServerTime")]
        [AllowNesting]
        private Vector3Int _overrideServerTime;

        [SerializeField]
        [Tooltip("Adding value to current date (else - override datetime)")]
        [ShowIf("OverrideServerTime")]
        [AllowNesting]
        private bool _adding = true;

        [ShowIf("OverrideServerTime")]
        [AllowNesting]
        public int OverridedLocalTimezone;

        [ReadOnly]
        [ShowIf("OverrideServerTime")]
        public double OverridedServerTime;

        [Button]
        [ShowIf("OverrideServerTime")]
        private void ResetTime()
        {
            DateTime datetime;
            int day, hour, minute;
            if (_adding)
            {
                day = DateTime.Today.Day + _overrideServerTime.x;
                hour = DateTime.Today.Hour + _overrideServerTime.y;
                minute = DateTime.Today.Minute + _overrideServerTime.z;
            }
            else
            {
                day = _overrideServerTime.x;
                hour = _overrideServerTime.y;
                minute = _overrideServerTime.z;
            }
            datetime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, Mathf.Clamp(day, 0, 31), Mathf.Clamp(hour, 0, 24), Mathf.Clamp(minute, 0, 60), 0, 0, DateTimeKind.Utc);
            OverridedServerTime = MathUtilities.DateTimeToUnixTimestamp(datetime);
        }

        public bool PreventPushData;

        [EnableIf("PreventPushData")]
        public bool OverrideUser;

        [ShowIf("OverrideUser")]
        [AllowNesting]
        public int OverridedUserId;

        [ShowIf("OverrideUser")]
        [AllowNesting]
        public string OverridedUserPassword;
    }
}