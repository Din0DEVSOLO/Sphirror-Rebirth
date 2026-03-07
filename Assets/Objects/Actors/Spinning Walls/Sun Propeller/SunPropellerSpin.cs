using UnityEngine;

public class SunPropellerSpin : MonoBehaviour
{
    [SerializeField] float TiltSpeed;

    private Vector3 target = new Vector3(0, 1.39f, 0);

    void LateUpdate()
    {
        if (transform.position == target && target.y == 0.1f)
            target.y = 1.39f;
        transform.Rotate(Vector3.up * TiltSpeed);
    }
}
