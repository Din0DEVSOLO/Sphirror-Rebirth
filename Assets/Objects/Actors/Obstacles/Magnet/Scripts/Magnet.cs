using UnityEngine;

public class Magnet : MonoBehaviour
{
    [Header("Настройки магнита")]
    [Tooltip("Скорость притяжения (метров в секунду)")]
    [SerializeField] private float pullSpeed = 25f;

    [Tooltip("Усиливать ли притяжение ближе к центру магнита")]
    private bool distanceFalloff = true;

    [Tooltip("Притягивать только по горизонтали (игнорировать ось Y)")]
    private bool ignoreY = true;

    private SphereCollider triggerCollider;

    private void Start()
    {
        triggerCollider = GetComponent<SphereCollider>();
    }

    private void OnTriggerStay(Collider other)
    {
        // Проверяем теги
        if (other.CompareTag("Blue Sphere") || other.CompareTag("Red Sphere"))
        {
            // Получаем CharacterController у игрока
            CharacterController controller = other.GetComponent<CharacterController>();

            if (controller != null)
            {
                // Вычисляем вектор направления к магниту
                Vector3 direction = transform.position - other.transform.position;

                // Если нужно, убираем вертикальное притяжение (чтобы игрока не поднимало в воздух)
                if (ignoreY)
                {
                    direction.y = 0f;
                }

                float distance = direction.magnitude;

                // Двигаем игрока, пока он не достигнет центра
                if (distance > 0.05f)
                {
                    Vector3 pullDirection = direction.normalized;
                    float currentSpeed = pullSpeed;

                    // Плавное усиление скорости ближе к центру
                    if (distanceFalloff && triggerCollider != null)
                    {
                        float maxRadius = triggerCollider.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y, transform.lossyScale.z);
                        float factor = 1f - Mathf.Clamp01(distance / maxRadius);
                        currentSpeed = Mathf.Lerp(pullSpeed * 0.2f, pullSpeed, factor);
                    }

                    // Перемещаем CharacterController с учетом времени кадра
                    controller.Move(pullDirection * currentSpeed * Time.fixedDeltaTime);
                }
            }
        }
    }
}
