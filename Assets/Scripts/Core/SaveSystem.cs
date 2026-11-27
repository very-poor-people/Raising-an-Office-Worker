using System;
using System.IO;
using UnityEngine;

namespace OfficeWorker.Core
{
    public static class SaveSystem
    {
        public static void Save(GameState state, string filePath, long nowUtcTicks)
        {
            if (state == null || string.IsNullOrEmpty(filePath))
            {
                return;
            }

            state.Normalize();
            state.lastSavedUtcTicks = nowUtcTicks;
            string json = JsonUtility.ToJson(state, true);

            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string tmpPath = filePath + ".tmp";
            string bakPath = filePath + ".bak";

            File.WriteAllText(tmpPath, json);
            if (File.Exists(filePath))
            {
                File.Copy(filePath, bakPath, overwrite: true);
                File.Delete(filePath);
            }

            File.Move(tmpPath, filePath);
        }

        public static GameState Load(string filePath, long nowUtcTicks)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return GameState.CreateDefault(nowUtcTicks);
            }

            if (TryReadState(filePath, out GameState primary))
            {
                return primary;
            }

            string bakPath = filePath + ".bak";
            if (TryReadState(bakPath, out GameState backup))
            {
                return backup;
            }

            return GameState.CreateDefault(nowUtcTicks);
        }

        private static bool TryReadState(string path, out GameState state)
        {
            state = null;
            if (!File.Exists(path))
            {
                return false;
            }

            try
            {
                string json = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return false;
                }

                state = JsonUtility.FromJson<GameState>(json);
                if (state == null)
                {
                    return false;
                }

                state.Normalize();
                return true;
            }
            catch (Exception)
            {
                state = null;
                return false;
            }
        }
    }
}
