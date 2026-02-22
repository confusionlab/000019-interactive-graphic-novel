using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem; // New Input System

public class SceneMenu : MonoBehaviour
{
    private bool showMenu = false;

    // 5-finger tap detection state
    private bool fiveFingerTapInProgress = false;
    private float fiveFingerTapStartTime = 0f;
    private float fiveFingerTapMaxDuration = 0.3f; // seconds

    void Update()
    {
        // ✅ Detect right-click
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
            ToggleMenu();

        // ✅ Detect 5-finger tap (touch down and up within a short time)
        if (Touchscreen.current != null)
        {
            int fingerCount = Touchscreen.current.touches.Count;
            int pressedCount = 0;
            for (int i = 0; i < fingerCount; i++)
            {
                if (Touchscreen.current.touches[i].press.isPressed)
                    pressedCount++;
            }

            if (!fiveFingerTapInProgress)
            {
                // Start tap if exactly 5 fingers are pressed
                if (pressedCount == 5)
                {
                    fiveFingerTapInProgress = true;
                    fiveFingerTapStartTime = Time.time;
                }
            }
            else
            {
                // If all fingers released, check duration
                if (pressedCount == 0)
                {
                    float tapDuration = Time.time - fiveFingerTapStartTime;
                    if (tapDuration <= fiveFingerTapMaxDuration)
                    {
                        ToggleMenu();
                    }
                    fiveFingerTapInProgress = false;
                }
                // If too long, cancel
                else if (Time.time - fiveFingerTapStartTime > fiveFingerTapMaxDuration)
                {
                    fiveFingerTapInProgress = false;
                }
            }
        }
    }

    void ToggleMenu()
    {
        showMenu = !showMenu;
    }

    void OnGUI()
    {
        if (!showMenu) return;

        // Make buttons 4x bigger
        GUIStyle bigButton = new GUIStyle(GUI.skin.button);
        bigButton.fontSize = GUI.skin.button.fontSize * 4;
        bigButton.fixedHeight = GUI.skin.button.fixedHeight * 4;

        GUILayout.BeginArea(new Rect(20, 20, 400, 800), GUI.skin.box); // Also make area bigger
        GUILayout.Label("Scene Menu");

        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            string name = System.IO.Path.GetFileNameWithoutExtension(path);
            if (GUILayout.Button(name, bigButton))
            {
                SceneManager.LoadScene(i);
            }
        }

        if (GUILayout.Button("Close Menu", bigButton))
        {
            showMenu = false;
        }

        GUILayout.EndArea();
    }
}
