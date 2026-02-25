using Cysharp.Threading.Tasks;
using UApp.Core.InputOutput;
using UApp.Core.Main.Interfaces;
using UnityEngine;
using Zenject;

namespace CubeMerge.Game
{
    public class DragNDropCube : MonoBehaviour, IInitializableMono
    {
        [Header("Drag bounds")]
        [SerializeField] private float _minX = -5f;
        [SerializeField] private float _maxX = 5f;
        [SerializeField] private float _minZ = -5f;
        [SerializeField] private float _maxZ = 5f;

        [Header("Physics")]
        [SerializeField] private float _throwForceMultiplier = 1.0f;
        [SerializeField] private float _minVelocity = 2f;
        [SerializeField] private float _maxVelocity = 50f;

        [Inject] MergeController _controller;

        private Camera _mainCamera;
        private Plane _dragPlane;
        private Vector3 _offset;
        private bool _isDragging = false;

        private Vector3 _lastPosition;
        private Vector3 _currentVelocity;
        private MergeCube _mainActor;
        private MergeCube _currentActor;


        public void Initialize()
        {
            _dragPlane = new Plane(Vector3.up, Vector3.zero);
            _mainCamera = Camera.main;
        }

        public async UniTask InitializeAsync()
        {
            await UniTask.Yield();
        }

        public void Dispose()
        {
        }
        void Start()
        {

        }

        public void SetCube(MergeCube cube)
        {
            _mainActor = cube;
        }

        void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                DragStart();
            }

            if (_isDragging && Input.GetMouseButton(0))
            {
                Dragging();
            }

            if (_isDragging && Input.GetMouseButtonUp(0))
            {
                DragFinal();
            }

            if (_mainActor != null && (!IsInBounds(_mainActor) || !_mainActor.gameObject.activeInHierarchy))
            {
                _controller.NextCube();
            }
        }
        private bool IsInBounds(MergeCube cube)
        {
            return cube.transform.position.x >= _minX && cube.transform.position.x <= _maxX && cube.transform.position.z >= _minZ && cube.transform.position.z <= _maxZ;
        }
        private void DragStart()
        {
            Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.transform.tag == "Cube" && hit.transform.TryGetComponent<MergeCube>(out var actor) && IsInBounds(actor))
                {
                    _currentActor = actor;
                    _isDragging = true;

                    _currentActor.body.isKinematic = true;

                    if (_dragPlane.Raycast(ray, out float distance))
                    {
                        _offset = _currentActor.transform.position - ray.GetPoint(distance);
                    }

                    _lastPosition = _currentActor.transform.position;
                }
            }
        }

        private void Dragging()
        {
            Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);

            if (_dragPlane.Raycast(ray, out float distance))
            {
                Vector3 newPosition = ray.GetPoint(distance) + _offset;
                newPosition.x = Mathf.Clamp(newPosition.x, _minX, _maxX);
                newPosition.z = Mathf.Clamp(newPosition.z, _minZ, _maxZ);

                _currentVelocity = (newPosition - _lastPosition) / Time.deltaTime;

                _currentActor.transform.position = newPosition;
                _lastPosition = _currentActor.transform.position;
            }
        }

        private void DragFinal()
        {
            var velocityScalar = _currentVelocity.magnitude;
            _isDragging = false;
            _currentActor.body.isKinematic = false;
            _currentActor.body.linearVelocity = Mathf.Clamp(velocityScalar, _minVelocity, _maxVelocity) * (_currentVelocity.normalized + Vector3.forward) * _throwForceMultiplier;
        }
    }
}