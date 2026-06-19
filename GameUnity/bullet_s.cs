using System;
using System.Collections;
using System.Numerics;
using UnityEngine;

public class bullet_s : MonoBehaviour
{
    public float bu_velosity = 10.0f;

    [SerializeField] private GameObject deathAnimationPrefab;

    public void sidefly_R()
    {
        bu_velosity = Mathf.Abs(bu_velosity);
        this.transform.localScale = new Vector3(
            Mathf.Abs(this.transform.localScale.x),
            this.transform.localScale.y,
            this.transform.localScale.z
        );
    }

    public void sidefly_L()
    {
        bu_velosity = -1f * Mathf.Abs(bu_velosity);
        this.transform.localScale = new Vector3(
            Mathf.Abs(this.transform.localScale.x) * -1f,
            this.transform.localScale.y,
            this.transform.localScale.z
        );
    }

    private void Update()
    {
        this.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(bu_velosity, 0);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        GameObject hitObject = other.gameObject;

        target targetComponent = hitObject.GetComponent<target>();
        if (targetComponent != null)
        {
            targetComponent.ReactToHit();
        }

        if (hitObject.CompareTag("enemy"))
        {
            if (deathAnimationPrefab != null)
            {
                Instantiate(deathAnimationPrefab, hitObject.transform.position, Quaternion.identity);
            }

            Destroy(hitObject);
            Destroy(this.gameObject);
        }
    }
}
