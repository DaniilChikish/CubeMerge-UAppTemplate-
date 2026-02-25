using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UApp.Core.Main.Interfaces;

namespace UApp.Core.DataModels.Interfaces
{
    /// <summary>
    /// Осуществляет авторизацию игрока на бэкенде. 
    /// </summary>
    public interface ISyncService
    {
        /// <summary>
        /// Отсылет Push запрос на бэкенд - на сервер уходят все измененные данные
        /// </summary>
        void Push(Dictionary<string, object> data);
        UniTask<ISyncPushResponse> PushAsync(Dictionary<string, object> data);

        /// <summary>
        /// Отсылет Pull запрос на бэкенд. В ответ приходят измененные публичные и приватные данные от бэкенда
        /// </summary>
        void PullRequest();
        UniTask<ISyncPullResponse> PullAsync();

        /// <summary>
        /// Осуществляет поиск предыдущего прогресса игрока, если он существует.
        /// Если у игрока существует более одного предыдущего прогресса, то возвращается тот, что имеет более поздний LastVisit параметр.
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        UniTask<IProgressResponse> FindProgressAsync(Dictionary<string, object> ids);
       
        /// <summary>
        /// Отсылет Pull запрос на бэкенд. В ответ приходят приватные данные указанной модели
        /// </summary>
        /// <param name="dataName">Имя модели</param>
        /// <returns></returns>
        UniTask<Dictionary<string, object>> PullPrivateModelAsync(string dataName);
        
        /// <summary>
        /// отсылает запрос на удаления профайла игрока
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        UniTask<IBooleanResponse> DeleteProfile(int userId);
        /// <summary>
        /// Запрос синхронизации времени
        /// </summary>
        /// <returns></returns>
        UniTask<IGetTimeResponse> SyncTime();
    }
}