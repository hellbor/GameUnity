using System.Diagnostics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CollectItems : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI CoinCounterText;
    [SerializeField] private TextMeshProUGUI KeyCounterText;
    private int collectedCoins = 0;
    private int collectedKeys = 0;
    [SerializeField] private AudioClip collectSound;

    private int coinsCollected = 0;
    private int keyCollected = 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        switch (other.tag)
        {
            case "Coin":
                coinsCollected++;
                UpdateCoinCounter();
                break;
            case "Key":
                keyCollected++;
                UpdateKeyCounter();
                break;
        }

        if (other.CompareTag("Coin"))
        {
            ParticleSystem particles = other.GetComponent<ParticleSystem>();
            if (particles != null)
                particles.Play();

            Destroy(other.gameObject);

            coinsCollected++;

            UpdateCoinCounter();

            PlayCollectSound();

            CheckWinCondition();

        }

        if (other.CompareTag("Key"))
        {
            ParticleSystem particles = other.GetComponent<ParticleSystem>();
            if (particles != null)
                particles.Play();

            Destroy(other.gameObject);

            keyCollected++;

            UpdateKeyCounter();

            PlayCollectSound();

            CheckWinCondition();
        }
    }

    public static CollectItems Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void AddCoin(int amount = 1)
    {
        collectedCoins += amount;
        UpdateCoinCounter();
    }

    void UpdateCoinCounter()
    {
        if (CoinCounterText != null)
        {
            CoinCounterText.text = "Coins: " + collectedCoins;
        }
    }

    public void AddKey(int amount = 1)
    {
        collectedKeys += amount;
        UpdateKeyCounter();
    }

    void UpdateKeyCounter()
    {
        if (KeyCounterText != null)
            KeyCounterText.text = "Keys: " + collectedKeys;
    }


    void PlayCollectSound()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null && collectSound != null)
            audioSource.PlayOneShot(collectSound);
    }

    void CheckWinCondition()
    {
        if (coinsCollected >= 10)
        {
            Debug.Log("Победа! Собрано 10 монет!");
            // Здесь можно добавить:
            // - загрузку следующего уровня;
            // - показ экрана победы;
            // - сохранение результата.
        }
        PlayerPrefs.SetInt("CollectedCoins", coinsCollected);
        PlayerPrefs.Save();
        PlayerPrefs.SetInt("CollectedKeys", keyCollected);
        PlayerPrefs.Save();
    }
}
