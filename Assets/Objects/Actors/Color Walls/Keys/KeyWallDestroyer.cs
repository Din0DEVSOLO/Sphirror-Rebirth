using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyWallDestroyer : MonoBehaviour
{
    private Vector3 target = new Vector3(0, 1.39f, 0);
    private AudioSource source;

    [SerializeField] int tilt;
    [SerializeField] AudioClip clip;
    [SerializeField] GameObject Key;
    [SerializeField] GameObject Wall;
    [SerializeField] GameObject Effect;

    // ИСПРАВЛЕНО ДЛЯ UNITY 6: переименовано с collider на keyCollider, чтобы не ломать компиляцию
    [SerializeField] Collider keyCollider;

    private void Start()
    {
        source = GetComponent<AudioSource>();
        if (source == null)
        {
            source = gameObject.AddComponent<AudioSource>();
        }

        // Устанавливаем стартовое значение X равным 90 градусам
        Vector3 currentAngles = transform.rotation.eulerAngles;
        transform.rotation = Quaternion.Euler(90f, currentAngles.y, currentAngles.z);
    }

    private void OnTriggerEnter(Collider other) // ИСПРАВЛЕНО: имя параметра изменено на other
    {
        if (Key != null)
        {
            MeshRenderer mesh = Key.GetComponent<MeshRenderer>();
            if (mesh != null)
            {
                mesh.enabled = false;
            }
        }

        // ====================================================================
        // НАЧАЛО БЛОКА АЧИВКИ С КЛЮЧОМ:
        Debug.Log("[KeyWallDestroyer] Игрок подобрал ключ! Проверяем ачивку...");

        if (PlayerPrefs.GetInt("KeyAchievementUnlocked", 0) == 0)
        {
            if (AchievementsManager.Instance != null)
            {
                // Вызываем разблокировку ачивки с Ключом из нашего свежего enum
                AchievementsManager.Instance.Unlock(AchievementsManager.GameAchievement.IconKey);

                // Сохраняем флаг в PlayerPrefs, чтобы не дублировать вызовы
                PlayerPrefs.SetInt("KeyAchievementUnlocked", 1);
                PlayerPrefs.Save();
            }
            else
            {
                Debug.LogError("[KeyWallDestroyer] AchievementsManager не найден на сцене!");
            }
        }
        // КОНЕЦ БЛОКА АЧИВКИ
        // ====================================================================

        // После выдачи ачивки запускаем основной процесс уничтожения стены
        StartCoroutine(PlayOnDestroy());
    }

    private IEnumerator PlayOnDestroy()
    {
        // Уничтожаем коллайдер ключа, чтобы исключить повторные срабатывания триггера
        if (keyCollider != null) Destroy(keyCollider);

        Effect.SetActive(true);

        if (source != null && clip != null)
        {
            source.PlayOneShot(clip);
            yield return new WaitForSeconds(clip.length);
            source.clip = clip;
            source.Play();
        }

        Destroy(gameObject);
        Destroy(Wall);
    }

    void LateUpdate()
    {
        if (transform.position == target && target.y != 0.1f)
            target.y = 0.1f;
        else if (transform.position == target && target.y == 0.1f)
            target.y = 1.39f;
        transform.Rotate(Vector3.up * tilt);

        // Вращаем относительно ЛОКАЛЬНОЙ оси объекта (Space.Self используется по умолчанию)
        // Теперь в инспекторе будут меняться все три оси (X, Y, Z), 
        // так как объект крутится «внутри» своего повернутого состояния
        transform.Rotate(Vector3.up * tilt, Space.Self);
    }
}
