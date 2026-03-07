using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class EnemyTeleport : MonoBehaviour
{
    public TeleportPointEnemyTeleport T;

    private AudioSource source;

    [SerializeField] AudioClip fail;

    [SerializeField] GameObject Sphere;

    private void Start()
    {
        source = GetComponent<AudioSource>();
        if (source == null)
        {
            source = gameObject.AddComponent<AudioSource>();
        }
    }

    IEnumerator OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Blue Sphere"))
        {
            Sphere.transform.position = T.DestinationOne.position;
            source.clip = fail;
            source.Play();
            yield return new WaitForSeconds(1);
        }
    }


}







