using System.Collections;
using System.Drawing;
using UnityEngine;

public class target : MonoBehaviour
{
    public void ReactToHit()
    {
        StartCoroutine(rendered());
    }
    private IEnumerator rendered()
    {
        Color color = this.GetComponent<Renderer>().material.color;
        this.GetComponent<Renderer>().material.color = new Color(255, 0, 0);
        yield return new WaitForSeconds(0.5f);
        this.GetComponent<Renderer>().material.color = color;
    }
}
