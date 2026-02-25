using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace UApp.Core.DataModels.Parsers
{
    public static class BinaryParser
    {
        private const string FileExtension = ".bytes";
        private const string EditorFileExtension = ".json";

        private static readonly ushort SecretKey = 0x0228;

        private static string _pass
        {
            get
            {
                char TopSecret(char character, ushort secretKey)
                {
                    character = (char) (character ^ secretKey);
                    return character;
                }

                var ch = "Enx1unity5".ToArray();
                var newStr = "";
                foreach (var c in ch)
                    newStr += TopSecret(c, SecretKey);
                return newStr;
            }
        }

        public static async UniTask SerializeAsync(string dataPath, string name,
            Dictionary<string, object> data)
        {
            await Task.Run(() => Serialize(data, dataPath, name));
        }
        public static async UniTask SerializeAsync<T>(T data, string dataPath, string name, bool saveDecrypted = true)
        {
            await Task.Run(() => Serialize(data, dataPath, name, saveDecrypted));
        }

        /// <summary>
        /// Serialize, encrypt and write datafile
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        /// <param name="dataPath"></param>
        /// <param name="name"></param>
        /// <param name="saveDecrypted"></param>
        /// <returns>Out file path</returns>
        public static void Serialize<T>(T data, string dataPath, string name, bool saveDecrypted = true)
        {
            var path = Path.Combine(dataPath,
                name + FileExtension);

            if (!Directory.Exists(Path.Combine(dataPath)))
            {
                try
                {
                    Directory.CreateDirectory(
                        Path.Combine(dataPath));
                }
                catch (Exception e)
                {
                    Debug.LogError("Fail to create Directory. " + e.Message);
                    return;
                }
            }
            string json;

            try
            {
                json = JsonConvert.SerializeObject(data, Formatting.None);
            }
            catch (Exception e)
            {                            
                Debug.LogError($"Serialise Fail {name} {Environment.NewLine}{e.Message} {Environment.NewLine}StackTrace: {e.StackTrace}");
                return;
            }

            var bytes = CryptographyParser.Encryption(json, _pass);

            try
            {
                using (StreamWriter writer = new StreamWriter(path, false)) // Використовуємо StreamWriter
                {
                    if (!writer.BaseStream.CanWrite)
                    {
                        throw new Exception($"Can't write file {path}");
                    }

                    writer.BaseStream.Write(bytes, 0, bytes.Length);
                    writer.Close();
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to serialize {name}. {Environment.NewLine}{e.Message} {Environment.NewLine}StackTrace: {e.StackTrace}");
                return;
            }

#if UNITY_EDITOR
            if (saveDecrypted)
            {
                if (!Directory.Exists(dataPath + "_decrypted"))
                    Directory.CreateDirectory(dataPath + "_decrypted");
                var sw = new StreamWriter(Path.Combine(dataPath + "_decrypted", name + EditorFileExtension));
                sw.Write(json);
                sw.Close();
            }
#endif
        }
        public static bool FileExists(string dataPath, string name)
        {
            var path = Path.Combine(dataPath, name + FileExtension);
            return File.Exists(path);
        }
        public static async UniTask<Dictionary<string, object>> DeserializeAsync(string dataPath, string name)
        {
            return await Task.Run(() => Deserialize<Dictionary<string, object>>(dataPath, name));
        }
        public static async UniTask<T> DeserializeAsync<T>(string dataPath, string name)
        {
            return await Task.Run(() => Deserialize<T>(dataPath, name));
        }

        public static T Deserialize<T>(string dataPath, string name)
        {
            var path = Path.Combine(dataPath,
                name + FileExtension);

            T data;

            if (File.Exists(path))
            {
                try
                {
                    var bytes = File.ReadAllBytes(path);
                    var json = CryptographyParser.Decryption(bytes, _pass);

                    data = JsonConvert.DeserializeObject<T>(json);
                }
                catch (Exception e)
                {
                    throw new Exception($"Failed to deserialize {name}. Reason: {e.Message}");
                }
            }
            else
            {
                throw new Exception($"Failed to deserialize {name}. File missing");
            }

            return data;
        }

        public static T Deserialize<T>(byte[] bytes)
        {
            T data;

            try
            {
                var json = CryptographyParser.Decryption(bytes, _pass);

                data = JsonConvert.DeserializeObject<T>(json);
            }
            catch (Exception e)
            {
                throw new Exception($"Failed to deserialize bytes. Reason: {e.Message}");
            }

            return data;
        }
    }
}