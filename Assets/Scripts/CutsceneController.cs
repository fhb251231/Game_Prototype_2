
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class CutsceneController : MonoBehaviour
{
    // Playable Director der Cutscene
    public PlayableDirector director;

    // Replay-Button
    public GameObject replayButton;

    void Start()
    {
        // Button beim Laden der Szene ausblenden
        replayButton.SetActive(false);
    }

    void Update()
    {
        // Prüfen, ob die Timeline ihr Ende erreicht hat
        if (director.time >= director.duration - 0.001)
        {
            // Replay-Button einblenden
            replayButton.SetActive(true);
        }
    }

    public void ReplayCutscene()
    {
        // Gesamte aktuelle Szene neu laden
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex);
    }
}
