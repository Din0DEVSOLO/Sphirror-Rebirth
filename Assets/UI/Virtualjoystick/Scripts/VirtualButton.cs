using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// Автоматически добавляет компонент CanvasGroup на объект, если его нет
[RequireComponent(typeof(CanvasGroup))]
public class VirtualButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Rotation Settings")]
    [SerializeField] private float rotationLimit = 40;
    [SerializeField] private float rotationSpeed = 15;

    [Header("Effects")]
    [SerializeField] private ParticleSystem[] jumpParticles;

    [Header("Jump Cooldown")]
    private float jumpCooldown = 1.7f;
    // Прозрачность кнопки, когда она заблокирована (от 0.0 до 1.0)
    [Range(0f, 1f)] private float disabledAlpha = 0.5f;

    private bool rotate = false;
    private float nextJumpTime = 0f;
    private CanvasGroup canvasGroup;

    void Awake()
    {
        // Получаем ссылку на CanvasGroup при старте
        canvasGroup = GetComponent<CanvasGroup>();
    }

    void Update()
    {
        // Проверяем, закончилась ли перезарядка
        if (Time.time >= nextJumpTime && !canvasGroup.blocksRaycasts)
        {
            // Возвращаем кнопку в активное состояние
            canvasGroup.blocksRaycasts = true;
            canvasGroup.alpha = 1f; // Полная яркость
        }
    }

    void FixedUpdate()
    {
        float targetRotate = rotate ? rotationLimit : 0f;
        Quaternion target = Quaternion.Euler(targetRotate, 0, 0);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * rotationSpeed);
    }

    public void OnPointerDown(PointerEventData pointerEventData)
    {
        // Дополнительная проверка времени (на всякий случай)
        if (Time.time < nextJumpTime) return;

        nextJumpTime = Time.time + jumpCooldown;

        // Блокируем интерактивность интерфейса
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = disabledAlpha; // Делаем кнопку блеклой

        rotate = true;

        if (jumpParticles != null && jumpParticles.Length > 0)
        {
            foreach (ParticleSystem particle in jumpParticles)
            {
                if (particle != null)
                {
                    particle.Play();
                }
            }
        }
    }

    public void OnPointerUp(PointerEventData pointerEventData)
    {
        rotate = false;
    }
}
