using UnityEngine;

// ==================================================
// STORY MENU CONTROLLER
// Main menu (Start / Quit) plus the in-game pause panel
// (Esc: Resume / Restart). Start wipes any old story state
// so a new run begins clean. The intro story card plays
// before Level 1, which is the game's opening narrative.
// ==================================================
public class StoryMenuController : MonoBehaviour
{
    [Header("Flow")]
    public string firstLevelScene = "StoryLevel1_Home";

    [TextArea]
    public string openingRecap =
        "The morning of the national qualifiers. " +
        "Mom has not missed a single tournament. Not one.";

    [Header("UI (wired by StoryContentBuilder)")]
    public GameObject menuPanel;
    public GameObject pausePanel;
    public GameObject introPanel;

    private bool paused;

    // ---------- Main menu buttons ----------

    public void StartGame()
    {
        StoryStateManager.ResetStory();

        if (introPanel != null)
        {
            // Opening narrative card first, then Level 1.
            menuPanel.SetActive(false);
            introPanel.SetActive(true);
            return;
        }

        BeginFirstLevel();
    }

    // Bound to the intro card's continue button.
    public void BeginFirstLevel()
    {
        if (LoadingScreenManager.Instance != null)
            LoadingScreenManager.Instance.LoadScene(
                firstLevelScene, openingRecap);
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                firstLevelScene);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // ---------- Pause (Esc) ----------

    private void Update()
    {
        if (pausePanel == null || menuPanel == null) return;
        if (menuPanel.activeSelf) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            paused = !paused;
            pausePanel.SetActive(paused);
            Time.timeScale = paused ? 0f : 1f;

            if (SimplePlayerWalker.Instance != null)
                SimplePlayerWalker.Instance.Freeze(paused);
        }
    }

    public void Resume()
    {
        paused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;

        if (SimplePlayerWalker.Instance != null)
            SimplePlayerWalker.Instance.Freeze(false);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        StoryStateManager.ResetStory();
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager
                .GetActiveScene().buildIndex);
    }
}
