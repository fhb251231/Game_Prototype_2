
using UnityEngine;
using UnityEngine.Playables;
using TMPro;
using UnityEngine.SceneManagement;

public class CutsceneController : MonoBehaviour
{
    // Playable Director der Cutscene
    public PlayableDirector director;

    // Beschriftung des Buttons
    public TMP_Text buttonText;

    // Speichert, ob die Cutscene bereits gestartet wurde
    private bool hasStarted = false;

    void Update()
    {
        // Button vor dem ersten Start
        if (!hasStarted)
        {
            buttonText.text = "Play";
        }

        // Cutscene ist am Ende angekommen
        else if (director.time >= director.duration)
        {
            buttonText.text = "Replay";
        }

        /* Cutscene wird gerade abgespielt
        else if (director.state == PlayState.Playing)
        {
            buttonText.text = "Pause";
        }

        // Cutscene wurde pausiert
        else
        {
            buttonText.text = "Resume";
        }
        */
    }

    public void ControlCutscene()
    {
        // Cutscene starten oder erneut abspielen
        if (!hasStarted || director.time >= director.duration)
        {

            director.Play();
            hasStarted = true;
        }
        if (hasStarted && director.time == director.duration)
        {
            director.time = 0;
            SceneManager.LoadScene("mountain");
            hasStarted = false;
        }

        /* Cutscene pausieren
        else if (director.state == PlayState.Playing)
        {
            director.Pause();
        }

        // Cutscene fortsetzen
        else
        {
            director.Resume();
        }
        */
    }
}
