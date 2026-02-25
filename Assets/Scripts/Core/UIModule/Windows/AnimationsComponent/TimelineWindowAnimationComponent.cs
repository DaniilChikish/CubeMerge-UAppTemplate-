using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Playables;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Аннимация открытия/закрытия окна через таймлайн
    /// </summary>
    public class TimelineWindowAnimationComponent : BaseWindowAnimationComponent
    {
        [SerializeField] private PlayableDirector _openDirector;
        [SerializeField] private PlayableDirector _closeDirector;
        [SerializeField] private float _speed;
        
        protected override async UniTask AnimateOpenAsync()
        {
            _openDirector.Stop();
            _openDirector.RebuildGraph();
            _openDirector.playableGraph.GetRootPlayable(0).SetSpeed(_speed);
            _openDirector.Play();
            await UniTask.Delay(TimeSpan.FromSeconds(_openDirector.duration));
        }

        protected override async UniTask AnimateCloseAsync(bool disable)
        {
            _closeDirector.Stop();
            _closeDirector.RebuildGraph();
            _closeDirector.playableGraph.GetRootPlayable(0).SetSpeed(_speed);
            _closeDirector.Play();
            await UniTask.Delay(TimeSpan.FromSeconds(_closeDirector.duration));
        }

        public override void Reset()
        {
        }
        public override void ForcedClose()
        {
        }
    }
}