using UnityEngine;

public class MovementEnemyAnomaly : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] GameObject[] waypoints;

    private int WaypointId = 0;

    [SerializeField] Transform Enemy;

 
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
