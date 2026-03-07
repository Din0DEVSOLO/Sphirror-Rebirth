using System.Collections;
using UnityEngine;

public class BlueShardScript : MonoBehaviour
{
    private AudioSource BlueShardSound;
    private int speed = 0, tilt = 1;
    private Vector3 target = new Vector3(0, 1.39f, 0);

    [SerializeField] AudioClip clip;
    [SerializeField] GameObject Effect;

    private bool isActive = true;

    [SerializeField] Collider collider;

    private void OnTriggerEnter(Collider capsule)
    {
        StartCoroutine(PlayOnDestroy());
    }

    void Start()
    {
        BlueShardSound = GetComponent<AudioSource>();
        if (BlueShardSound == null)
        {
            BlueShardSound = gameObject.AddComponent<AudioSource>();
        }
    }


        IEnumerator PlayOnDestroy()
    {
        ScoreManager.scoreAmount += 1;
        ScoreManagerFinalChallenge.scoreAmount += 1;
        Destroy(collider);
        Effect.SetActive(true);
        GetComponent<AudioSource>().PlayOneShot(clip);
        yield return new WaitForSeconds(clip.length);
        gameObject.GetComponent<AudioSource>().clip = clip;
        gameObject.GetComponent<AudioSource>().Play();
        Destroy(gameObject);
    }

    void LateUpdate()
    {
        
        transform.position = Vector3.MoveTowards(transform.position, target, Time.deltaTime * speed);
        if (transform.position == target && target.y != 0.1f)
            target.y = 0.1f;
        else if (transform.position == target && target.y == 0.1f)
            target.y = 1.39f;
        transform.Rotate(Vector3.up * tilt);

    }
}
