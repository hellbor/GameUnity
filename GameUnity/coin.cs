using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int coinValue = 1;
    //[SerializeField] private AudioClip pickUpSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CollectItems.Instance.AddCoin(coinValue);

            //AudioSource.PlayClipAtPoint(pickUpSound, transform.position);

        }
    }
}

