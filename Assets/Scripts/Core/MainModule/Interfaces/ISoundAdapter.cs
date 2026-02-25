using System;
using System.Collections.Generic;
using UnityEngine;

namespace UApp.Core.Main.Interfaces
{
	/// <summary>
	/// Интерфейс для адптера-прослойки между SoundManager и другими "пользователями". 
	/// </summary>
	public interface ISoundAdapter
	{		
		/// <summary>
		/// Установить громкость музыки.
		/// </summary>
		/// <param name="level"></param>
		public void SetMusicLevel(float level, bool isSave = true);
		/// <summary>
		/// Установить громкость всех звуков.
		/// </summary>
		/// <param name="level"></param>
		public void SetSoundLevel(float level);

		/// <summary>
		/// Возвращает текущую громкость музыки
		/// </summary>
		public float MusicLevel { get; }
		/// <summary>
		/// Возвращает текущую громкость звуков
		/// </summary>
		public float SoundLevel { get; }

        bool IsMutedMusic();
		bool IsMutedSounds();

        ISoundKeysContainer SoundKeys {  get; }
	}
    public interface ISoundKeysContainer
    {
        bool IsReady { get; }
    }
}
