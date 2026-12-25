using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string gameScene = "SampleScene";   // your game scene's exact name

    public void StartGame()
    {
        SceneManager.LoadScene(gameScene);
    }
}