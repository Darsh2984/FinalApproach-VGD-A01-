using UnityEngine;

// ==================================================
// STORY TRIGGER
// A story beat placed in the world: entering the zone can
// start a dialogue and/or set a flag. FireOnce stops the
// same beat replaying when the player walks through again.
// requiredFlag makes the beat wait until the story is ready.
// ==================================================
[RequireComponent(typeof(Collider))]
public class StoryTrigger : MonoBehaviour
{
    [Header("What Happens")]
    public DialogueData dialogue;
    public string flagToSet;

    [Header("Conditions")]
    public string requiredFlag;
    public bool fireOnce = true;

    [Header("Feedback")]
    [TextArea(1, 3)]
    public string noteOnEnter;

    private bool fired;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (fired && fireOnce) return;

        if (!string.IsNullOrEmpty(requiredFlag) &&
            (StoryStateManager.Instance == null ||
             !StoryStateManager.Instance.HasFlag(requiredFlag)))
            return;

        fired = true;

        if (dialogue != null &&
            DialogueManager.Instance != null)
            DialogueManager.Instance.StartDialogue(dialogue);

        if (!string.IsNullOrEmpty(flagToSet))
            StoryStateManager.Instance.SetFlag(flagToSet);

        if (!string.IsNullOrEmpty(noteOnEnter) &&
            StoryBootstrapper.Instance != null)
            StoryBootstrapper.Instance.ShowNote(noteOnEnter);
    }
}
