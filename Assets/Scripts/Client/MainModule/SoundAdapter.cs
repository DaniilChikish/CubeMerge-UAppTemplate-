using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using UApp.Core.UI;
using UApp.Core.UI.Interfaces;
using UniRx;
using UnityEngine;
using Zenject;

namespace UApp.Client.Media
{
    /// <summary>
    /// Адаптер-прослойка между SoundManager и другими "пользователями". 
    /// Иммет статическое свойство Instance для доступа в любом месте, даже там где "не доступен Inject".
    /// На старте асинхронно инстанциирует объект SoundManager (берет его в адрессеблах)
    /// Когда SoundManager создастся и для него отработает Старт, он вызовет SoundManagerReadyEvent на которое подписан данный
    /// адаптер. Подписчик этого события OnSoundManagerReadyHandler что будет означать что можно работать со звуками
    /// по сигналу <see cref="OnLoadingScreenClosedSignal"/> сначала запустит стартовый джингл и по окончанию включит 
    /// остальные звуки и музыку. Громкость мелодии и  звуков сохраненны в PlayerPrefs.
    /// Также следит чтобы небыло повторяющихся одних и тех же звуков слишком часто, если копия этого звука только что 
    /// начала воспроизводится, новая копия не будет запущена.
    /// </summary>
    public class SoundAdapter : BaseAsyncBootable, ISoundAdapter, IUISoundAdapter
	{
		private static ISoundAdapter _instance;
		public static ISoundAdapter Instance => _instance;

		private const string MUSIC_LEVEL_PREFS_KEY = "MUSIC_LEVEL_KEY";
		private const string SOUND_LEVEL_PREFS_KEY = "SOUND_LEVEL_KEY";

		private readonly DiContainer _diContainer;
		private readonly IAssetService _addressableAssetService;

		/// <summary>
		/// Словар всех запущенных звуков и времени когда они были запущены.
		/// Нужно для решения проблемы спама идентичных звуков из-за чего растет громкость этого звука. 
		/// Например когда монетки прилетают.
		/// </summary>
		private Dictionary<string, float> _soundsTimeout = new Dictionary<string, float>();
		private Dictionary<string, AudioSource> _ambients = new Dictionary<string, AudioSource>();
		private bool _isManagerReady;
		private HorizonSoundKeysContainer _soundKeysContainer = new HorizonSoundKeysContainer();
		protected override List<Type> Dependencies => new List<Type> { typeof(IWindowManager) };

        #region Base
		public SoundAdapter(DiContainer diContainer, IAssetService addressableAssetService) : base()
		{
			_diContainer = diContainer;
			_addressableAssetService = addressableAssetService;
		}

		public override async UniTask InitializeAsync()
		{
			MessageBroker.Default.Receive<OnLoadingScreenClosedSignal>().Subscribe(OnLoadingScreenClosed).AddTo(disposables);

			await new WaitUntil(() => _soundKeysContainer.IsReady);

			var prefab = await _addressableAssetService.GetAssetAsync<GameObject>("Prefabs/SoundManager.prefab", this.GetType());



			_addressableAssetService.ReleaseAsset("Prefabs/SoundManager.prefab", this.GetType());
		}


		private void OnLoadingScreenClosed(OnLoadingScreenClosedSignal signal)
		{
		}
		
		public void SetMusicLevel(float level, bool isSave = true)
		{
			MusicLevel = level;
		}

		public void SetSoundLevel(float level)
		{
			SoundLevel = level;
		}

		/// <summary>
		/// Текущая громкость музыки, сохраняется в PlayerPrefs.
		/// </summary>
		public float MusicLevel
		{
			get
			{
				return PlayerPrefs.GetFloat(MUSIC_LEVEL_PREFS_KEY, 1);
			}
			private set
			{
				PlayerPrefs.SetFloat(MUSIC_LEVEL_PREFS_KEY, value);
			}
		}

		/// <summary>
		/// Текущая громкость всех звуков, сохраняется в PlayerPrefs.
		/// </summary>
		public float SoundLevel
		{
			get
			{
				return PlayerPrefs.GetFloat(SOUND_LEVEL_PREFS_KEY, 1);
			}
			private set
			{
				PlayerPrefs.SetFloat(SOUND_LEVEL_PREFS_KEY, value);
			}
		}

		public bool IsMutedSounds()
		{
			return SoundLevel == 0;
		}
		public bool IsMutedMusic()
		{
			return MusicLevel == 0;
		}
		public ISoundKeysContainer SoundKeys => _soundKeysContainer;
        #endregion

        #region UI sound
		public AudioSource PlaySoundButton(string name)
		{
			string output = Regex.Replace(name, "(?<=[a-z])(?=[A-Z])", "_$0");
			Debug.Log(name + " | " + output);

			return null;
		}

		public AudioSource PlaySoundWindow(string name)
		{
			string output = Regex.Replace(name, "(?<=[a-z])(?=[A-Z])", "_$0");
			Debug.Log(name + " | " + output);

			return null;
		}

        public AudioSource PlaySoundOther(string name)
		{
			Debug.Log(name);
			switch (name)
			{
			}
			return null;
		}
        #endregion
    }
}
