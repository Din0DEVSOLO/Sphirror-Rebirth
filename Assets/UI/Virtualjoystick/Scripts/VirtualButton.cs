using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Rotation Settings")]
    [SerializeField] private float rotationLimit = 40;
    [SerializeField] private float rotationSpeed = 15;

    [Header("Effects")]
    // Массив партиклов для одновременного запуска у нескольких персонажей
    [SerializeField] private ParticleSystem[] jumpParticles;

    private bool rotate = false;

    void FixedUpdate()
    {
        float targetRotate = rotate ? rotationLimit : 0f;

        // Rotate the cube by converting the angles into a quaternion.
        Quaternion target = Quaternion.Euler(targetRotate, 0, 0);

        // Dampen towards the target rotation
        transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * rotationSpeed);
    }

    public void OnPointerDown(PointerEventData pointerEventData)
    {
        rotate = true;

        // Проверяем, есть ли элементы в массиве
        if (jumpParticles != null && jumpParticles.Length > 0)
        {
            // Перебираем все партиклы в массиве и запускаем каждый
            foreach (ParticleSystem particle in jumpParticles)
            {
                if (particle != null) // Защита от пустых слотов (Missing/Null)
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
