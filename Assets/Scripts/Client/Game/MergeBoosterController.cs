using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using UApp.Core.Main.Interfaces;
using UniRx;
using UnityEngine;
using Zenject;

namespace CubeMerge.Game
{
    public class MergeBoosterController : MonoBehaviour, IInitializableMono
    {
        [SerializeField] private Transform _leftAnchor;
        [SerializeField] private Transform _rightAnchor;
        [SerializeField] private ParticleSystem _mergeFX;

        private BoolReactiveProperty _isAvailable = new BoolReactiveProperty();
        private bool _mergeInProcess;
        [Inject] private MergeController _mergeController;
        public IReadOnlyReactiveProperty<bool> IsAvailable => _isAvailable;
        public void Initialize()
        {
            _mergeController.ActiveCubes.ObserveCountChanged().Subscribe(OnCountChanged).AddTo(this);
        }

        public async UniTask InitializeAsync()
        {
        }
        private void OnCountChanged(int count)
        {
            CheckAvailability();
        }
        private void CheckAvailability()
        {
            if (_mergeInProcess)
            {
                _isAvailable.Value = false;
                return;
            }
            var available = false;
            var containsFirst = new List<int>();
            foreach (var cube in _mergeController.ActiveCubes)
            {
                if (containsFirst.Contains(cube.Score))
                {
                    available = true;
                    break;
                }
                else
                {
                    containsFirst.Add(cube.Score);
                }
            }
            _isAvailable.Value = available;
        }

        public void DoMerge()
        {
            _mergeInProcess = true;
            _isAvailable.Value = false;
            var pair = GetTopCubes(_mergeController.ActiveCubes.ToList());

            pair.cubeA.body.isKinematic = true;
            pair.cubeB.body.isKinematic = true;
            pair.cubeA.collider.enabled = false;
            pair.cubeB.collider.enabled = false;

            var sequence = DOTween.Sequence();
            var subsequenceA = DOTween.Sequence();
            subsequenceA.Join(pair.cubeA.transform.DOMove(_leftAnchor.transform.position, 1).SetEase(Ease.InOutQuad));
            subsequenceA.Join(pair.cubeB.transform.DOMove(_rightAnchor.transform.position, 1).SetEase(Ease.InOutQuad));

            var subsequenceB = DOTween.Sequence();
            var center = (_leftAnchor.transform.position + _rightAnchor.transform.position) / 2;
            subsequenceB.Join(pair.cubeA.transform.DOMove(center, 0.4f).SetEase(Ease.InBack));
            subsequenceB.Join(pair.cubeB.transform.DOMove(center, 0.4f).SetEase(Ease.InBack));

            sequence.Append(subsequenceA).Append(subsequenceB).OnComplete(() => {
                _mergeInProcess = false;
                _mergeController.Merge(pair.cubeA, pair.cubeB);
                pair.cubeA.body.isKinematic = false;
                pair.cubeB.body.isKinematic = false;
                pair.cubeA.collider.enabled = true;
                pair.cubeB.collider.enabled = true;
                _mergeFX.Play();
            });
        }

        private (MergeCube cubeA, MergeCube cubeB) GetTopCubes(List<MergeCube> cubes)
        {
            MergeCube cubeA = null, cubeB = null;

            int maxSharedScore = int.MinValue;
            bool pairFound = false;

            Dictionary<int, MergeCube> seenScores = new Dictionary<int, MergeCube>();

            foreach (var currentCube in cubes)
            {
                if (!currentCube.gameObject.activeInHierarchy) continue;

                int currentScore = currentCube.Score;

                if (seenScores.TryGetValue(currentScore, out MergeCube matchedCube))
                {
                    if (!pairFound || currentScore > maxSharedScore)
                    {
                        maxSharedScore = currentScore;
                        cubeA = matchedCube;
                        cubeB = currentCube;
                        pairFound = true;
                    }
                }
                else
                {
                    seenScores[currentScore] = currentCube;
                }
            }

            return (cubeA, cubeB);
        }
        public void Dispose()
        {
        }
    }
}
