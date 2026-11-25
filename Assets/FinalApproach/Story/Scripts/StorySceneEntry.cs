using UnityEngine;

namespace FinalApproach.Story
{
    /// <summary>
    /// Starts a chapter's opening beat and objective once per story session.
    /// </summary>
    public sealed class StorySceneEntry : MonoBehaviour
    {
        [SerializeField] private string sceneEnteredFlag;
        [SerializeField] private DialogueData openingDialogue;
        [SerializeField] private ObjectiveData startingObjective;

        public void ConfigureEntry(string enteredFlag, DialogueData dialogue, ObjectiveData objective)
        {
            sceneEnteredFlag = enteredFlag;
            openingDialogue = dialogue;
            startingObjective = objective;
        }

        private void Start()
        {
            StoryStateManager state = StoryStateManager.Instance;
            if (state == null)
                return;

            bool alreadyEntered = !string.IsNullOrWhiteSpace(sceneEnteredFlag) && state.HasFlag(sceneEnteredFlag);
            if (alreadyEntered)
                return;

            if (!string.IsNullOrWhiteSpace(sceneEnteredFlag))
                state.SetFlag(sceneEnteredFlag);
            if (startingObjective != null)
                ObjectiveManager.Instance?.SetObjective(startingObjective);
            if (openingDialogue != null)
                DialogueManager.Instance?.StartDialogue(openingDialogue);
        }
    }
}
