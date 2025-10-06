using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FullscreenAndCursor : MonoBehaviour
{
    private bool isFullscreen = false;

    void Start()
    {
        // Se iniciar em fullscreen, trava o cursor
        if (Screen.fullScreen)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            isFullscreen = true;
        }
    }

    void Update()
    {
        // Alterna fullscreen ao pressionar F11
        if (Input.GetKeyDown(KeyCode.F11))
        {
            isFullscreen = !isFullscreen;
            Screen.fullScreen = isFullscreen;

            if (isFullscreen)
            {
                Cursor.lockState = CursorLockMode.Locked; // trava no centro
                Cursor.visible = false;                  // invisível
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;  // destrava
                Cursor.visible = true;                   // visível
            }
        }
    }
}