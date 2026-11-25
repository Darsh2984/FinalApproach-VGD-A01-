using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// ==================================================
// LOADING SCREEN MANAGER
// Loads the next scene asynchronously behind a story card:
// a recap of the last beat and the next objective. This is
// what turns a scene change into a chapter break instead of
// a teleport. One copy lives in every story scene; the first
// one survives (DontDestroyOnLoad) and the rest clean up.
// ==================================================
public class LoadingScreenManager : MonoBehaviour
{
    public static LoadingScreenManager Instance { get; private set; }

    [Header("UI (wired by StoryContentBuilder)")]
    public GameObject loadingPanel;
    public Slider progressBar;
    public TMP_Text recapText;

    [Header("Settings")]
    public float minimumSeconds = 2.5f;

    private bool isLoading;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // StoryContentBuilder creates this beneath the scene's STORY root.
        // Detach so the loading canvas and manager genuinely persist.
        transform.SetParent(null, true);
        DontDestroyOnLoad(gameObject);   // root includes the canvas
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void LoadScene(string sceneName, string recap)
    {
        if (isLoading) return;
        StartCoroutine(LoadRoutine(sceneName, recap));
    }

    private IEnumerator LoadRoutine(string sceneName, string recap)
    {
        isLoading = true;
        loadingPanel.SetActive(true);
        recapText.text = recap;
        progressBar.value = 0f;

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        float elapsed = 0f;
        while (operation.progress < 0.9f || elapsed < minimumSeconds)
        {
            elapsed += Time.deltaTime;
            progressBar.value =
                Mathf.Clamp01(operation.progress / 0.9f);
            yield return null;
        }

        operation.allowSceneActivation = true;
        yield return null;
        yield return null;

        loadingPanel.SetActive(false);
        isLoading = false;
    }
}
