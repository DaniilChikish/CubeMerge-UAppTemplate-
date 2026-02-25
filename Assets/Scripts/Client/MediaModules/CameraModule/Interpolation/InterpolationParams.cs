using UnityEngine;

namespace UApp.Client.Media.Interpolation
{
	/// <summary>
	/// Структура параметров для интерполяции
	/// </summary>
	[System.Serializable]
	public struct InterpolationParams
    {
		/// <summary>
		/// Время за которое должно быть реализована интерполяции от начального до конечного состояния
		/// </summary>
		public float Duration;
		/// <summary>
		/// Кривая через которую переопределяется интерполяция
		/// </summary>
		public AnimationCurve AnimCurve;
		/// <summary>
		/// Фильтр для осей, значение "0" – обозначает что ось не будет использована для интерполяции
		/// </summary>
		public Vector3 AxisesFilter;

		public InterpolationParams(float duration)
        {
			Duration = duration;
			AnimCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
			AxisesFilter = Vector3.one;
		}
	}
}