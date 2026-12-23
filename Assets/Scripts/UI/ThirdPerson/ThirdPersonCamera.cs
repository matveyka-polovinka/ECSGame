using UnityEngine;
using YG;

namespace Assets.Scripts.UI.ThirdPerson
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        [Header("Joystick")]
        [SerializeField] private Joystick _joystick;

        [Space]

        [Header("Target")]
        [SerializeField] private Transform _target;
        [SerializeField] private Vector3 _targetOffset = new Vector3(0f, 1.5f, 0f);

        [Space]

        [Header("Rotation")]
        [SerializeField] private float _rotationSpeed = 3f;
        [SerializeField] private float _minPitch = -20f;
        [SerializeField] private float _maxPitch = 70f;
        [SerializeField] private bool _rotateOnlyWithRightMouse = true;

        [Space]

        [Header("Zoom")]
        [SerializeField] private float _distance = 6f;
        [SerializeField] private float _minDistance = 2f;
        [SerializeField] private float _maxDistance = 10f;
        [SerializeField] private float _zoomSpeed = 3f;
        [SerializeField] private float _zoomSmooth = 7f;

        [Space]

        [Header("Smooth")]
        [SerializeField] private float _positionSmoothing = 10f;

        [Space]

        [Header("Collision")]
        [SerializeField] private bool _useCollisions = true;
        [SerializeField] private float _collisionRadius = 0.3f;
        [SerializeField] private LayerMask _collisionMask = ~0;

        [Space]

        [Header("Player body")]
        [SerializeField] private Transform _playerBody;

        private float _yaw;
        private float _pitch = 20f;
        private float _targetDistance;
        private float _currentDistance;

        private void Start()
        {
            if(_target == null)
            {
                Debug.LogError("Камера не назначена!");
                enabled = false;
                return; 
            }

            _joystick.gameObject.SetActive(YG2.envir.device != YG2.Device.Desktop);

            Vector3 angles = transform.eulerAngles;
            _yaw = angles.y;

            _pitch = NormalizeAngle(angles.x);
            _targetDistance = Mathf.Clamp(_distance, _minDistance, _maxDistance);
            _currentDistance = _targetDistance;
        }
        private void LateUpdate()
        {
            if (_target == null) return;

            HandleRotation();
            HandleZoom();
            UpdateCameraPosition();
        }
        private void FixedUpdate() => _playerBody.rotation = new Quaternion(0f, transform.rotation.y, 0f, 0f);

        private void HandleRotation()
        {
            bool canRotation = !_rotateOnlyWithRightMouse || Input.GetMouseButton(1);
            if (!canRotation && YG2.envir.device != YG2.Device.Desktop) canRotation = _joystick.Horizontal != 0f || _joystick.Vertical != 0f;

            if (!canRotation) return;

            _yaw += Input.GetAxis("Mouse X") * _rotationSpeed;
            _pitch -= Input.GetAxis("Mouse Y") * _rotationSpeed;

            if (YG2.envir.device != YG2.Device.Desktop)
            {
                _yaw += _joystick.Horizontal;
                _pitch -= _joystick.Vertical;
            }

            _pitch = Mathf.Clamp(_pitch, _minPitch, _maxPitch);
        }
        private void HandleZoom()
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");

            if(Mathf.Abs(scroll) > 0.01f)
            {
                _targetDistance -= scroll * _zoomSpeed;
                _targetDistance = Mathf.Clamp(_targetDistance, _minDistance, _maxDistance);
            }

            _currentDistance = Mathf.Lerp(_currentDistance, _targetDistance, Time.deltaTime * _zoomSmooth);
        }

        private void UpdateCameraPosition()
        {
            Vector3 pivot = _target.position + _targetOffset;
            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 direction = rotation * Vector3.back;

            float finalDistance = _currentDistance;

            if (_useCollisions)
            {
                if(Physics.SphereCast(
                    pivot, 
                    _collisionRadius, 
                    direction, 
                    out RaycastHit hit, 
                    _currentDistance, 
                    _collisionMask,
                    QueryTriggerInteraction.Ignore
                    ))
                {
                    finalDistance = Mathf.Max(_minDistance*0.5f, hit.distance);
                }
            }

            Vector3 deserdPosition = pivot + direction * finalDistance;

            transform.position = Vector3.Lerp(transform.position, deserdPosition, Time.deltaTime * _positionSmoothing);

            transform.rotation = Quaternion.LookRotation(pivot - transform.position);
        }

        private static float NormalizeAngle(float angle)
        {
            if (angle > 180f) angle -= 360f;
            return angle;
        }
    }
}