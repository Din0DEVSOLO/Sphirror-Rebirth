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