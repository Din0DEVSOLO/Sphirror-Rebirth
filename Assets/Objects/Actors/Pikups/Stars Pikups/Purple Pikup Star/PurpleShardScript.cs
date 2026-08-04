using UnityEngine;
using System.Collections;

public class PurpleShardScript : MonoBehaviour
{
    private AudioSource PurpleShardSound;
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
        PurpleShardSound = GetComponent<AudioSource>();
        if (PurpleShardSound == null)
        {
            PurpleShardSound = gameObject.AddComponent<AudioSource>();
        }

        // Задаем стартовое значение X равным 90 градусам один раз при старте
        Vector3 currentAngles = transform.rotation.eulerAngles;
        transform.rotation = Quaternion.Euler(90f, currentAngles.y, currentAngles.z);
    }

    IEnumerator PlayOnDestroy()
    {
        ScoreManager.scoreAmount += 25;
        ScoreManagerFinalChallenge.scoreAmount += 25;
        GemScoreManager.scoreAmount += 25;

        Destroy(collider);
        Effect.SetActive(true);
        GetComponent<AudioSource>().PlayOneShot(clip);
        yield return new WaitForSeconds(1f);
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

        // Вращаем в локальных координатах (Space.Self), чтобы ось X свободно менялась
        transform.Rotate(Vector3.up * tilt, Space.Self);
    }
}
