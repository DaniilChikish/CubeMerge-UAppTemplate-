using DG.Tweening;
using NaughtyAttributes;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Класс служит для синхронного двиения нескольких ScrollRect. 
    /// Все ScrollRect добавленные в список _syncronizers будут двигаться синхронно с данным экземпляром.
    /// </summary>
    public class HirizonSyncronizibleScrollRect : ScrollRect
    {
        [SerializeField] List<ScrollRectSyncronizer> _syncronizers;

        protected override void SetNormalizedPosition(float value, int axis)
        {
            base.SetNormalizedPosition(value, axis);
            _syncronizers.ForEach((x) => x.Sync(value, axis));
        }

        [Serializable]
        private class ScrollRectSyncronizer
        {
            [SerializeField] private HirizonSyncronizibleScrollRect _scrollRect;
            [Label("value = (input*factor)+offset")]
            [SerializeField] [Range(0, 1)] private float _offset;
            [SerializeField] private float _factor;

            public void Sync(float value, int axis)
            {
                _scrollRect.SetNormalizedPosition(Mathf.Clamp01((value * _factor) + _offset), axis);
            }
        }
    }
}
