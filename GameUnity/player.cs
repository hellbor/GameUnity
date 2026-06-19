using System;
using System.Collections;
using System.Numerics;
using UnityEngine;
using static System.Runtime.CompilerServices.RuntimeHelpers;

public class player : MonoBehaviour
{
    public float speed = 3.0f;
    public float vertImpuls = 5.0f;
    public float jumptry = 2f;
    private float jumpfact = 0f;
    private float side = 0.0f;
    public Transform gun;
    public GameObject bullet;
    public float bullettime = 3.0f;

    void Update()
    {
        float rotation = Input.GetAxis("Horizontal");
        float sy = this.GetComponent<Rigidbody2D>().linearVelocity.y;

        if (Input.GetKey(KeyCode.RightArrow) || rotation > 0)
        {
            side = 1.0f;
            this.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(speed, sy);
            this.transform.localScale = new Vector3(
                side * Mathf.Abs(this.transform.localScale.x),
                this.transform.localScale.y,
                this.transform.localScale.z
            );
            this.GetComponent<Animator>().SetTrigger("to_walk");
        }
        else if (Input.GetKey(KeyCode.LeftArrow) || rotation < 0)
        {
            side = -1.0f;
            this.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(-1 * speed, sy);
            this.transform.localScale = new Vector3(
                side * Mathf.Abs(this.transform.localScale.x),
                this.transform.localScale.y,
                this.transform.localScale.z
                );
            this.GetComponent<Animator>().SetTrigger("to_walk");
        }
        else
        {
            this.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, sy);
            this.GetComponent<Animator>().SetTrigger("to_idle");
        }
        if (Input.GetKeyDown(KeyCode.Space) && jumptry > jumpfact)
        {
            this.GetComponent<Rigidbody2D>().AddForce
                (
                    new Vector2(0, vertImpuls), ForceMode2D.Impulse
                );
            jumpfact++;
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(shooting());
        }
    }

    private void OnCollisionEnter2D(Collision2D collider)
    {
        jumpfact = 0;
        this.GetComponent<Animator>().Play("idle");
    }

    private void OnCollisionStay2D()
    {

    }
    private void OnCollisionExit2D()
    {
        this.GetComponent<Animator>().Play("jump");
    }

    private IEnumerator shooting()
    {
        GameObject clone = Instantiate
            (
                bullet, new Vector3
                (
                    gun.transform.position.x,
                    gun.transform.position.y,
                    gun.transform.position.z
                ),
                Quaternion.identity
            );
        bullet_s target = clone.GetComponent<bullet_s>();

        if (target != null && side > 0)
        {
            target.sidefly_R();
        }
        else
        {
            target.sidefly_L();
        }

        yield return new WaitForSeconds(bullettime);
        Destroy(clone);
    }
}
