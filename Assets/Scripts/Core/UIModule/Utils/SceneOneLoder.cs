using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace UApp.Core.SceneManagement
{
    public class SceneOneLoder : MonoBehaviour
    {
        [SerializeField] private int _sceneToLoadIndex = 1;
        private AsyncOperation async;
        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            StartCoroutine(LoadNextScene());
            SceneManager.LoadScene(_sceneToLoadIndex);
        }
        private IEnumerator LoadNextScene()
        {
            // Start an asynchronous operation to load the scene that was passed to the LoadNewScene coroutine.
            async = SceneManager.LoadSceneAsync(_sceneToLoadIndex);
            //async.allowSceneActivation = false;
            // While the asynchronous operation to load the new scene is not yet complete, continue waiting until it's done.
            while (!async.isDone)
            {
                float progress = async.progress / 0.9f;
                //bar.fillAmount = progress;

                yield return null;
            }
            //async.allowSceneActivation = true;
        }
        private void OnDestroy()
        {
        }
    }
}