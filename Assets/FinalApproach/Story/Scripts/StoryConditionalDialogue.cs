using System;
using System.Collections;
using UnityEngine;

namespace FinalApproach.Story
{
    /// <summary>
    /// Starts a conversation after all specified flags are present. Waiting until the
    /// current dialogue closes prevents two story beats from competing for the UI.
    /// </summary>
    public sealed class StoryConditionalDialogue : MonoBehaviour
    {
        [SerializeField] private string[] requiredFlags = Array.Empty<string>();
        [SerializeField] private string blockingFlag;
        [SerializeField] private DialogueData dialogue;

        private bool hasStarted;
        private Coroutine pendingRoutine;

        public void ConfigureBeat(DialogueData dialogueData, string[] requirements, string blockWhenFlagSet)
        {
            dialogue = dialogueData;
            requiredFlags = requirements ?? Array.Empty<string>();
            blockingFlag = blockWhenFlagSet;
        }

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
            if (hasStarted || pendingRoutine != null || state == null || dialogue == null)
                return;
            if (!string.IsNullOrWhiteSpace(blockingFlag) && state.HasFlag(blockingFlag))
                return;
            if (!state.HasAllFlags(requiredFlags))
                return;

            pendingRoutine = StartCoroutine(StartWhenDialogueIsFree());
        }

        private IEnumerator StartWhenDialogueIsFree()
        {
            yield return null;
            while (DialogueManager.Instance != null && DialogueManager.Instance.IsOpen)
                yield return null;

            pendingRoutine = null;
            hasStarted = true;
            DialogueManager.Instance?.StartDialogue(dialogue);
        }
    }
}
