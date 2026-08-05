using System.Collections;
using UnityEngine;

public class GemRotate : MonoBehaviour
{
    private int speed = 0, tilt = 1;
    private Vector3 target = new Vector3(0, 1.39f, 0);


    void LateUpdate()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, Time.deltaTime * speed);
        if (transform.position == target && target.y != 0.1f)
            target.y = 0.1f;
        else if (transform.position == target && target.y == 0.1f)
            target.y = 1.39f;

        // Вращаем относительно ЛОКАЛЬНОЙ оси объекта (Space.Self используется по умолчанию)
        // Теперь в инспекторе будут меняться все три оси (X, Y, Z), 
        // так как объект крутится «внутри» своего повернутого состояния
        transform.Rotate(Vector3.up * tilt, Space.Self);
    }
}
