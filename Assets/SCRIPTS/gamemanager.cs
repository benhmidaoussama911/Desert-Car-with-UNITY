using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TextMeshProUGUI coinText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI winText;

    int totalCoins;
    int collected;
    float timer;
    bool finished;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        totalCoins = FindObjectsByType<Coin>(FindObjectsSortMode.None).Length;
        winText.gameObject.SetActive(false);
        UpdateCoinText();
    }

    void Update()
    {
        if (finished)
        {
            if (Input.GetKeyDown(KeyCode.R))
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        timer += Time.deltaTime;
        timerText.text = "Time: " + timer.ToString("F1") + " s";
    }

    public void CollectCoin()
    {
        collected++;
        UpdateCoinText();

        if (collected >= totalCoins)
            Finish();
    }

    void UpdateCoinText()
    {
        coinText.text = "Coins: " + collected + " / " + totalCoins;
    }

    void Finish()
    {
        finished = true;

        float best = PlayerPrefs.GetFloat("BestTime", float.MaxValue);
        if (timer < best)
        {
            best = timer;
            PlayerPrefs.SetFloat("BestTime", best);
        }

        winText.text = "All coins collected!\nTime: " + timer.ToString("F1") +
                       " s\nBest: " + best.ToString("F1") + " s\nPress R to restart";
        winText.gameObject.SetActive(true);
    }
}