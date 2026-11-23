using System;
using UnityEngine;
using UnityEngine.Events;

namespace FinalApproach.Story
{
    /// <summary>
    /// Sets a result flag when all prerequisite flags exist. This allows several
    /// household tasks or training goals to complete one larger objective.
    /// </summary>
    public sealed class StoryFlagGate : MonoBehaviour
    {
        [SerializeField] private string[] requiredFlags = Array.Empty<string>();
        [SerializeField] private string resultFlag;
        [SerializeField] private UnityEvent onGateOpened;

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
            Evaluate();
        }

        private void Evaluate()
        {
            StoryStateManager state = StoryStateManager.Instance;
            if (state == null || string.IsNullOrWhiteSpace(resultFlag) || state.HasFlag(resultFlag))
                return;

            if (!state.HasAllFlags(requiredFlags))
                return;

            state.SetFlag(resultFlag);
            onGateOpened?.Invoke();
        }
    }
}
