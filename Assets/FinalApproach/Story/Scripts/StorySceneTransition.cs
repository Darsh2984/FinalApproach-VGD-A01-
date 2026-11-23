using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FinalApproach.Story
{
    /// <summary>
    /// Loads the next narrative scene only when its required story flags exist.
    /// A CanvasGroup provides a simple fade while LoadSceneAsync runs.
    /// </summary>
    public sealed class StorySceneTransition : MonoBehaviour
    {
        [SerializeField] private string destinationScene;
        [SerializeField] private string[] requiredFlags = Array.Empty<string>();
        [SerializeField] private string flagToSetBeforeLoading;
        [SerializeField] private CanvasGroup fadeCanvas;
        [SerializeField, Min(0f)] private float fadeDuration = 0.6f;

        private bool isLoading;

        public void TryLoadDestination()
        {
            if (isLoading || string.IsNullOrWhiteSpace(destinationScene))
                return;

            StoryStateManager state = StoryStateManager.Instance;
            if (state == null || !state.HasAllFlags(requiredFlags))
                return;

            StartCoroutine(LoadDestination(state));
        }

        private IEnumerator LoadDestination(StoryStateManager state)
        {
            isLoading = true;

            if (!string.IsNullOrWhiteSpace(flagToSetBeforeLoading))
                state.SetFlag(flagToSetBeforeLoading);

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

            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(destinationScene);
            if (loadOperation == null)
            {
                Debug.LogError($"StorySceneTransition: Unable to load scene '{destinationScene}'.", this);
                isLoading = false;
                yield break;
            }

            while (!loadOperation.isDone)
                yield return null;
        }
    }
}
