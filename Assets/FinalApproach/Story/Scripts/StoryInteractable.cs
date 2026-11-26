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
        [SerializeField] private Transform interactionTarget;
        [SerializeField] private NarrativeTrigger narrativeTrigger;
        [SerializeField] private string prompt = "[E] Interact";
        [SerializeField, Min(0.1f)] private float interactionDistance = 3.5f;
        [SerializeField] private bool disableAfterSuccessfulUse = true;
        [SerializeField] private UnityEvent onInteracted;

        private bool hasBeenUsed;

        public UnityEvent OnInteracted => onInteracted;

        public void ConfigureInteraction(Transform playerTransform, Transform targetTransform,
            NarrativeTrigger trigger, string promptText, float distance, bool disableAfterUse = true)
        {
            player = playerTransform;
            interactionTarget = targetTransform;
            narrativeTrigger = trigger;
            prompt = promptText;
            interactionDistance = Mathf.Max(0.1f, distance);
            disableAfterSuccessfulUse = disableAfterUse;
        }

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
                StoryInteractionUI.Instance?.Hide(this);
                return;
            }

            bool isNearby = DistanceToInteractionTarget() <= interactionDistance;
            if (!isNearby)
            {
                StoryInteractionUI.Instance?.Hide(this);
                return;
            }

            StoryInteractionUI.Instance?.Show(this, prompt);
            if (!Input.GetKeyDown(KeyCode.E))
                return;

            bool succeeded = narrativeTrigger == null || narrativeTrigger.TryTrigger();
            if (!succeeded)
                return;

            onInteracted?.Invoke();
            if (disableAfterSuccessfulUse)
            {
                hasBeenUsed = true;
                StoryInteractionUI.Instance?.Hide(this);
            }
        }

        private float DistanceToInteractionTarget()
        {
            Transform target = interactionTarget != null ? interactionTarget : transform;
            float closestDistance = Vector3.Distance(player.position, target.position);

            foreach (Collider targetCollider in target.GetComponentsInChildren<Collider>(true))
            {
                if (!targetCollider.enabled)
                    continue;
                closestDistance = Mathf.Min(closestDistance,
                    Vector3.Distance(player.position, targetCollider.ClosestPoint(player.position)));
            }

            foreach (Renderer targetRenderer in target.GetComponentsInChildren<Renderer>(true))
            {
                closestDistance = Mathf.Min(closestDistance,
                    Vector3.Distance(player.position, targetRenderer.bounds.ClosestPoint(player.position)));
            }

            return closestDistance;
        }

        private void OnDisable()
        {
            StoryInteractionUI.Instance?.Hide(this);
        }
    }
}
