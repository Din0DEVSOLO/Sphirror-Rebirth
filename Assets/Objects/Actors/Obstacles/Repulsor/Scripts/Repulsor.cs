using UnityEngine;

public class Repulsor : MonoBehaviour
{
    [Header("Настройки отталкивателя")]
    [Tooltip("Скорость отталкивания (метров в секунду)")]
    [SerializeField] private float pushSpeed = 25f;

    [Tooltip("Усиливать ли отталкивание ближе к центру (у ядра толкает сильнее, с краю слабее)")]
    private bool distanceFalloff = true;

    [Tooltip("Толкать только по горизонтали (игнорировать ось Y)")]
    private bool ignoreY = true;

    private SphereCollider triggerCollider;

    private void Start()
    {
        triggerCollider = GetComponent<SphereCollider>();
    }

    private void OnTriggerStay(Collider other)
    {
        // Проверяем теги целей
        if (other.CompareTag("Blue Sphere") || other.CompareTag("Red Sphere"))
        {
            CharacterController controller = other.GetComponent<CharacterController>();

            if (controller != null)
            {
                // Вычисляем вектор направления ОТ центра репульсора К игроку
                Vector3 direction = other.transform.position - transform.position;

                // Если нужно, убираем вертикальное подбрасывание
                if (ignoreY)
                {
                    direction.y = 0f;
                }

                float distance = direction.magnitude;

                // Защита на случай, если игрок оказался ровно в нулевой точке центра
                Vector3 pushDirection = distance > 0.001f ? direction.normalized : transform.forward;
                float currentSpeed = pushSpeed;

                // Чем ближе к центру, тем сильнее выталкивает
                if (distanceFalloff && triggerCollider != null)
                {
                    float maxRadius = triggerCollider.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y, transform.lossyScale.z);
                    float factor = 1f - Mathf.Clamp01(distance / maxRadius);
                    currentSpeed = Mathf.Lerp(pushSpeed * 0.2f, pushSpeed, factor);
                }

                // Смещаем CharacterController наружу от центра
                controller.Move(pushDirection * currentSpeed * Time.fixedDeltaTime);
            }
        }
    }
}
