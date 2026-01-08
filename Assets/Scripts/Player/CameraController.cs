using Assets.Scripts.Input;
using UnityEngine;
using YG;

public class CameraController : MonoBehaviour
{
    [Header("Services")] 
    [SerializeField] private InputController _inputController;
    
    [Header("Target")]
    [SerializeField] private Transform target; // Персонаж
    [SerializeField] private Vector3 targetOffset = new Vector3(0, 1.5f, 0);
    
    [Header("Camera Settings")]
    [SerializeField] private float distance = 5f;
    [SerializeField] private float minDistance = 2f;
    [SerializeField] private float maxDistance = 10f;
    [SerializeField] private float zoomSpeed = 2f;
    
    [Header("Rotation")]
    [SerializeField] private float xSpeedPC = 500f;
    [SerializeField] private float ySpeedPC = 300f;
    [SerializeField] private float xSpeedMobile = 200f;
    [SerializeField] private float ySpeedMobile = 100f;
    [SerializeField] private float yMinLimit = -20f;
    [SerializeField] private float yMaxLimit = 80f;
    
    [Header("Smoothness")]
    [SerializeField] private float rotationSmoothTime = 0.12f;
    [SerializeField] private float positionSmoothTime = 0.12f;
    
    [Header("Collision")]
    [SerializeField] private LayerMask collisionLayers = ~0;
    [SerializeField] private float collisionOffset = 0.2f;

    private float xSpeed;
    private float ySpeed;
    
    // Текущие углы
    private float x = 0.0f;
    private float y = 0.0f;
    
    // Сглаживание
    private Vector3 rotationSmoothVelocity;
    private Vector3 currentRotation;
    private Vector3 positionSmoothVelocity;
    private Vector3 currentPosition;
    
    // Ввод
    private Vector2 lookInput;
    private float zoomInput;
    
    void Start()
    {
        if (YG2.envir.isDesktop)
        {
            xSpeed = xSpeedPC;
            ySpeed = ySpeedPC;
        }
        else
        {
            xSpeed = xSpeedMobile;
            ySpeed = ySpeedMobile;
        }
        
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }
        
        // Инициализируем углы камеры
        Vector3 angles = transform.eulerAngles;
        x = angles.y;
        y = angles.x;
        
        currentRotation = transform.eulerAngles;
        currentPosition = transform.position;
        
        // Начальная позиция камеры
        UpdateCameraPosition(true);
    }
    
    void LateUpdate()
    {
        if (target == null) return;
        
        HandleInput();
        UpdateCameraRotation();
        UpdateCameraPosition();
    }
    
    private void HandleInput()
    {
        if (_inputController == null || _inputController.InputHandler == null)
            return;

        lookInput = _inputController.InputHandler.LookInput;
        zoomInput = _inputController.InputHandler.ZoomInput;
    }
    
    private void UpdateCameraRotation()
    {
        if (lookInput.magnitude > 0.1f)
        {
            x += lookInput.x * xSpeed * Time.deltaTime;
            y -= lookInput.y * ySpeed * Time.deltaTime;
            y = ClampAngle(y, yMinLimit, yMaxLimit);
        }
        
        // Сглаживание вращения
        Quaternion rotation = Quaternion.Euler(y, x, 0);
        currentRotation = Vector3.SmoothDamp(currentRotation, new Vector3(y, x, 0), 
                                            ref rotationSmoothVelocity, rotationSmoothTime);
        transform.rotation = Quaternion.Euler(currentRotation.x, currentRotation.y, 0);
    }
    
    private void UpdateCameraPosition(bool instant = false)
    {
        // Обработка зума
        distance -= zoomInput * zoomSpeed;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);
        
        // Целевая позиция камеры
        Vector3 targetPosition = target.position + targetOffset;
        Vector3 desiredPosition = targetPosition - (transform.rotation * Vector3.forward * distance);
        
        // Проверка коллизий
        RaycastHit hit;
        if (Physics.Linecast(targetPosition, desiredPosition, out hit, collisionLayers))
        {
            distance = Mathf.Clamp(hit.distance - collisionOffset, minDistance, maxDistance);
            desiredPosition = targetPosition - (transform.rotation * Vector3.forward * distance);
        }
        
        // Сглаживание позиции
        if (instant)
        {
            currentPosition = desiredPosition;
            transform.position = desiredPosition;
        }
        else
        {
            currentPosition = Vector3.SmoothDamp(currentPosition, desiredPosition, 
                                                ref positionSmoothVelocity, positionSmoothTime);
            transform.position = currentPosition;
        }
    }
    
    // Вспомогательные методы
    private float ClampAngle(float angle, float min, float max)
    {
        if (angle < -360f) angle += 360f;
        if (angle > 360f) angle -= 360f;
        return Mathf.Clamp(angle, min, max);
    }
}