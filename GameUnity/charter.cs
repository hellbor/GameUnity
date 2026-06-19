using System.Diagnostics;
using System.Numerics;
using UnityEngine;

public class charter : MonoBehaviour
{
    public Transform[] point;
    public float speed;
    private bool side = true;
    public int PointNum = 0;

    void Update()
    {
        //if (point == null || point.Length == 0)
        //{
        //	Debug.LogError("Массив точек не назначен или пуст!");
        //	return;
        //}

        if (PointNum >= 0 && PointNum < point.Length)
        {
            Vector3 targetPosition = new Vector3
            (
                point[PointNum].position.x,
                transform.position.y,
                transform.position.z
            );

            transform.position = Vector3.MoveTowards
        (
            transform.position,
            new Vector2(
                point[PointNum].position.x,
                transform.position.y),
            speed * Time.deltaTime
        );

            if (Vector2.Distance(
            transform.position,
            new Vector2(
                point[PointNum].position.x,
                transform.position.y)) < 0.2f
                )
            {
                if (side)
                {
                    PointNum++;
                    Debug.Log(PointNum);
                }
                else
                {
                    PointNum--;
                    Debug.Log(PointNum);
                }
            }
            if (PointNum + 1 < point.Length)
            {
                side = true;
            }
            else
            {
                side = false;
            }
        }
    }
}
