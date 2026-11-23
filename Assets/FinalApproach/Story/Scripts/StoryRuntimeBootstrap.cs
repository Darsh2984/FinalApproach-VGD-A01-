using UnityEngine;

namespace FinalApproach.Story
{
    /// <summary>
    /// Ensures the persistent narrative services exist even when a developer starts
    /// Play Mode from a chapter scene instead of the Main Menu.
    /// </summary>
    public static class StoryRuntimeBootstrap
    {
        private const string RuntimeResourceName = "StoryRuntime";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureRuntimeExists()
        {
            if (StoryStateManager.Instance != null)
                return;

            GameObject prefab = Resources.Load<GameObject>(RuntimeResourceName);
            if (prefab == null)
            {
                Debug.LogError("StoryRuntimeBootstrap: Resources/StoryRuntime.prefab is missing.");
                return;
            }

            Object.Instantiate(prefab);
        }
    }
}
