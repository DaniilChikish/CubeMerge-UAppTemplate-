using System;
using UApp.Core.InputOutput.Behaviours;
using UApp.Core.InputOutput.Interfaces;
using UApp.Core.InputOutput.Signals;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using UniRx;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace UApp.Core.InputOutput
{
    /// <summary>
    /// Менеджер камер, управляет добавлением, включением/отключением камер для дополнительных локаций
    /// </summary>
    public class CamerasManager : ICamerasManager
    {
        private IAssetService _assetService;
        private DiContainer _diContainer;
        private ICameraController _hiddenCamera;
        
        private BaseCameraBehaviour.ZoomAndSizeCameraData _baseCameraSavedData;

        public ICameraController CurrentCameraController { get; private set; }
        public Camera CurrentCamera { get; private set; }

        public CamerasManager(IAssetService assetService, DiContainer diContainer)
        {
            _assetService = assetService;
            _diContainer = diContainer;

            CurrentCamera = Camera.main;
        }
        
        public async void AddExtraCamera(string id, string path)
        {
            // сохраняем текущие значения статических свойств бихейворов у базовой камеры
            _baseCameraSavedData = BaseCameraBehaviour.GetCurrentCameraData();
            // и сбрасываем их дефолтным значениям, для корректной работы новой созданной камеры
            BaseCameraBehaviour.ResetZoomAndSizeCameraData();
            CurrentCameraController.DisposeSubscriptions();
            
            // создаем новую камеру дополнительной локации
            var extraCameraRef = await _assetService.GetAssetAsync<GameObject>($"{path}.prefab", GetType());
            var camera = _diContainer.InstantiatePrefabForComponent<ICameraController>(extraCameraRef);

            // отключаем базовую камеру
            CurrentCameraController.gameObject.SetActive(false);
            _hiddenCamera = CurrentCameraController;
            
            camera.gameObject.name = id;
            CurrentCameraController = camera;
            CurrentCamera = CurrentCameraController.Camera;
        }

        public void RemoveExtraCamera()
        {
            // возвращаем статическим свойствам бихейворов базовой камеры сохраненные значения
            BaseCameraBehaviour.SetSavedCameraData(_baseCameraSavedData);
            // включаем базовую камеру
            _hiddenCamera.gameObject.SetActive(true);
            // удаляем камеру дополнительной локации
            Object.Destroy(CurrentCameraController.gameObject);
            
            CurrentCameraController = _hiddenCamera;
            CurrentCameraController.AddListeners();
            CurrentCamera = CurrentCameraController.Camera;
        }

        public void SubstituteCamera(ICameraController controller)
        {
            if (CurrentCameraController != null)
            {
                CurrentCameraController?.DisposeSubscriptions();
                //CurrentCameraController?.gameObject.SetActive(false);            
            }

            CurrentCameraController = controller;
            CurrentCameraController.AddListeners();
            CurrentCamera = CurrentCameraController.Camera;
            CurrentCamera.gameObject.tag = "MainCamera";
        }
    }
}