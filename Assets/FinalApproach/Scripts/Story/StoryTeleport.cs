using System.Collections;
using UnityEngine;
using TMPro;

// ==================================================
// STORY TELEPORT
// Watches for a story flag, then moves the player to a new
// area inside the same scene. Used in Level 2: when Mom's
// farewell dialogue finishes (momSaidGoodbye), a full-screen
// story card plays ("That night, Mom passed away in her
// sleep.") and the player wakes inside the dream area.
// Optionally swaps two environment roots (hospital / dream)
// so lighting and props change with the state of the story.
// ==================================================
public class StoryTeleport : MonoBehaviour
{
    [Header("When this flag is set")]
    public string watchFlag = "momSaidGoodbye";

    [Header("Do this")]
    public Transform destination;

    [TextArea(2, 4)]
    public string storyCardText;
    public float cardSeconds = 5f;

    [Header("UI (wired by StoryContentBuilder)")]
    public GameObject storyCardPanel;
    public TMP_Text storyCardLabel;

    [Header("Environment Swap (optional)")]
    public GameObject rootToDisable;
    public GameObject rootToEnable;

    [Header("Fog (optional)")]
    public bool changeFog;
    public Color fogColor = Color.white;
    public float fogDensity = 0.04f;

    private bool fired;

    private void Start()
    {
        if (StoryStateManager.Instance != null)
            StoryStateManager.Instance.OnFlagSet += OnFlag;
    }

    private void OnDestroy()
    {
        if (StoryStateManager.Instance != null)
            StoryStateManager.Instance.OnFlagSet -= OnFlag;
    }

    private void OnFlag(string flag)
    {
        if (fired || flag != watchFlag) return;
        fired = true;
        StartCoroutine(TeleportRoutine());
    }

    private IEnumerator TeleportRoutine()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (SimplePlayerWalker.Instance != null)
            SimplePlayerWalker.Instance.Freeze(true);

        // Story card: the moment between the worlds.
        if (storyCardPanel != null)
        {
            if (storyCardLabel != null)
                storyCardLabel.text = storyCardText;
            storyCardPanel.SetActive(true);
            yield return new WaitForSeconds(cardSeconds);
            storyCardPanel.SetActive(false);
        }

        if (rootToDisable != null) rootToDisable.SetActive(false);
        if (rootToEnable != null) rootToEnable.SetActive(true);

        if (changeFog)
        {
            // The dream has its own weather.
            RenderSettings.fog = true;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = fogDensity;
        }

        if (playerObject != null && destination != null)
        {
            CharacterController cc =
                playerObject.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;   // required to move a CharacterController
            playerObject.transform.SetPositionAndRotation(
                destination.position, destination.rotation);
            if (cc != null) cc.enabled = true;
        }

        if (SimplePlayerWalker.Instance != null)
            SimplePlayerWalker.Instance.Freeze(false);
    }
}
