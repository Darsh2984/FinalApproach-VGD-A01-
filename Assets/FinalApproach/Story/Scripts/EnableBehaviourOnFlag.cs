using UnityEngine;

namespace FinalApproach.Story
{
    /// <summary>
    /// Delays an existing gameplay controller until an opening narrative beat finishes.
    /// This avoids changing the controller's original Assignment 01 implementation.
    /// </summary>
    public sealed class EnableBehaviourOnFlag : MonoBehaviour
    {
        [SerializeField] private Behaviour target;
        [SerializeField] private string requiredFlag;

        private void Start()
        {
            if (StoryStateManager.Instance != null)
                StoryStateManager.Instance.OnFlagSet += HandleFlagSet;
            Evaluate();
        }

        private void OnDestroy()
        {
            if (StoryStateManager.Instance != null)
                StoryStateManager.Instance.OnFlagSet -= HandleFlagSet;
        }

        private void HandleFlagSet(string flag)
        {
            if (flag == requiredFlag)
                Evaluate();
        }

        private void Evaluate()
        {
            if (target != null && StoryStateManager.Instance?.HasFlag(requiredFlag) == true)
                target.enabled = true;
        }
    }
}
