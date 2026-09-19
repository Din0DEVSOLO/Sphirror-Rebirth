using UnityEngine;
using UnityEngine.InputSystem;

public class BlueSphereController : MonoBehaviour
{
    [SerializeField] private MeshRenderer mainSphere;
    [SerializeField] private MeshRenderer VisualizeSphere;

    [Header("Movement Settings")]
    public float playerSpeed = 2.0f;
    public float jumpHeight = 1.0f;
    public float gravityValue = -9.81f;

    [Tooltip("1 = обычная земля, 0.1 = очень скользкий лед (медленный разгон и торможение)")]
    [Range(0.01f, 1f)] public float slipperiness = 1f;

    [Header("Visual Rotation")]
    [SerializeField] private Transform visualSphere; // Дочерний объект с моделью сферы
    [SerializeField] private float visualRotationSpeed = 360f; // Скорость визуального вращения

    protected CharacterController controller;
    protected PlayerActionsExample playerInput;

    private Vector3 playerVelocity;
    private bool groundedPlayer;
    private bool isControlEnabled = true;

    // Внутренние переменные для плавного скольжения (инерции)
    private Vector3 currentMoveVector = Vector3.zero;
    private Vector3 targetMoveVector = Vector3.zero;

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
        targetMoveVector = Vector3.zero;

        // Определяем направление движения в зависимости от PlayerPrefs
        if ((PlayerPrefs.HasKey(BlueSphere) && !PlayerPrefs.HasKey(RedSphere)) || (!PlayerPrefs.HasKey(BlueSphere) && !PlayerPrefs.HasKey(RedSphere)))
        {
            targetMoveVector = new Vector3(movement.x, 0, movement.y);
        }
        else if (PlayerPrefs.HasKey(RedSphere))
        {
            targetMoveVector = new Vector3(-movement.x, 0, movement.y);
        }

        // Движение по земле (сброс вертикальной скорости)
        if (groundedPlayer && playerVelocity.y < 0)
        {
            playerVelocity.y = 0f;
        }

        // РЕГУЛИРОВКА СКОЛЬЖЕНИЯ (ИНЕРЦИЯ): Плавный переход от текущего направления к целевому.
        // Если slipperiness близок к 0 (лед), сфера будет разгоняться и тормозить очень медленно.
        // В воздухе (если не grounded) сфера скользит сильнее (slipperiness делится на 2).
        float lerpModifier = groundedPlayer ? (10f * slipperiness) : (5f * slipperiness);
        currentMoveVector = Vector3.Lerp(currentMoveVector, targetMoveVector, Time.deltaTime * lerpModifier);

        // Двигаем персонажа с учетом плавного вектора скольжения
        controller.Move(currentMoveVector * Time.deltaTime * playerSpeed);

        // Визуальное вращение сферы (завязано на РЕАЛЬНОЕ текущее скольжение)
        if (currentMoveVector.magnitude > 0.001f)
        {
            gameObject.transform.forward = currentMoveVector.normalized;

            Vector3 rotationAxis = Vector3.Cross(Vector3.up, currentMoveVector.normalized);

            // Скорость вращения адаптируется под реальную скорость качения шара
            float rotationAmount = visualRotationSpeed * currentMoveVector.magnitude * Time.deltaTime;
            visualSphere.Rotate(rotationAxis, rotationAmount, Space.World);
        }

        // Прыжок
        bool jumpPress = playerInput.Player.Jump.triggered;
        if (jumpPress && groundedPlayer)
        {
            playerVelocity.y += Mathf.Sqrt(jumpHeight * -3.0f * gravityValue);
        }

        // Переключение визуальных сфер на основе РЕАЛЬНОГО движения (чтобы при скольжении меш не пропадал заранее)
        if (currentMoveVector.magnitude > 0.05f)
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

    private void OnEnable() => playerInput.Enable();
    private void OnDisable() => playerInput.Disable();

    public void EnableControl() => playerInput.Enable();
    public void DisableControl() => playerInput.Disable();
}
















