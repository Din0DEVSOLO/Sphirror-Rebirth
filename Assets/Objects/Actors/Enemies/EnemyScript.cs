using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class EnemyScript : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] GameObject[] waypoints;

    private int WaypointId = 0;
    private AudioSource source;

    [SerializeField] AudioClip fail;
    [SerializeField] GameObject Effect;
    [SerializeField] Transform Enemy;

    [SerializeField] private string SceneName;

    private void Start()
    {
        source = GetComponent<AudioSource>();
        if (source == null)
        {
            source = gameObject.AddComponent<AudioSource>();
        }
    }

    IEnumerator OnTriggerEnter(Collider sphere)
    {
        if (sphere.CompareTag("Blue Sphere") || sphere.CompareTag("Red Sphere"))
        {
            Destroy(sphere.gameObject);
            Effect.SetActive(true);
            source.clip = fail;
            source.Play();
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


