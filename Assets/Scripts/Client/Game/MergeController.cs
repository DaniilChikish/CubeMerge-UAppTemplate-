using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UApp.Core.Main.Interfaces;
using UniRx;
using UnityEngine;
using Utility.Randomizer;
using Zenject;

namespace CubeMerge.Game
{
    public class MergeController : MonoBehaviour, IInitializableMono
    {
        [SerializeField] public MergeCube _cubePrefab;
        [SerializeField] private int _initialPoolSize = 10;
        [SerializeField] private Transform _spawnAnchor;

        [Inject] DragNDropCube _dragNDropCube;
        [Inject] DiContainer _diContainer;
        private Queue<MergeCube> _cubePool = new Queue<MergeCube>();
        private IReactiveCollection<MergeCube> _activeCubes = new ReactiveCollection<MergeCube>();

        public IReadOnlyReactiveCollection<MergeCube> ActiveCubes => _activeCubes;
        public void Initialize()
        { 
            InitializePool();
        }

        public async UniTask InitializeAsync()
        {
            await UniTask.Yield();
            NextCube();
        }

        public void Dispose()
        {
        }

        private void InitializePool()
        {
            for (int i = 0; i < _initialPoolSize; i++)
            {
                var newCube = _diContainer.InstantiatePrefabForComponent<MergeCube>(_cubePrefab, transform);
                newCube.gameObject.SetActive(false);
                _cubePool.Enqueue(newCube);
            }
        }

        public void NextCube()
        {
            var cube = Spawn();
            _dragNDropCube.SetCube(cube);
        }
        private MergeCube Spawn()
        {
            MergeCube cube;

            if (_cubePool.Count > 0)
            {
                cube = _cubePool.Dequeue();
            }
            else
            {
                cube = Instantiate(_cubePrefab, transform);
            }

            cube.transform.position = _spawnAnchor.position;
            cube.transform.rotation = Quaternion.identity;
            cube.gameObject.SetActive(true);
            cube.ResetPhysics();

            int score;
            if (UnevenDice.Throw(0.25f))
            {
                score = 4;
            }
            else
            {
                score = 2;
            }
            cube.Initialize(score, this);
            _activeCubes.Add(cube);
            return cube;
        }

        public void Merge(MergeCube cubeA, MergeCube cubeB)
        {
            if (!cubeA.gameObject.activeInHierarchy || !cubeB.gameObject.activeInHierarchy)
                return;

            float speedA = cubeA.body.linearVelocity.sqrMagnitude;
            float speedB = cubeB.body.linearVelocity.sqrMagnitude;

            MergeCube fasterCube;
            MergeCube slowerCube; 

            if (speedA > speedB)
            {
                fasterCube = cubeA;
                slowerCube = cubeB;
            }
            else
            {
                fasterCube = cubeB;
                slowerCube = cubeA;
            }

            fasterCube.Initialize(fasterCube.Score * 2, this);
            fasterCube.PlayMergeFX();
            ReturnToPool(slowerCube);
        }

        public void ReturnToPool(MergeCube cube)
        {
            cube.gameObject.SetActive(false);
            _activeCubes.Remove(cube);
            _cubePool.Enqueue(cube);
        }
    }
}
