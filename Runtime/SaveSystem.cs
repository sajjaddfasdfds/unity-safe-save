using System;
using System.IO;
using UnityEngine;

namespace SafeSave
{
    /// <summary>Saves any [Serializable] class to a named slot.</summary>
    public static class SaveSystem
    {
        public static void Save<T>(string slot, T data) where T : class
        {
            if (data == null) throw new ArgumentNullException("data");
            SaveFile.Write(PathFor(slot), JsonUtility.ToJson(data));
        }

        /// <summary>Returns the saved data, or a new object if no usable save exists.</summary>
        public static T Load<T>(string slot) where T : class, new()
        {
            string json;
            return SaveFile.TryRead(PathFor(slot), out json) ? JsonUtility.FromJson<T>(json) : new T();
        }

        public static void Delete(string slot)
        {
            SaveFile.Delete(PathFor(slot));
        }

        static string PathFor(string slot)
        {
            if (string.IsNullOrEmpty(slot) || slot.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                throw new ArgumentException("Slot must be a valid file name.", "slot");

            return Path.Combine(Application.persistentDataPath, "saves", slot + ".sav");
        }
    }
}
