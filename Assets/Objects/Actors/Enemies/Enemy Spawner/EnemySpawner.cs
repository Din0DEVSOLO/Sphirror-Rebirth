using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] GameObject[] waypoints;
    [SerializeField] int interval;

    private int WaypointId = 0;
    private AudioSource source;

    [SerializeField] GameObject EnemyClone;
    [SerializeField] AudioClip fail;
    [SerializeField] GameObject Effect;
    [SerializeField] Transform Enemy;

    [SerializeField] private string SceneName;

    void Start()
    {
        InvokeRepeating("SpawnNext", interval, interval);

        source = GetComponent<AudioSource>();
        if (source == null)
        {
            source = gameObject.AddComponent<AudioSource>();
        }
    }

    void SpawnNext()
    {
        Instantiate(EnemyClone, transform.position, Quaternion.identity);
    }

    IEnumerator OnTriggerEnter(Collider sphere)
    {
        if (sphere.CompareTag("Blue Sphere") || sphere.CompareTag("Red Sphere"))
        {
            Effect.SetActive(true);
            Destroy(sphere.gameObject);
            gameObject.GetComponent<AudioSource>().clip = fail;
            gameObject.GetComponent<AudioSource>().Play();
            yield return new WaitForSeconds(1);


            SceneManager.LoadScene(SceneName);
        }
    }
    void EnemyMovement()
    {
        if (waypoints.Length != 0)
        {

            if (Vector3.Distance(waypoints[WaypointId].transform.position, transform.position) <= 0)
            {
                WaypointId++;
            }


            if (WaypointId >= waypoints.Length)
            {
                WaypointId = 0;
            }

            transform.position = Vector3.MoveTowards(transform.position, waypoints[WaypointId].transform.position, moveSpeed * Time.deltaTime);
        }
    }

    void Update()
    {
        EnemyMovement();
    }
}

