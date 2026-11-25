using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// ==================================================
// STADIUM STORY HOOK
// Turns the existing competition into the story's finale
// WITHOUT touching GameManager or ThrowController: it simply
// subscribes to the public ThrowController.OnThrowCompleted
// event, the same event GameManager already uses.
//
// After each attempt the player hears a remembered line from
// Mom (environmental/emotional storytelling). After the final
// attempt, the ending plays: the medal, the photo at home,
// and closing words that change with the Level 2 choice
// (stayedWithMom / wentToTraining). The ending is a foldback:
// different words, same destination.
// ==================================================
public class StadiumStoryHook : MonoBehaviour
{
    [Header("Ending (wired by StoryContentBuilder)")]
    public GameObject endingPanel;
    public StoryMedalEnding medalEnding;
    public TMP_Text endingTitle;
    public TMP_Text endingBody;
    public Button menuButton;

    [Header("Settings")]
    public int attemptsPerRound = 3;
    public string menuSceneName = "StoryMainMenu";
    public float secondsBeforeEnding = 4f;

    [Header("Mom's remembered voice, one line per attempt")]
    [TextArea(1, 2)]
    public string[] memoryLines =
    {
        "Her voice, from every training morning: \"Chin up, habibi. Run like the wind owes you.\"",
        "Her voice, from the hospital bed: \"Strong arms. Soft heart. My champion.\"",
        "Her voice, from the dream: \"I will be in the front row of every throw. Always.\""
    };

    private int attemptsCompleted;
    private bool hasValidThrow;
    private float bestValidDistance;
    private bool endingPlayed;

    private ThrowController throwController;
    private GameManager gameManager;

    private void Start()
    {
        throwController = FindAnyObjectByType<ThrowController>();
        gameManager = FindAnyObjectByType<GameManager>();

        if (throwController != null)
            throwController.OnThrowCompleted += HandleThrow;
        else
            Debug.LogWarning(
                "[Story] StadiumStoryHook found no ThrowController.");

        if (endingPanel != null)
            endingPanel.SetActive(false);
    }


    private void OnDestroy()
    {
        if (throwController != null)
            throwController.OnThrowCompleted -= HandleThrow;
    }

    private void HandleThrow(
        bool isValid, float distance, string releaseQuality)
    {
        if (endingPlayed) return;

        attemptsCompleted++;

        if (isValid)
        {
            hasValidThrow = true;
            if (distance > bestValidDistance)
                bestValidDistance = distance;
        }

        bool roundOver = attemptsCompleted >= attemptsPerRound;

        // All fouls: no medal. Say so plainly and point at the
        // game's own retry - GameManager starts a new round on
        // Enter, and this hook counts the next round fresh.
        if (roundOver && !hasValidThrow)
        {
            if (StoryBootstrapper.Instance != null)
                StoryBootstrapper.Instance.ShowNote(
                    "Three fouls - the judges cannot place you. " +
                    "Press ENTER for a new round and qualify.");
            attemptsCompleted = 0;
            return;
        }

        // Mom's remembered voice between attempts.
        int lineIndex = (attemptsCompleted - 1) % memoryLines.Length;
        if (StoryBootstrapper.Instance != null)
            StoryBootstrapper.Instance.ShowNote(
                memoryLines[lineIndex]);

        // A valid throw in the books: the final is decided.
        if (roundOver)
            StartCoroutine(EndingRoutine());
    }

    private IEnumerator EndingRoutine()
    {
        endingPlayed = true;

        // Lock competition input while the ending plays: no more
        // throws, and Enter cannot start a new round behind the
        // ending panel. Re-enabled by loading the menu scene.
        if (throwController != null) throwController.enabled = false;
        if (gameManager != null) gameManager.enabled = false;

        // Let the final result text land first.
        yield return new WaitForSeconds(secondsBeforeEnding);

        bool stayed =
            StoryStateManager.Instance != null &&
            StoryStateManager.Instance.HasFlag("stayedWithMom");

        if (endingTitle != null)
            endingTitle.text = "NATIONAL CHAMPION  -  " +
                bestValidDistance.ToString("F2") + " m";

        if (endingBody != null)
        {
            // The foldback: the choice changes the words, not the win.
            string closing = stayed
                ? "Those nights by her bed were not lost training time.\n" +
                  "They were the reason this throw had something to carry."
                : "She told you to keep training, and you did.\n" +
                  "Every rep was a promise. Tonight it was kept.";

            endingBody.text =
                "The crowd is on its feet. Gold around your neck.\n\n" +
                "At home, the living room is quiet. You hang the medal " +
                "around the frame of her photo, where it catches the " +
                "evening light.\n\n" +
                closing + "\n\n" +
                "For Mom.\n\nTHE END";
        }

        // The staged ending: fade, the medal lowers onto her photo,
        // then the words. The panel covers the competition HUD.
        if (endingPanel != null)
            endingPanel.SetActive(true);

        if (medalEnding != null)
            yield return StartCoroutine(medalEnding.PlayRoutine());

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Bound to the ending panel's button.
    public void ReturnToMenu()
    {
        StoryStateManager.ResetStory();
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            menuSceneName);
    }
}
