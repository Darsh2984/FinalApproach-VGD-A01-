using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// ==================================================
// STORY SCENE GATE
// A door or exit that connects two story scenes. It only
// opens when the required story flag is set (the front door
// opens once your bag is packed), which makes the scene
// change a narrative marker, not just a doorway. If locked,
// it explains in fiction terms why you cannot leave yet.
// ==================================================
public class StorySceneGate : MonoBehaviour
{
    [Header("Requirement")]
    public string requiredFlag;
    public string flagSetOnPass;

    [Header("Destination")]
    public string nextSceneName;

    [TextArea]
    public string loadingRecap;

    [Header("Locked Feedback")]
    [TextArea(1, 3)]
    public string lockedMessage = "You are not ready to leave yet.";

    [Header("Interaction")]
    public string promptLabel = "[E] Leave";
    public float interactionDistance = 3f;
    public GameObject promptObject;
    public TMP_Text promptText;

    private Transform player;

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
            player = playerObject.transform;

        if (promptObject != null)
            promptObject.SetActive(false);
    }

    private void Update()
    {
        if (player == null) return;
        if (DialogueManager.Instance != null &&
            DialogueManager.Instance.IsOpen) return;

        bool isNearby =
            Vector3.Distance(transform.position, player.position)
            <= interactionDistance;

        if (promptObject != null)
            promptObject.SetActive(isNearby);

        if (isNearby && promptText != null)
            promptText.text = promptLabel;

        if (isNearby && Input.GetKeyDown(KeyCode.E))
            TryPass();
    }

    private void TryPass()
    {
        bool unlocked =
            string.IsNullOrEmpty(requiredFlag) ||
            (StoryStateManager.Instance != null &&
             StoryStateManager.Instance.HasFlag(requiredFlag));

        if (!unlocked)
        {
            if (StoryBootstrapper.Instance != null)
                StoryBootstrapper.Instance.ShowNote(lockedMessage);
            return;
        }

        if (!string.IsNullOrEmpty(flagSetOnPass))
            StoryStateManager.Instance.SetFlag(flagSetOnPass);

        if (LoadingScreenManager.Instance != null)
            LoadingScreenManager.Instance.LoadScene(nextSceneName, loadingRecap);
        else
            SceneManager.LoadScene(nextSceneName);
    }
}
