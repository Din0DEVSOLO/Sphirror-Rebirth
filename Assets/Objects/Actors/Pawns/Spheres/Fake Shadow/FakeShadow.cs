using UnityEngine;

public class FakeShadow : MonoBehaviour
{
    [Header("References")]
    // Ссылка на ваш скрипт виджета
    [SerializeField] private VirtualButton virtualButton;

    // Ссылка на самого персонажа (сферу), за которым следует тень.
    [SerializeField] private Transform playerTransform;

    [Header("Shadow Settings")]
    // Фиксированная высота тени над землей
    [SerializeField] private float shadowYOffset = 0.01f;

    // Жестко заданный базовый размер тени на земле
    private readonly Vector3 baseScale = new Vector3(2.35f, 0.001f, 2.35f);

    void Start()
    {
        // Если трансформ персонажа не задан вручную, берем его родительский объект
        if (playerTransform == null)
        {
            playerTransform = transform.parent;
        }

        // Принудительно выставляем начальный размер
        transform.localScale = baseScale;
    }

    void LateUpdate()
    {
        if (playerTransform == null) return;

        // 1. Удерживаем позицию: тень следует за координатами X и Z персонажа, 
        // но по оси Y она ВСЕГДА остается на фиксированной высоте земли.
        Vector3 targetPosition = new Vector3(playerTransform.position.x, shadowYOffset, playerTransform.position.z);
        transform.position = targetPosition;

       
        transform.rotation = Quaternion.Euler(0f, 90f, 0f); 

        // 3. Эффект динамического уменьшения тени в прыжке
        // Берем за основу наш фиксированный размер (1, 0.001, 1) и уменьшаем его от высоты
        float distanceFromGround = playerTransform.position.y - shadowYOffset;

        // Чем выше персонаж, тем меньше тень (но не меньше 20% от базового размера)
        float scaleModifier = Mathf.Max(0.2f, 1f - (distanceFromGround * 0.15f));

        // Умножаем базовый фиксированный размер на получившийся коэффициент
        transform.localScale = baseScale * scaleModifier;
    }
}
