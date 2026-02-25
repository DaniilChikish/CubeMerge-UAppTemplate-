using DG.Tweening;
using UnityEngine;

namespace UApp.Core.UI.Windows.Controllers
{
    /// <summary>
    /// Контроллер отвечающий за появление и пропадания облачка с подсказкой.
    /// На данный момент(пока нет других поведений) делает появление и убирание через scale.
    /// Для того что бы летать за целевым объектом, при появлении запоминаем цель и в Update становимся на ее позицию
    /// </summary>
    public class TipsComponent : MonoBehaviour
	{
		/// <summary>
		/// Этот Transform будет менять scale при появлении и исчезновении
		/// </summary>
		[SerializeField] private Transform scaleTransform;

		/// <summary>
		/// Стрелка подсказывающая что элемент нужно тянуть
		/// </summary>
		[SerializeField] private GameObject arrow;

		private Transform _target;
		private Tween _scaleTween;
		
		public bool IsShown { get; private set; }

		/// <summary>
		/// Показать облачко. Становится cледит за целью принимая ее позицию.
		/// </summary>
		/// <param name="target">цель к которой нужно привязать облако</param>
		public void ShowTip(Transform target)
		{
			_target = target;
			transform.position = _target.position;
			SetVisible(true);
		}

		private void Update()
		{
			if (_target != null)
				transform.position = _target.position;
		}

		/// <summary>
		/// Спрятать облако
		/// </summary>
		public void HideTip()
		{
			transform.localScale = Vector3.one;
			SetVisible(false);
		}

		/// <summary>
		/// Запускает твин появления и исчезновения.
		/// </summary>
		/// <param name="visible">Бдует ли видмым облако после запуска этого метода. Запустить твин появления или исчезновения</param>
		private void SetVisible(bool visible)
		{
			IsShown = visible;
			
			if(arrow)
				arrow.SetActive(visible);
			
			if (_scaleTween != null && _scaleTween.IsActive()) 
				_scaleTween.Kill();

			if (visible)
			{
				scaleTransform.localScale = Vector3.zero;
				gameObject.SetActive(true);
			}

			var targetScale = visible ? Vector3.one : Vector3.zero;

			_scaleTween = scaleTransform
				.DOScale(targetScale, 0.12f)
				.SetDelay(visible ? .25f : 0)
				.OnComplete(() =>
				{
					if (!visible)
						gameObject.SetActive(false);
				});
		}
	}
}
