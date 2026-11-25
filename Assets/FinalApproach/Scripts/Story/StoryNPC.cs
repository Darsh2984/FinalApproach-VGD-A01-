using UnityEngine;
using TMPro;

// ==================================================
// STORY NPC
// A character the player can talk to. Shows a "[E] Talk"
// prompt in range (same interaction pattern as
// StadiumEntrance). If conditionFlag is set, the NPC uses
// alternateDialogue instead, so characters react to what
// the player has already done in the story.
// ==================================================
public class StoryNPC : MonoBehaviour
{
    [Header("Who this is")]
    public string npcName = "Mom";

    [Header("Conversations")]
    public DialogueData defaultDialogue;
    public DialogueData alternateDialogue;
    public string conditionFlag;

    [Header("Interaction")]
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
            promptText.text = "[E] Talk to " + npcName;

        if (isNearby && Input.GetKeyDown(KeyCode.E))
        {
            bool useAlternate =
                !string.IsNullOrEmpty(conditionFlag) &&
                StoryStateManager.Instance != null &&
                StoryStateManager.Instance.HasFlag(conditionFlag);

            DialogueData data =
                useAlternate && alternateDialogue != null
                    ? alternateDialogue
                    : defaultDialogue;

            if (data != null)
                DialogueManager.Instance.StartDialogue(data);
        }
    }
}
