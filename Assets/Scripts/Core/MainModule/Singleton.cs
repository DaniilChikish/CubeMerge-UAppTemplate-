using UnityEngine;
using Zenject;

namespace UApp.Core.Main
{
	/// <summary>
	/// Singleton base class that will cause any inheriting class to create itself when referenced in any way at all.
	/// </summary>
	public class Singleton<T> where T : Singleton<T>, IInitializable
	{

		/// <summary>
		/// Gets or sets the instance.
		/// </summary>
		/// <value>
		/// The instance.
		/// </value>
		private static T _mInstance;
		public static T Instance
		{
			get
			{
				if (_mInstance == null)
				{
					Debug.LogError("Try access to uninitialized singleton.");
				}

				return _mInstance;
			}
			set
			{
				_mInstance = value as T;
			}
		}
	}
}
