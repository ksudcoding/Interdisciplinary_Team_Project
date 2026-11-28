using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Put this on the button object (e.g. "EndTurn (1)"). Clicking the button loads the menu scene.
/// </summary>
public class ReturnToMenuButton : MonoBehaviour
{
    [Tooltip("Exact name of your menu scene. It must be in the Scene List (File > Build Profiles). Leave empty to load the first scene in the list (index 0).")]
    public string menuSceneName = "MainMenu";

    [Tooltip("Automatically hook up the Button component on this object (or its children). Untick if you wire OnClick yourself.")]
    public bool autoHookButton = true;

    void Awake()
    {
        if (!autoHookButton) return;

        Button button = GetComponent<Button>() ?? GetComponentInChildren<Button>(true);
        if (button != null)
            button.onClick.AddListener(GoToMenu);
        else
            Debug.LogWarning("[ReturnToMenuButton] No Button component found on this object or its children.");
    }

    // Can also be called from a Button's OnClick in the Inspector
    public void GoToMenu()
    {
        Time.timeScale = 1f; // in case anything paused the game

        if (string.IsNullOrWhiteSpace(menuSceneName))
        {
            SceneManager.LoadScene(0);
            return;
        }

        if (Application.CanStreamedLevelBeLoaded(menuSceneName))
        {
            SceneManager.LoadScene(menuSceneName);
        }
        else
        {
            Debug.LogError($"[ReturnToMenuButton] Scene '{menuSceneName}' can't be loaded. Check the spelling and add it to the Scene List (File > Build Profiles).");
        }
    }
}