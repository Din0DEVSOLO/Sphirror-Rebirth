using UnityEngine;

public class PortalTeleport : MonoBehaviour
{
    private CharacterController controller;
    private AudioSource PortalSoundSource;

    [SerializeField] AudioClip PortalSoundClip;
    [SerializeField] AudioClip WrongPortalClip;

    [SerializeField] private GameObject[] AllowedPortal;   // if Blue Portal for Blue Sphere or Red Portal for Red Sphere
    [SerializeField] private GameObject[] WrongPortal;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        PortalSoundSource = GetComponent<AudioSource>();
        if (PortalSoundSource == null)
        {
            PortalSoundSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
     
        for (int i = 0; i < AllowedPortal.Length; i++)
        {
            if (hit.gameObject == AllowedPortal[i])
            {
                TeleportPoint tp = hit.gameObject.GetComponent<TeleportPoint>();
                if (tp != null)
                {
                    PortalSoundSource.clip = PortalSoundClip;
                    PortalSoundSource.Play();
                    transform.position = tp.destination.position;
                }
            }

        }

        for (int i = 0; i < WrongPortal.Length; i++)
        {
            if (hit.gameObject == WrongPortal[i])
            {
                TeleportPoint tp = hit.gameObject.GetComponent<TeleportPoint>();
                if (tp != null)
                {
                    PortalSoundSource.clip = WrongPortalClip;
                    PortalSoundSource.Play();
                }
            }

        }

    }
}

