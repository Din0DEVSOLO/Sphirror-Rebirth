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
    [SerializeField] Collider collider;

    private void Start()
    {
        source = GetComponent<AudioSource>();
        if (source == null)
        {
            source = gameObject.AddComponent<AudioSource>();
        }
    }

    private void OnTriggerEnter(Collider collider)
    {
        StartCoroutine(PlayOnDestroy());
    }

    private IEnumerator PlayOnDestroy()
    {
        Destroy(collider);
        Effect.SetActive(true);
        GetComponent<AudioSource>().PlayOneShot(clip);
        yield return new WaitForSeconds(clip.length);
        gameObject.GetComponent<AudioSource>().clip = clip;
        gameObject.GetComponent<AudioSource>().Play();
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

    }

}
