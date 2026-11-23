using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FinalApproach.Story
{
    /// <summary>
    /// Entry point for a new narrative session. The destination is intentionally
    /// serialized so the menu can point to the Home chapter once that scene exists.
    /// </summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private string storyStartScene = "Story_Home";
        [SerializeField] private CanvasGroup fadeCanvas;
        [SerializeField, Min(0f)] private float fadeDuration = 0.6f;

        private bool isLoading;

        public void StartStory()
        {
            if (isLoading)
                return;

            StoryStateManager.Instance?.ResetStory();
            StoryInventoryManager.Instance?.ResetInventory();
            StoryStateManager.Instance?.SetFlag("story_started");
            StartCoroutine(LoadStoryStart());
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private IEnumerator LoadStoryStart()
        {
            isLoading = true;

            if (fadeCanvas != null)
            {
                fadeCanvas.gameObject.SetActive(true);
                fadeCanvas.blocksRaycasts = true;
                float elapsed = 0f;

                while (elapsed < fadeDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    fadeCanvas.alpha = fadeDuration <= 0f ? 1f : Mathf.Clamp01(elapsed / fadeDuration);
                    yield return null;
                }
            }

            AsyncOperation operation = SceneManager.LoadSceneAsync(storyStartScene);
            if (operation == null)
            {
                Debug.LogError($"MainMenuController: Scene '{storyStartScene}' could not be loaded.", this);
                isLoading = false;
                yield break;
            }

            while (!operation.isDone)
                yield return null;
        }
    }
}
