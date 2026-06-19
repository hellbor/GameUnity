using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class portal : MonoBehaviour
{
    public Object level;

    void OnTriggerEnter2D(Collider2D collider)
    {
        GameObject hitObject = collider.gameObject;
        if (hitObject.CompareTag("Player"))
        {
            SceneManager.LoadScene(level.name);
        }
    }
}
