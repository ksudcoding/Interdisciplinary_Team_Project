using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    [SerializeField] private GameObject rulesPanel;
    private void Start()
    {
        rulesPanel.SetActive(false);
    }
    public void PlayGame()
    {
        SceneManager.LoadScene("Game"); // must match your scene name exactly
    }

    public void OpenRules()
    {
        rulesPanel.SetActive(true);
    }

    public void CloseRules()
    {
        rulesPanel.SetActive(false);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Application.Quit does nothing in the editor
#else
        Application.Quit();
#endif
    }
}