using UApp.Client.Installers;
using UnityEngine;
using Zenject;

namespace CubeMerge.Game
{
    public class GameSceneInstaller : MonoInstaller
    {
        [SerializeField] private MergeController mergeController;
        [SerializeField] private DragNDropCube dragNDropCube;
        [SerializeField] private MergeBoosterController boosterController;
        [SerializeField] private GameUIController gameUIController;
        public override void InstallBindings()
        {
            Container.BindInstance(dragNDropCube);
            Container.BindInstance(mergeController);
            Container.BindInstance(boosterController);
            Container.BindInstance(gameUIController);
            var sceneloader = Container.Resolve<SceneLoader>();
            sceneloader.RegisterForInit(dragNDropCube);
            sceneloader.RegisterForInit(mergeController);
            sceneloader.RegisterForInit(boosterController);
            sceneloader.RegisterForInit(gameUIController);
        }
    }
}
