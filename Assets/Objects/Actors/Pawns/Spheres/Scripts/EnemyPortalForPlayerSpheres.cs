using UnityEngine;

public class EnemyPortalForPlayerSpheres : MonoBehaviour
{
    private CharacterController controller;
    private AudioSource InvertSoundSource;

    [SerializeField] private AudioClip EnemyTeleport;
    [SerializeField] private GameObject SphereOne;
    [SerializeField] private GameObject SphereTwo;

    [SerializeField] private GameObject[] EnemyTeleports;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        InvertSoundSource = GetComponent<AudioSource>();
        if (InvertSoundSource == null)
        {
            InvertSoundSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        foreach (var teleport in EnemyTeleports)
        {
            if (hit.gameObject == teleport)
            {
                var tp = teleport.GetComponent<TeleportPointEnemyTeleport>();
                if (tp != null)
                {
                    InvertSoundSource.clip = EnemyTeleport;
                    InvertSoundSource.Play();

                    // ====================================================================
                    // НАЧАЛО БЛОКА АЧИВКИ (Вражеский портал перемешал сферы):
                    Debug.Log("[EnemyPortal] Сфера влетела в ловушку! Проверяем ачивку...");

                    // Проверяем, разблокирована ли ачивка с перемешиванием карт ранее
                    if (PlayerPrefs.GetInt("TheCardsAreShakenUnlocked", 0) == 0)
                    {
                        if (AchievementsManager.Instance != null)
                        {
                            // Вызываем разблокировку ачивки из нашего enum
                            AchievementsManager.Instance.Unlock(AchievementsManager.GameAchievement.IconTheCardsAreShaken);

                            // Сохраняем флаг, чтобы исключить повторные вызовы
                            PlayerPrefs.SetInt("TheCardsAreShakenUnlocked", 1);
                            PlayerPrefs.Save();
                        }
                        else
                        {
                            Debug.LogError("[EnemyPortal] AchievementsManager не найден на сцене!");
                        }
                    }
                    // КОНЕЦ БЛОКА АЧИВКИ
                    // ====================================================================

                    // Телепортируем обе сферы
                    TeleportWithController(SphereOne, tp.DestinationOne.position);
                    TeleportWithController(SphereTwo, tp.DestinationTwo.position);
                }
            }
        }
    }

    /// <summary>
    /// Телепортирует объект с CharacterController, игнорируя препятствия.
    /// </summary>
    private void TeleportWithController(GameObject sphere, Vector3 targetPosition)
    {
        var cc = sphere.GetComponent<CharacterController>();
        if (cc != null && cc.enabled)
        {
            // Временно отключаем контроллер, чтобы игнорировать стены
            cc.enabled = false;
            sphere.transform.position = targetPosition;
            cc.enabled = true;
        }
        else
        {
            // Если контроллера нет — просто перемещаем
            sphere.transform.position = targetPosition;
        }
    }
}
