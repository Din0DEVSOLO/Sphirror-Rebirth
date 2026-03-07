using UnityEngine;
using UnityEngine.InputSystem;

public class BlueSphereController : MonoBehaviour
{
    [SerializeField] private MeshRenderer mainSphere;
    [SerializeField] private MeshRenderer VisualizeSphere;

    [Header("Movement Settings")]
    [SerializeField] private float playerSpeed = 2.0f;
    [SerializeField] private float jumpHeight = 1.0f;
    [SerializeField] private float gravityValue = -9.81f;

    [Header("Visual Rotation")]
    [SerializeField] private Transform visualSphere; // Дочерний объект с моделью сферы
    [SerializeField] private float visualRotationSpeed = 360f; // Скорость визуального вращения

    protected CharacterController controller;
    protected PlayerActionsExample playerInput;

    private Vector3 playerVelocity;
    private bool groundedPlayer;
    private bool isControlEnabled = true;

    public string BlueSphere = "BlueSphere";
    public string RedSphere = "RedSphere";

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerInput = new PlayerActionsExample();
    }

    private void Update()
    {
        groundedPlayer = controller.isGrounded;

        Vector2 movement = playerInput.Player.Move.ReadValue<Vector2>();
        Vector3 move = Vector3.zero;

        // Определяем направление движения в зависимости от PlayerPrefs
        if ((PlayerPrefs.HasKey(BlueSphere) && !PlayerPrefs.HasKey(RedSphere)) || (!PlayerPrefs.HasKey(BlueSphere) && !PlayerPrefs.HasKey(RedSphere)))
        {
            move = new Vector3(movement.x, 0, movement.y);
        }
        else if (PlayerPrefs.HasKey(RedSphere))
        {
            move = new Vector3(-movement.x, 0, movement.y);
        }

        // Движение по земле
        if (groundedPlayer && playerVelocity.y < 0)
        {
            playerVelocity.y = 0f;
        }

        controller.Move(move * Time.deltaTime * playerSpeed);

        // Визуальное вращение сферы
        if (move != Vector3.zero)
        {
            gameObject.transform.forward = move;

            Vector3 rotationAxis = Vector3.Cross(Vector3.up, move.normalized);
            float rotationAmount = visualRotationSpeed * Time.deltaTime;
            visualSphere.Rotate(rotationAxis, rotationAmount, Space.World);
        }

        // Прыжок
        bool jumpPress = playerInput.Player.Jump.triggered;
        if (jumpPress && groundedPlayer)
        {
            playerVelocity.y += Mathf.Sqrt(jumpHeight * -3.0f * gravityValue);
        }

        if (move != Vector3.zero)
        {
            if (mainSphere.enabled && !VisualizeSphere.enabled)
                mainSphere.enabled = false;
            VisualizeSphere.enabled = true;
        }
        else
        {
            if (!mainSphere.enabled && VisualizeSphere.enabled)
                mainSphere.enabled = true;
            VisualizeSphere.enabled = false;
        }


        // Гравитация
        playerVelocity.y += gravityValue * Time.deltaTime;
        controller.Move(playerVelocity * Time.deltaTime);
    }

    private void OnEnable()
    {
        playerInput.Enable();
    }

    private void OnDisable()
    {
        playerInput.Disable();
    }

    public void EnableControl()
    {
        playerInput.Enable();
    }

    public void DisableControl()
    {
        playerInput.Disable();
    }


}















