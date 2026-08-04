using System.Collections;
using UnityEngine;

public class PinkShardScript : MonoBehaviour
{
    private AudioSource PinkShardSound;
    private int speed = 0, tilt = 1;
    private Vector3 target = new Vector3(0, 1.39f, 0);

    [SerializeField] AudioClip clip;
    [SerializeField] GameObject Effect;

    private bool isActive = true;

    [SerializeField] Collider collider;

    void Start()
    {
        PinkShardSound = GetComponent<AudioSource>();
        if (PinkShardSound == null)
        {
            PinkShardSound = gameObject.AddComponent<AudioSource>();
        }

        // Задаем стартовое значение X равным 90 градусам один раз при старте
        Vector3 currentAngles = transform.rotation.eulerAngles;
        transform.rotation = Quaternion.Euler(90f, currentAngles.y, currentAngles.z);
    }

    private void OnTriggerEnter(Collider capsule)
    {
        StartCoroutine(PlayOnDestroy());
    }

    IEnumerator PlayOnDestroy()
    {
        ScoreManager.scoreAmount += 10;
        ScoreManagerFinalChallenge.scoreAmount += 10;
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

        // Вращаем в локальных координатах, чтобы объект кувыркался и менял ось X
        transform.Rotate(Vector3.up * tilt, Space.Self);
    }
}
