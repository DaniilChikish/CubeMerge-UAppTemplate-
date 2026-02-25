using System.Collections.Generic;
using System.IO;
using UnityEngine;

#if UNITY_EDITOR    

namespace Utility
{
    /// <summary>
	/// Класс-утилита для кастомного парса ассетов с помощью <see cref="System.IO.DirectoryInfo"/>. Конвертирует в generic type <see cref="UnityEngine.Object"/>
    /// Можно указывая путь в папку с проектом, получать ассет или коллекцию из них, например при работе различных других Editor инструментов
	/// </summary>
    public static class CustomFilesLoaderUtility
    {
        private const string prefixAsset = "Assets";

        /// <summary>
        /// Логика попытки получения из одного файла в конкретный тип cref="UnityEngine.Object"/>
        /// Пример: <param name="relativePathWithNameAndType"> как "SomeFolder/SampleAnimClip.anim", тогда получим объект типа .anim (анимационный клип), 
        /// </summary>
        public static T GetLoadAssetWithRelativePathAndName<T>(string relativePathWithNameAndType) where T : Object
        {
            T loadedAsset = (T)UnityEditor.AssetDatabase.LoadAssetAtPath(relativePathWithNameAndType, typeof(T));
            if (loadedAsset == null)
            {
                Debug.LogWarning("relativePathWithNameAndType doesnt load: " + relativePathWithNameAndType);
            }
            return loadedAsset;
        }

        /// <summary>
        /// Получить и записать в лист полученные объекты
        /// Пример: <param name="relativeOPathForDirectoryWithoutAssets"> как "SomeFolder/SampleAnimClip.anim", тогда получим объект типа .anim (анимационный клип), 
        /// если он находится по пути "Assets/SomeFolder/SampleAnimClip.anim", который будет записан в параметр ссылочного листа <param name="_bodyList">
        /// </summary>
        public static void GetLoadAssetWithRelativePathAndNameList<T>(string relativeOPathForDirectoryWithoutAssets, ref List<T> _bodyList) where T : Object
        {
            //paths:
            string relativePathForAssets = prefixAsset + relativeOPathForDirectoryWithoutAssets;

            DirectoryInfo dir = new DirectoryInfo(Application.dataPath + relativeOPathForDirectoryWithoutAssets);
            FileInfo[] info = dir.GetFiles(); //"*.anim*"

            foreach (FileInfo f in info)
            {
                Debug.Log(".Name = " + f.Name);
            }

            _bodyList.Clear();

            foreach (var item in info)
            {
                try
                {
                    string relativePath = relativePathForAssets + item.Name;
                    Debug.Log("relativePath " + relativePath);

                    T bufferLoadSingle = GetLoadAssetWithRelativePathAndName<T>(relativePath);
                    if (bufferLoadSingle != null)
                        _bodyList.Add(bufferLoadSingle);
                }
                catch (System.Exception ex)
                {
                    Debug.Log("SystemDirectoryLoad ex.mess " + ex.Message);
                }
            }

            Debug.Log("_bodyList.Count = " + _bodyList.Count);
        }
    }
}

#endif