using UnityEngine;
using UnityEngine.Events;

namespace FinalApproach.Story
{
    /// <summary>
    /// Distance-based E interaction used for household tasks, conversations and doors.
    /// It reuses NarrativeTrigger so story rules remain data-driven and testable.
    /// </summary>
    public sealed class StoryInteractable : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private NarrativeTrigger narrativeTrigger;
        [SerializeField] private string prompt = "[E] Interact";
        [SerializeField, Min(0.1f)] private float interactionDistance = 2.5f;
        [SerializeField] private bool disableAfterSuccessfulUse = true;
        [SerializeField] private UnityEvent onInteracted;

        private bool hasBeenUsed;

        public UnityEvent OnInteracted => onInteracted;

        private void Start()
        {
            if (player == null)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null)
                    player = playerObject.transform;
            }
        }

        private void Update()
        {
            if (hasBeenUsed || player == null || DialogueManager.Instance?.IsOpen == true)
            {
                StoryInteractionUI.Instance?.Hide();
                return;
            }

            bool isNearby = Vector3.Distance(player.position, transform.position) <= interactionDistance;
            if (!isNearby)
            {
                StoryInteractionUI.Instance?.Hide();
                return;
            }

            StoryInteractionUI.Instance?.Show(prompt);
            if (!Input.GetKeyDown(KeyCode.E))
                return;

            bool succeeded = narrativeTrigger == null || narrativeTrigger.TryTrigger();
            if (!succeeded)
                return;

            onInteracted?.Invoke();
            if (disableAfterSuccessfulUse)
            {
                hasBeenUsed = true;
                StoryInteractionUI.Instance?.Hide();
            }
        }

        private void OnDisable()
        {
            StoryInteractionUI.Instance?.Hide();
        }
    }
}
