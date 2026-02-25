using System.IO;
using UnityEngine;

    /// <summary>
    /// класс для удаления локальных данных пользователя данных
    /// используется как в редакторе, так и в рантайме из кода
    /// </summary>
    public static class UserDataRemover
    {
        public static void FlushUserData()
        {
            PlayerPrefs.DeleteAll();
            var di = new DirectoryInfo(Application.persistentDataPath);

            foreach (var file in di.GetFiles())
            {
                file.Delete(); 
            }
            foreach (var dir in di.GetDirectories())
            {
                dir.Delete(true); 
            }
        }
    }