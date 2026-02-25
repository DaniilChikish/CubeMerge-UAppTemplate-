using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Zenject;

namespace CubeMerge.Game
{
    public class MergeCube: MonoBehaviour
    {
        [SerializeField] private List<TextMeshPro> _numbers;
        [SerializeField] private Renderer _renderer;
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private Collider _collider;
        [SerializeField] private ParticleSystem _mergeFX;
        private MergeController _mergeController;
        public Rigidbody body => _rigidbody;
        public new Collider collider => _collider;
        public int Score { get; private set; }
        private Material _material;
        public void Initialize(int score, MergeController mergeController)
        {
            _mergeController = mergeController;
            Score = score;
            _material = _renderer.material;
            UpdateView();
        }
        public void UpdateView() 
        {
            foreach (var tmp in _numbers) 
            {
                tmp.text = Score.ToString();
            }
            var lg = Mathf.Log(Score, 2);
            _material.color = new Color(lg * 0.1f, 0, 1 - (lg * 0.1f), 1);
        }
        public void ResetPhysics()
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
        public void PlayMergeFX()
        {
            _mergeFX.Play();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.tag == this.gameObject.tag && collision.gameObject.TryGetComponent(out MergeCube otherCube) && this.Score == otherCube.Score)
            {
                _mergeController.Merge(this, otherCube);
            }
        }
    }
}
