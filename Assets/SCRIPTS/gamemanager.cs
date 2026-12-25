using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TextMeshProUGUI coinText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI winText;

    public Transform player;
    public Renderer lakeWater;
    public float waterDepth = 0f;
    public float fallDepth = 10f;

    public AudioSource sfx;
    public AudioClip coinSound, loseSound;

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
        if (Input.GetKeyDown(KeyCode.Escape)) Application.Quit();
        if (finished)
        {
            if (Input.GetKeyDown(KeyCode.R))
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        timer += Time.deltaTime;
        timerText.text = "Time: " + timer.ToString("F1") + " s";

        if (FellInWater())
            Lose("You fell in the water!\nPress R to restart");
        else if (FellOffMap())
            Lose("You fell off the map!\nPress R to restart");
    }

    bool FellInWater()
    {
        Bounds b = lakeWater.bounds;
        Vector3 p = player.position;
        return p.x > b.min.x && p.x < b.max.x &&
               p.z > b.min.z && p.z < b.max.z &&
               p.y < b.center.y - waterDepth;
    }

    bool FellOffMap()
    {
        Terrain t = Terrain.activeTerrain;
        Vector3 o = t.transform.position;
        Vector3 s = t.terrainData.size;
        Vector3 p = player.position;
        return p.x < o.x || p.x > o.x + s.x ||
               p.z < o.z || p.z > o.z + s.z ||
               p.y < o.y - fallDepth;
    }

    public void CollectCoin()
    {
        if (finished) return;

        collected++;
        sfx.PlayOneShot(coinSound);
        UpdateCoinText();

        if (collected >= totalCoins)
            Win();
    }

    void UpdateCoinText()
    {
        coinText.text = "Coins: " + collected + " / " + totalCoins;
    }

    void Win()
    {
        float best = PlayerPrefs.GetFloat("BestTime", float.MaxValue);
        if (timer < best)
        {
            best = timer;
            PlayerPrefs.SetFloat("BestTime", best);
        }

        EndGame("All coins collected!\nTime: " + timer.ToString("F1") +
                " s\nBest: " + best.ToString("F1") + " s\nPress R to restart");
    }

    void Lose(string message)
    {
        sfx.PlayOneShot(loseSound);
        EndGame(message);
    }

    void EndGame(string message)
    {
        finished = true;
        winText.text = message;
        winText.gameObject.SetActive(true);
        player.GetComponent<Rigidbody>().isKinematic = true;
    }
}