using System.Diagnostics;
using System.Drawing;
using System.Numerics;
using UnityEngine;

public class raydetect : MonoBehaviour
{
    public float RayDist = 2f;
    public LayerMask targetLayer;

    void Update()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            Vector2.left,
            RayDist,
            targetLayer
            );
        if (hit.collider != null)
        {
            Debug.Log("Есть контакт");
            Debug.DrawRay(transform.position, Vector2.left * RayDist, Color.red);
        }
        else
        {
            Debug.DrawRay(transform.position, Vector2.left * RayDist, Color.green);
        }
    }
}
