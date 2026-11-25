using UnityEngine;
using TMPro;

// ==================================================
// OBJECTIVE MANAGER
// Keeps the HUD objective line in sync with the story.
// When a mapped flag is set, the objective updates:
// "Talk to Mom" becomes "Pack your bag". The player
// should never wonder what to do next (Signs & Feedback).
// ==================================================
public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance { get; private set; }

    [System.Serializable]
    public class ObjectiveStep
    {
        public string flag;

        [TextArea]
        public string objective;
    }

    [Header("UI (wired by StoryBootstrapper)")]
    public TMP_Text objectiveText;

    [Header("Objectives, in story order")]
    public ObjectiveStep[] steps;

    [TextArea]
    public string startingObjective = "";

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (objectiveText != null)
            objectiveText.text = startingObjective;

        if (StoryStateManager.Instance != null)
            StoryStateManager.Instance.OnFlagSet += OnStoryFlag;
    }

    private void OnDestroy()
    {
        if (StoryStateManager.Instance != null)
            StoryStateManager.Instance.OnFlagSet -= OnStoryFlag;
    }

    private void OnStoryFlag(string flag)
    {
        if (steps == null) return;

        foreach (ObjectiveStep step in steps)
        {
            if (step.flag == flag)
                SetObjective(step.objective);
        }
    }

    public void SetObjective(string text)
    {
        if (objectiveText != null)
            objectiveText.text = "OBJECTIVE:  " + text;

        Debug.Log("[Objective] " + text);
    }
}
