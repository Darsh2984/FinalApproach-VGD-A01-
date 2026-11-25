using System;
using UnityEngine;
using UnityEngine.Events;

namespace FinalApproach.Story
{
    /// <summary>
    /// Reusable one-shot trigger for dialogue, objectives, story items and flags.
    /// It can activate automatically on entry or through an explicit player interaction.
    /// </summary>
    public sealed class NarrativeTrigger : MonoBehaviour
    {
        [Header("Activation")]
        [SerializeField] private bool activateOnPlayerEnter = true;
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private bool triggerOnlyOnce = true;

        [Header("Requirements")]
        [SerializeField] private string[] requiredFlags = Array.Empty<string>();
        [SerializeField] private string blockingFlag;

        [Header("Narrative Result")]
        [SerializeField] private DialogueData dialogue;
        [SerializeField] private ObjectiveData objectiveToStart;
        [SerializeField] private StoryInventoryItemData itemToAdd;
        [SerializeField] private string flagToSet;
        [SerializeField] private UnityEvent onTriggered;

        private bool hasTriggered;

        /// <summary>
        /// Configures an explicit E-key interaction without relying on editor reflection.
        /// Direct assignment is important for DialogueData references on generated scene objects.
        /// </summary>
        public void ConfigureInteraction(DialogueData dialogueData, string[] requirements, string resultFlag)
        {
            activateOnPlayerEnter = false;
            dialogue = dialogueData;
            requiredFlags = requirements ?? Array.Empty<string>();
            flagToSet = resultFlag;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (activateOnPlayerEnter && other.CompareTag(playerTag))
                TryTrigger();
        }

        public bool TryTrigger()
        {
            if (triggerOnlyOnce && hasTriggered)
                return false;

            StoryStateManager storyState = StoryStateManager.Instance;
            if (storyState == null)
            {
                Debug.LogWarning("NarrativeTrigger: StoryStateManager is missing.", this);
                return false;
            }

            if (!storyState.HasAllFlags(requiredFlags))
                return false;
            if (!string.IsNullOrWhiteSpace(blockingFlag) && storyState.HasFlag(blockingFlag))
                return false;

            hasTriggered = true;

            if (objectiveToStart != null)
                ObjectiveManager.Instance?.SetObjective(objectiveToStart);
            if (itemToAdd != null)
                StoryInventoryManager.Instance?.AddItem(itemToAdd);
            if (!string.IsNullOrWhiteSpace(flagToSet))
                storyState.SetFlag(flagToSet);
            if (dialogue != null)
                DialogueManager.Instance?.StartDialogue(dialogue);

            onTriggered?.Invoke();
            return true;
        }
    }
}
