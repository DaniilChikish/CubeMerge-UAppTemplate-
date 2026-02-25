using UnityEngine;
using System;

namespace UApp.Client.Media.Interpolation
{
	/// <summary>
	/// Интерфейс для интерполяции перемещения по позиции 
	/// </summary>
	public interface IInterpolatePositionController : IDisposable
	{
		/// <summary>
		/// ВЫзвать и начать интерполяцию по позиции
		/// </summary>
		void CallInterpolate(Vector3 setPosition);
		/// <summary>
		/// Назначить объект (transform) над которым будет осуществляться перемещение
		/// </summary>
		void SetTransformOfMoving(Transform setTransform);
		/// <summary>
		/// Переназначить параметры для интерполяции
		/// </summary>
		void SetInterpolationParams(InterpolationParams interParams);
    }
}

