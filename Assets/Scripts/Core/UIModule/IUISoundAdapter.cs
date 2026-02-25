using UApp.Core.Main.Interfaces;
using UnityEngine;

namespace UApp.Core.UI
{
    public interface IUISoundAdapter : ISoundAdapter
    {
        /// <summary>
        /// Запустить звук по ключу. Возвращает AudioSource запущеного звука если по ключу что-либо найдено, либо null если звука по указанному ключу нету
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public AudioSource PlaySoundButton(string key);
        public AudioSource PlaySoundWindow(string key);

        public AudioSource PlaySoundOther(string name);
    }
}
