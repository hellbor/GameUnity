using UnityEngine;

public class Key : MonoBehaviour
{
    [SerializeField] private int keyValue = 1;
    //[SerializeField] private AudioClip pickUpSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CollectItems.Instance.AddKey(keyValue);

            //AudioSource.PlayClipAtPoint(pickUpSound, transform.position);
        }
    }
}