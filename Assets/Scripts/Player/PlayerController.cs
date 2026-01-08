using Assets.Scripts.Input;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Services")] 
    [SerializeField] private InputController _inputController;
    
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float groundCheckDistance = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    
    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 10f;
    
    [Header("Animation Parameters")]
    [SerializeField] private string speedParam = "Speed";
    [SerializeField] private string jumpParam = "IsJumping";
    [SerializeField] private string groundedParam = "IsGrounded";
    
    // Компоненты
    private CharacterController controller;
    private Animator animator;
    private Transform cameraTransform;
    
    // Состояние
    private Vector3 velocity;
    private bool isGrounded;
    private bool isJumping;
    private float verticalVelocity;
    
    // Ввод
    private Vector2 moveInput;
    private bool jumpInput;
    private bool isRunning;
    
    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        cameraTransform = Camera.main.transform;
    }
    
    void Update()
    {
        HandleInput();
        HandleGroundCheck();
        HandleMovement();
        HandleJump();
        HandleGravity();
        HandleAnimations();
        
        // Применяем движение
        controller.Move(velocity * Time.deltaTime);
    }
    
    private void HandleInput()
    {
        if (_inputController == null || _inputController.InputHandler == null)
            return;

        moveInput = _inputController.InputHandler.MoveInput;
        jumpInput = _inputController.InputHandler.JumpInput;
        
        return;
        
        // PC ввод
        #if UNITY_STANDALONE || UNITY_EDITOR
        moveInput = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        jumpInput = Input.GetButtonDown("Jump");
        #endif
        
        // Мобильный ввод обрабатывается в MobileInput.cs
    }
    
    private void HandleGroundCheck()
    {
        // Проверка земли с помощью Raycast
        RaycastHit hit;
        Vector3 rayStart = transform.position + Vector3.up * 0.1f;
        isGrounded = Physics.Raycast(rayStart, Vector3.down, out hit, 
                                     groundCheckDistance + 0.1f, groundLayer);
        
        // Дополнительная проверка для CharacterController
        if (!isGrounded)
        {
            isGrounded = controller.isGrounded;
        }
        
        // Сбрасываем вертикальную скорость при касании земли
        if (isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f; // Небольшая сила прижатия к земле
            isJumping = false;
        }
    }
    
    private void HandleMovement()
    {
        if (moveInput.magnitude > 0.1f && cameraTransform != null)
        {
            Vector3 cameraForward = cameraTransform.forward;
            Vector3 cameraRight = cameraTransform.right;
            cameraForward.y = 0;
            cameraRight.y = 0;
            cameraForward.Normalize();
            cameraRight.Normalize();
        
            Vector3 moveDirection = (cameraForward * moveInput.y + 
                                     cameraRight * moveInput.x).normalized;
        
            if (moveDirection != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, 
                    targetRotation, 
                    rotationSpeed * Time.deltaTime);
            }
        
            velocity = moveDirection * walkSpeed;
            velocity.y = verticalVelocity;
        }
        else
        {
            velocity.x = 0;
            velocity.z = 0;
            velocity.y = verticalVelocity;
        }
    }
    
    private void HandleJump()
    {
        if (jumpInput && isGrounded && !isJumping)
        {
            // Формула прыжка из Unity CharacterController
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            isJumping = true;
            
            // Анимация прыжка
            animator.SetTrigger("Jump");
        }
    }
    
    private void HandleGravity()
    {
        // Применяем гравитацию
        verticalVelocity += gravity * Time.deltaTime;
        
        // Ограничиваем скорость падения
        verticalVelocity = Mathf.Clamp(verticalVelocity, -20f, 20f);
    }
    
    private void HandleAnimations()
    {
        // Параметры аниматора
        float animSpeed = moveInput.magnitude > 0.1f ? (isRunning ? 1.5f : 1f) : 0f;
        animator.SetFloat(speedParam, animSpeed);
        animator.SetBool(jumpParam, isJumping);
        animator.SetBool(groundedParam, isGrounded);
    }
    
    // Методы для мобильного ввода
    public void SetMoveInput(Vector2 input)
    {
        moveInput = input;
    }
    
    public void SetJumpInput(bool jump)
    {
        jumpInput = jump;
    }
    
    public void SetRunning(bool running)
    {
        isRunning = running;
    }
}