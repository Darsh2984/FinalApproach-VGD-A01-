using System;
using UnityEngine;

namespace FinalApproach.Story
{
    /// <summary>
    /// Scene-local bridge that pauses the listed movement/camera behaviours while
    /// dialogue is visible, without coupling DialogueManager to a specific controller.
    /// </summary>
    public sealed class NarrativeInputGate : MonoBehaviour
    {
        [SerializeField] private Behaviour[] gameplayBehaviours = Array.Empty<Behaviour>();

        private void Start()
        {
            if (DialogueManager.Instance == null)
                return;

            DialogueManager.Instance.OnDialogueStarted += HandleDialogueStarted;
            DialogueManager.Instance.OnDialogueFinished += HandleDialogueFinished;
            SetGameplayEnabled(!DialogueManager.Instance.IsOpen);
        }

        private void OnDestroy()
        {
            if (DialogueManager.Instance == null)
                return;

            DialogueManager.Instance.OnDialogueStarted -= HandleDialogueStarted;
            DialogueManager.Instance.OnDialogueFinished -= HandleDialogueFinished;
        }

        private void HandleDialogueStarted(DialogueData dialogue)
        {
            SetGameplayEnabled(false);
        }

        private void HandleDialogueFinished(DialogueData dialogue)
        {
            SetGameplayEnabled(true);
        }

        private void SetGameplayEnabled(bool enabled)
        {
            foreach (Behaviour behaviour in gameplayBehaviours)
            {
                if (behaviour != null)
                    behaviour.enabled = enabled;
            }
        }
    }
}
