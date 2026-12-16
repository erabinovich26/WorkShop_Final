using UnityEngine;
using UnityEngine.InputSystem;

public class EscSript : MonoBehaviour
{
    public GameObject escapeScreen;
    public GameObject healthUI;


    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            EscapeScreen();
        }
    }
    public void EscapeScreen()
    {
        Time.timeScale = 0;
        healthUI.SetActive(false);
        escapeScreen.SetActive(true);
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void Resume()
    {
        Time.timeScale = 1;
        escapeScreen.SetActive(false);
        healthUI.SetActive(true);
    }
}
