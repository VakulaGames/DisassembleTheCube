using UnityEngine;

namespace Assets.Scripts.Input
{
    public class InputHandlerMobile : MonoBehaviour, IInputHandler
    {
        [SerializeField] private GameObject _parentGO;
        [SerializeField] private Joystick _movementJoystick;
        [SerializeField] private MobileCameraInput _cameraInput;
        [SerializeField] private UnityEngine.UI.Button _jumpButton;

        private bool _jumpPressedThisFrame = false;

        public Vector2 MoveInput => _movementJoystick.Direction;

        public bool JumpInput
        {
            get
            {
                if (_jumpPressedThisFrame == true)
                {
                    _jumpPressedThisFrame = false;
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public Vector2 LookInput => _cameraInput.Direction;
        public float ZoomInput => GetZoomInput();

        public void Init()
        {
            _parentGO.SetActive(true);
            _jumpButton.onClick.AddListener(OnJumpButtonClicked);
        }

        public void Dispose()
        {
            _jumpButton.onClick.RemoveListener(OnJumpButtonClicked);
        }

        private void OnJumpButtonClicked()
        {
            _jumpPressedThisFrame = true;
        }

        private float GetZoomInput()
        {
            if (UnityEngine.Input.touchCount == 2)
            {
                Touch touchZero = UnityEngine.Input.GetTouch(0);
                Touch touchOne = UnityEngine.Input.GetTouch(1);

                // 1. Проверяем, что оба пальца ДВИЖУТСЯ
                if (touchZero.phase != TouchPhase.Moved && touchOne.phase != TouchPhase.Moved)
                    return 0;

                // Получаем векторы движения каждого пальца
                Vector2 moveDirection0 = touchZero.deltaPosition.normalized;
                Vector2 moveDirection1 = touchOne.deltaPosition.normalized;

                // Направление от первого пальца ко второму (ось между пальцами)
                Vector2 fingerToFingerDirection = (touchOne.position - touchZero.position).normalized;

                // 2. Проверяем, что пальцы двигаются ПЕРПЕНДИКУЛЯРНО оси между ними
                // (зум - это когда пальцы движутся вдоль линии, соединяющей их)

                // Проекции векторов движения на ось между пальцами
                float projection0 = Vector2.Dot(moveDirection0, fingerToFingerDirection);
                float projection1 = Vector2.Dot(moveDirection1, fingerToFingerDirection);

                // 3. Устанавливаем порог "согласованности движения"
                float coherenceThreshold = 0.7f; // 0-1, чем больше, тем строже

                // Проверяем, что оба пальца движутся достаточно вдоль оси
                if (Mathf.Abs(projection0) < coherenceThreshold ||
                    Mathf.Abs(projection1) < coherenceThreshold)
                    return 0;

                // 4. Проверяем, что пальцы движутся в ПРОТИВОПОЛОЖНЫХ направлениях по оси
                // (один к другому, или оба от центра)
                float directionAgreement = Mathf.Sign(projection0) * Mathf.Sign(projection1);

                // Для зума направления должны быть противоположными
                if (directionAgreement > 0) // Оба в одну сторону по оси - это не зум
                    return 0;

                // 5. Проверяем, что движения симметричны (с погрешностью)
                float movementRatio = Mathf.Abs(projection0) / (Mathf.Abs(projection1) + 0.001f);
                float symmetryThreshold = 0.5f; // Допустимый разброс в силе движения

                if (movementRatio < 1 - symmetryThreshold || movementRatio > 1 + symmetryThreshold)
                    return 0; // Движения слишком разные по силе

                // 6. Вычисляем изменение расстояния
                Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
                Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

                float prevMagnitude = (touchZeroPrevPos - touchOnePrevPos).magnitude;
                float currentMagnitude = (touchZero.position - touchOne.position).magnitude;

                float difference = currentMagnitude - prevMagnitude;

                // 7. Порог минимального изменения (игнорируем дрожание)
                float minZoomThreshold = 10f; // пикселей
                if (Mathf.Abs(difference) < minZoomThreshold)
                    return 0;

                return difference * 0.01f;
            }

            return 0;
        }
    }
}