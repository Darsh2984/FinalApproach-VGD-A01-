using UnityEngine;

// ==================================================
// STORY PREP GUARD (AthletePreparation scene)
// The preparation scene has its own countdown timer and
// run controller. While a story conversation is open there
// (Coach Hany at the entrance), this guard pauses the
// countdown and disables the run controller so the player
// is not rushed out of the dialogue. When the conversation
// ends, the timer restarts fresh and control returns.
// ==================================================
public class StoryPrepGuard : MonoBehaviour
{
    private PreparationTimer timer;
    private PlayerRunController runController;
    private bool dialogueWasOpen;

    private void Start()
    {
        timer = FindAnyObjectByType<PreparationTimer>();
        runController = FindAnyObjectByType<PlayerRunController>();
    }

    private void Update()
    {
        bool dialogueOpen = DialogueManager.Instance != null &&
                            DialogueManager.Instance.IsOpen;

        if (dialogueOpen == dialogueWasOpen) return;
        dialogueWasOpen = dialogueOpen;

        if (dialogueOpen)
        {
            if (timer != null) timer.StopTimer();
            if (runController != null) runController.enabled = false;
        }
        else
        {
            // Fresh preparation time after the talk, per the
            // coach's own words: "Take your time in here."
            if (timer != null) timer.ResetTimer();
            if (runController != null) runController.enabled = true;
        }
    }
}
