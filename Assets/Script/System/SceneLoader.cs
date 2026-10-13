using Skybull;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Solar
{
    // public enum ScenesInBuild
    // {
    // 	Login,
    // 	Game,
    // 	Village,
    // 	// Village_Map
    // }

    public static class SceneLoader
    {
        private static readonly List<IOnSceneLoaded> _onSceneLoadedHandles = new List<IOnSceneLoaded>();
        public static readonly List<IOnBeforeLoadScene> _onBeforeLoadSceneHandles = new List<IOnBeforeLoadScene>();
        private static MonoBehaviour _context;

        private static readonly List<IOnSceneLoaded> _onLoadedCached = new List<IOnSceneLoaded>();
        private static readonly List<IOnBeforeLoadScene> _onBeforeCached = new List<IOnBeforeLoadScene>();

        /// <summary>
        /// Get & Parse Current Scene
        /// </summary>
        /// <returns></returns>
        public static string GetCurrentScene()
        {
            // var sceneName = SceneManager.GetActiveScene().name;
            // if (false == Enum.TryParse(sceneName, out ScenesInBuild scene))
            // {
            // 	Logs.Error($"Cant parse scene name: {sceneName} To Enum `ScenesInBuild`. Need to Update ScenesInBuild.");
            // }
            return SceneManager.GetActiveScene().name;
        }

        /// <summary>
        /// Current Loading Scene
        /// </summary>
        public static string CurrentLoadingScene { get; private set; }

        public static void Init(MonoBehaviour go)
        {
            _context = go;

            _onBeforeLoadSceneHandles.Clear();
            _onSceneLoadedHandles.Clear();

            AddHandle(_context.gameObject);
        }

        private static void AddHandles(GameObject gameObject)
        {
            // on loaded
            _onLoadedCached.Clear();
            gameObject.GetComponents(_onLoadedCached);

            _onSceneLoadedHandles.AddRange(_onLoadedCached);

            // before load scene
            _onBeforeCached.Clear();
            gameObject.GetComponents(_onBeforeCached);

            _onBeforeLoadSceneHandles.AddRange(_onBeforeCached);
        }

        private static void RemoveHandles(GameObject gameObject)
        {
            _onLoadedCached.Clear();
            gameObject.GetComponents(_onLoadedCached);

            foreach (var onSceneLoaded in _onLoadedCached)
            {
                _onSceneLoadedHandles.Remove(onSceneLoaded);
            }

            _onBeforeCached.Clear();
            gameObject.GetComponents(_onBeforeCached);

            foreach (var beforeLoadScene in _onBeforeCached)
            {
                _onBeforeLoadSceneHandles.Remove(beforeLoadScene);
            }
        }


        public static void AddHandle<T>(T handle) where T : class
        {

            if (handle is GameObject go)
            {
                AddHandles(go);
                return;
            }

            if (handle is IOnBeforeLoadScene beforeLoadScene)
                _onBeforeLoadSceneHandles.Add(beforeLoadScene);

            if (handle is IOnSceneLoaded onSceneLoaded)
                _onSceneLoadedHandles.Add(onSceneLoaded);
        }


        public static void RemoveHandle<T>(T handle) where T : class
        {
            if (handle is GameObject go)
            {
                RemoveHandles(go);
                return;
            }

            if (handle is IOnBeforeLoadScene beforeLoadScene)
                _onBeforeLoadSceneHandles.Remove(beforeLoadScene);

            if (handle is IOnSceneLoaded onSceneLoaded)
                _onSceneLoadedHandles.Remove(onSceneLoaded);
        }

        public static IEnumerator UnloadScene(string unloadScene)
        {
            Logs.Info($"Unload Scene: {unloadScene}");
            yield return SceneManager.UnloadSceneAsync(unloadScene, UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);

            Resources.UnloadUnusedAssets();
            yield return null;
        }

        // public static IEnumerator LoadScene(ScenesInBuild nextSceneInBuild, LoadSceneMode loadSceneMode)
        // {
        // 	yield return LoadScene(nextSceneInBuild.ToString(), loadSceneMode);
        // }

        public static IEnumerator LoadScene(string nextSceneName, LoadSceneMode loadSceneMode, bool reload = false)
        {
            Logs.Info($"Start Load Scene: {nextSceneName}");

            CurrentLoadingScene = nextSceneName;

            if (reload == false)
            {
                if (loadSceneMode == LoadSceneMode.Single)
                    OnBeforeLoadScene();
            }


            yield return SceneManager.LoadSceneAsync(nextSceneName, loadSceneMode);
            yield return null;

            if (loadSceneMode == LoadSceneMode.Single)
                OnSceneLoaded();
        }

        private static void OnBeforeLoadScene()
        {
            for (int i = _onBeforeLoadSceneHandles.Count - 1; i >= 0; i--)
            {
                var handle = _onBeforeLoadSceneHandles[i];
                if (null != handle)
                    handle.OnBeforeLoadScene();
                else
                    _onBeforeLoadSceneHandles.RemoveAt(i);
            }
        }

        private static void OnSceneLoaded()
        {
            for (int i = _onSceneLoadedHandles.Count - 1; i >= 0; i--)
            {
                var handle = _onSceneLoadedHandles[i];
                if (null != handle)
                    handle.OnSceneLoaded();
                else
                    _onSceneLoadedHandles.RemoveAt(i);
            }
        }
    }
}