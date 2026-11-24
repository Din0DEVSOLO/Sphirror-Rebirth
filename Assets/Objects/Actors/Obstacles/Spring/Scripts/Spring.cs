using System.Collections.Generic;
using UnityEngine;

public class Spring : MonoBehaviour
{
    [Header("Настройки отталкивателя")]
    [Tooltip("Начальная скорость выброса (чем больше, тем дальше улетит)")]
    [SerializeField] private float pushSpeed = 70f;

    [Tooltip("Дополнительный подброс вверх (помогает лететь дальше и не тереться об пол)")]
    [SerializeField] private float upwardBoost = 7f;

    [Tooltip("Сопротивление воздуха/торможение (чем МЕНЬШЕ число, тем ДАЛЬШЕ полёт)")]
    [SerializeField] private float drag = 7f;

    [Tooltip("Толкать только по горизонтали (игнорировать ось Y)")]
    private bool ignoreY = true;

    // Храним текущую скорость инерции для каждого оттолкнутого игрока
    private Dictionary<CharacterController, Vector3> activeImpulses = new Dictionary<CharacterController, Vector3>();
    private List<CharacterController> controllersToUpdate = new List<CharacterController>();

    private void OnTriggerEnter(Collider other)
    {
        LaunchTarget(other);
    }

    private void OnTriggerStay(Collider other)
    {
        // Поддерживаем импульс, пока игрок всё ещё внутри зоны пружины
        LaunchTarget(other);
    }

    private void LaunchTarget(Collider other)
    {
        if (other.CompareTag("Blue Sphere") || other.CompareTag("Red Sphere"))
        {
            CharacterController controller = other.GetComponent<CharacterController>();

            if (controller != null)
            {
                Vector3 direction = other.transform.position - transform.position;

                if (ignoreY)
                {
                    direction.y = 0f;
                }

                Vector3 pushDirection = direction.magnitude > 0.001f ? direction.normalized : transform.forward;
                Vector3 launchVelocity = pushDirection * pushSpeed;

                if (!ignoreY)
                {
                    launchVelocity.y += upwardBoost;
                }

                // Записываем или обновляем импульс для этого игрока
                activeImpulses[controller] = launchVelocity;
            }
        }
    }

    private void Update()
    {
        if (activeImpulses.Count == 0) return;

        // Копируем ключи, чтобы безопасно изменять словарь во время перебора
        controllersToUpdate.Clear();
        controllersToUpdate.AddRange(activeImpulses.Keys);

        foreach (CharacterController controller in controllersToUpdate)
        {
            if (controller == null)
            {
                activeImpulses.Remove(controller);
                continue;
            }

            Vector3 currentVelocity = activeImpulses[controller];

            // Двигаем игрока по инерции даже после того, как он вылетел из триггера
            controller.Move(currentVelocity * Time.deltaTime);

            // Плавно гасим скорость полёта
            currentVelocity = Vector3.Lerp(currentVelocity, Vector3.zero, drag * Time.deltaTime);

            if (currentVelocity.magnitude < 0.2f)
            {
                activeImpulses.Remove(controller);
            }
            else
            {
                activeImpulses[controller] = currentVelocity;
            }
        }
    }
}
