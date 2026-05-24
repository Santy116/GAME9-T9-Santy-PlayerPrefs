using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI")]
    public GameObject pausePanel;

    [Header("Save System")]
    public SaveGameManager saveGameManager;

    private bool isPaused = false;

    private void Start()
    {
        Time.timeScale = 1f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }

        Time.timeScale = 0f;
        isPaused = true;

        Debug.Log("Game paused");
    }

    public void ResumeGame()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        Time.timeScale = 1f;
        isPaused = false;

        Debug.Log("Game resumed");
    }

    public void SaveGame()
    {
        if (saveGameManager != null)
        {
            saveGameManager.SavePlayerPosition();
        }
        else
        {
            Debug.LogWarning("SaveGameManager belum dihubungkan.");
        }
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;

        Debug.Log("Exit button clicked. Scene restarted.");

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}