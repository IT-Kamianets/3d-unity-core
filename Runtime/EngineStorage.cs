using UnityEngine;

namespace ITKamianets.Engine.Core
{
    /// <summary>
    /// Where a player's own settings are kept on this device: key bindings, volumes, sensitivity.
    /// Keys are namespaced by package, e.g. <c>"input.bindings"</c>, <c>"audio.volume.music"</c>.
    /// Not for game progress shared between devices; that belongs to 3d-unity-firebase.
    /// </summary>
    public interface IEngineStorage
    {
        bool HasKey(string key);
        string GetString(string key, string fallback = null);
        void SetString(string key, string value);
        float GetFloat(string key, float fallback = 0f);
        void SetFloat(string key, float value);
        int GetInt(string key, int fallback = 0);
        void SetInt(string key, int value);
        void Delete(string key);

        /// <summary>Writes pending changes to disk. Called automatically on quit by the default storage.</summary>
        void Save();
    }

    /// <summary>The storage packages use: <see cref="EngineServices"/>' IEngineStorage if one is set, PlayerPrefs otherwise.</summary>
    public static class EngineStorage
    {
        private static readonly IEngineStorage Fallback = new PlayerPrefsStorage();

        public static IEngineStorage Current => EngineServices.TryGet<IEngineStorage>(out var storage) ? storage : Fallback;

        public static bool GetBool(this IEngineStorage storage, string key, bool fallback = false)
        {
            return storage.GetInt(key, fallback ? 1 : 0) != 0;
        }

        public static void SetBool(this IEngineStorage storage, string key, bool value)
        {
            storage.SetInt(key, value ? 1 : 0);
        }

        /// <summary>Reads an object saved with <see cref="SetJson{T}"/> (Unity's JsonUtility: public or [SerializeField] fields).</summary>
        public static T GetJson<T>(this IEngineStorage storage, string key, T fallback = default)
        {
            var json = storage.GetString(key);
            return string.IsNullOrEmpty(json) ? fallback : JsonUtility.FromJson<T>(json);
        }

        public static void SetJson<T>(this IEngineStorage storage, string key, T value)
        {
            storage.SetString(key, JsonUtility.ToJson(value));
        }
    }

    /// <summary>Unity's PlayerPrefs: the registry on Windows, a plist on macOS, browser storage on the web.</summary>
    public sealed class PlayerPrefsStorage : IEngineStorage
    {
        public bool HasKey(string key) => PlayerPrefs.HasKey(key);
        public string GetString(string key, string fallback = null) => PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : fallback;
        public void SetString(string key, string value) => PlayerPrefs.SetString(key, value);
        public float GetFloat(string key, float fallback = 0f) => PlayerPrefs.GetFloat(key, fallback);
        public void SetFloat(string key, float value) => PlayerPrefs.SetFloat(key, value);
        public int GetInt(string key, int fallback = 0) => PlayerPrefs.GetInt(key, fallback);
        public void SetInt(string key, int value) => PlayerPrefs.SetInt(key, value);
        public void Delete(string key) => PlayerPrefs.DeleteKey(key);
        public void Save() => PlayerPrefs.Save();
    }
}
