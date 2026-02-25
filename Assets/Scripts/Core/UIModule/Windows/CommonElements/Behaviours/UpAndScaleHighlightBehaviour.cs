using DG.Tweening;
using UnityEngine;

namespace UApp.Core.UI.Windows.Behaviours
{
	/// <summary>
	/// Поведение для выделения элемента, реализует интерфейс IHighlightBehaviour. 
	/// Слегка поднимает и увличивает скейл объекта.
	/// </summary>
	public class UpAndScaleHighlightBehaviour : MonoBehaviour, IHighlightBehaviour
	{
		[SerializeField] private float _moveUpHighlighted = 20f;
		[SerializeField] private float _scaleHighlighted = 1.15f;
		[SerializeField] private float _timeout = 0.1f;

		public void Highlight(bool enabled)
		{
			var targetScale = Vector3.one;
			if (enabled)
				targetScale *= _scaleHighlighted;

			var targetPosition = Vector2.zero;
			if (enabled)
				targetPosition.y += _moveUpHighlighted;

			transform.DOScale(targetScale, _timeout).SetEase(Ease.OutBack);
			(transform as RectTransform).DOAnchorPos(targetPosition, _timeout).SetEase(Ease.OutBack);
		}
	}
}
