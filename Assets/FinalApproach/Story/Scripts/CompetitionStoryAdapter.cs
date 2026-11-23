using UnityEngine;

namespace FinalApproach.Story
{
    /// <summary>
    /// Converts the existing Assignment 01 throw events into narrative progress.
    /// It does not modify scoring, physics, attempts, cameras or reset behaviour.
    /// </summary>
    public sealed class CompetitionStoryAdapter : MonoBehaviour
    {
        [SerializeField] private ThrowController throwController;
        [SerializeField, Min(0f)] private float targetDistance = 45f;
        [SerializeField] private string validThrowFlag = "story_valid_throw";
        [SerializeField] private string targetReachedFlag = "story_target_reached";
        [SerializeField] private string perfectReleaseFlag = "story_perfect_release";

        private void OnEnable()
        {
            if (throwController != null)
                throwController.OnThrowCompleted += HandleThrowCompleted;
        }

        private void OnDisable()
        {
            if (throwController != null)
                throwController.OnThrowCompleted -= HandleThrowCompleted;
        }

        private void HandleThrowCompleted(bool isValid, float distance, string releaseQuality)
        {
            RecordThrow(isValid, distance, releaseQuality);
        }

        public void RecordThrow(bool isValid, float distance, string releaseQuality)
        {
            StoryStateManager storyState = StoryStateManager.Instance;
            if (storyState == null || !isValid)
                return;

            storyState.SetFlag(validThrowFlag);

            if (distance >= targetDistance)
                storyState.SetFlag(targetReachedFlag);

            if (string.Equals(releaseQuality, "PERFECT", System.StringComparison.OrdinalIgnoreCase))
                storyState.SetFlag(perfectReleaseFlag);
        }
    }
}
