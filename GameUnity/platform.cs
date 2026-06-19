using System.Numerics;
using UnityEngine;

public class platform : MonoBehaviour
{
    public Transform[] point;
    public float speed;
    private bool movingUp = true;
    private int pointIndex = 0;

    void Update()
    {
        transform.position = Vector3.MoveTowards
        (
            transform.position,
            new Vector3
            (
                transform.position.x,
                point[pointIndex].position.y,
                transform.position.z
            ),
            speed * Time.deltaTime
        );

        float distance = Vector2.Distance
        (
            new Vector2(transform.position.x, transform.position.y),
            new Vector2(transform.position.x, point[pointIndex].position.y)
        );

        if (distance < 0.2f)
        {
            if (pointIndex == 0)
            {
                movingUp = true;
            }
            else if (pointIndex == point.Length - 1)
            {
                movingUp = false;
            }

            pointIndex = movingUp ? pointIndex + 1 : pointIndex - 1;
        }
    }
}
