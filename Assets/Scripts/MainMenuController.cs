
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public Button playButton;
    public Button quitButton;

    void Start()
    {
        // Buttons automatisch mit Funktionen verbinden
        playButton.onClick.AddListener(PlayGame);
        quitButton.onClick.AddListener(QuitGame);
    }

    public void PlayGame()
    {
        // Cutscene-Szene laden
        SceneManager.LoadScene("mountain");
    }

    public void QuitGame()
    {
        // Spiel beenden
        Application.Quit();

        // Play Mode im Unity Editor beenden
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
