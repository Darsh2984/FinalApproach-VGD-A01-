using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterStoryTutorialSuppression()
    {
        SceneManager.sceneLoaded -= HideTutorialInStoryScene;
        SceneManager.sceneLoaded += HideTutorialInStoryScene;
        HideTutorialInStoryScene(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private static void HideTutorialInStoryScene(Scene scene, LoadSceneMode mode)
    {
        if (!scene.IsValid() || !scene.name.StartsWith("Story_", System.StringComparison.OrdinalIgnoreCase))
            return;

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == "HowToPlayPanel")
                    child.gameObject.SetActive(false);
            }
        }
    }

    // ====================================
    // REFERENCES
    // ====================================

    [Header("Player References")]

    [SerializeField]
    private Transform player;

    [SerializeField]
    private PlayerRunController runController;

    [SerializeField]
    private ThrowController throwController;

    [Header("Camera Reference")]

    [SerializeField]
    private CameraDirector cameraDirector;
    
    [Header("How to Play")]
    [SerializeField] private GameObject howToPlayPanel;
    [Tooltip("Keep enabled for the standalone Assignment 01 stadium. Story stadiums disable it.")]
    [SerializeField] private bool tutorialEnabled = true;

    private bool tutorialOpen = false;



    // ====================================
    // UI REFERENCES
    // ====================================

    [Header("UI References")]

    [SerializeField]
    private TMP_Text attemptText;

    [SerializeField]
    private TMP_Text resultText;


    // ====================================
    // COMPETITION SETTINGS
    // ====================================

    [Header("Competition Settings")]

    [SerializeField]
    private int maximumAttempts = 3;


    // ====================================
    // SCORE VARIABLES
    // ====================================

    [Header("Scores")]

    [SerializeField]
    private int currentAttempt = 1;

    [SerializeField]
    private float roundBest = 0f;

    [SerializeField]
    private float personalBest = 0f;

    [SerializeField]
    private float lastDistance = 0f;


    // ====================================
    // INTERNAL STATE
    // ====================================

    private Vector3 startingPosition;

    private Quaternion startingRotation;

    private bool isAttemptComplete = false;

    private bool isRoundComplete = false;


    // ====================================
    // INITIALIZATION
    // ====================================

    private void Start()
    {
        startingPosition =
            player.position;

        startingRotation =
            player.rotation;


        currentAttempt = 1;

        roundBest = 0f;

        personalBest = 0f;

        lastDistance = 0f;


        // Listen for completed throws.

        throwController.OnThrowCompleted +=
            HandleThrowCompleted;


        UpdateAttemptUI();

        resultText.text = "";

        if (ShouldShowTutorial())
            ShowTutorial();
        else
            HideTutorialPanel();

    }


    // ====================================
    // UPDATE
    // ====================================

    private void Update()
    {
        // H opens or closes instructions during the run-up.
        if (ShouldShowTutorial() && Input.GetKeyDown(KeyCode.H))
        {
            if (tutorialOpen)
            {
                StartGameFromTutorial();
            }
            else
            {
                ShowTutorial();
            }
        }

        // Don't process Enter while instructions are open.
        if (tutorialOpen)
        {
            return;
        }

        // Story feedback can appear after a completed throw. Let that dialogue
        // consume E/Enter first, then accept the next press for the attempt reset.
        if (FinalApproach.Story.DialogueManager.Instance?.IsOpen == true)
        {
            return;
        }

        if (!isAttemptComplete)
        {
            return;
        }

        bool advancePressed = Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.E);
        if (advancePressed)
        {
            if (isRoundComplete)
            {
                StartNewRound();
            }
            else
            {
                StartNextAttempt();
            }
        }
    }


    // ====================================
    // CLEAR OPENING MESSAGE
    // ====================================

    private void ClearOpeningMessage()
    {
        if (!isAttemptComplete)
        {
            resultText.text = "";
        }
    }


    // ====================================
    // THROW COMPLETED
    // ====================================

    private void HandleThrowCompleted(
        bool isValid,
        float distance,
        string releaseQuality
    )
    {
        isAttemptComplete = true;
        tutorialOpen = false;
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);


        if (!isValid)
        {
            lastDistance = 0f;

            bool crossedLine = string.Equals(releaseQuality, "FOUL", System.StringComparison.OrdinalIgnoreCase);
            resultText.text = crossedLine
                ? "FOUL!\n\nThe athlete crossed the line.\n\n"
                : "NO MARK\n\nThe javelin did not land inside the valid sector.\n\n";
        }
        else
        {
            lastDistance = distance;


            if (distance > roundBest)
            {
                roundBest = distance;
            }


            if (distance > personalBest)
            {
                personalBest = distance;
            }


            resultText.text =
                "THROW RESULT\n\n" +

                "Distance: " +
                distance.ToString("F2") +
                " m\n" +

                "Release: " +
                releaseQuality +
                "\n\n";
        }


        // Check whether all attempts are finished.

        if (currentAttempt >= maximumAttempts)
        {
            CompleteRound();
        }
        else
        {
            resultText.text +=
                "Round Best: " +
                roundBest.ToString("F2") +
                " m\n\n" +

                "Personal Best: " +
                personalBest.ToString("F2") +
                " m\n\n" +

                "PRESS E OR ENTER FOR NEXT ATTEMPT";
        }
    }


    // ====================================
    // COMPLETE ROUND
    // ====================================

    private void CompleteRound()
    {
        isRoundComplete = true;


        resultText.text +=
            "COMPETITION COMPLETE!\n\n" +

            "Round Best: " +
            roundBest.ToString("F2") +
            " m\n\n" +

            "Personal Best: " +
            personalBest.ToString("F2") +
            " m\n\n" +

            "PRESS E OR ENTER FOR NEW ROUND";
    }


    // ====================================
    // NEXT ATTEMPT
    // ====================================

    private void StartNextAttempt()
    {
        currentAttempt++;

        ResetPlayerAndThrow();

        UpdateAttemptUI();

        ShowTutorial();
    }


    // ====================================
    // NEW ROUND
    // ====================================

    private void StartNewRound()
    {
        currentAttempt = 1;

        roundBest = 0f;

        lastDistance = 0f;

        isRoundComplete = false;


        // Personal best is intentionally kept.

        ResetPlayerAndThrow();

        UpdateAttemptUI();

        ShowTutorial();
    }


    // ====================================
    // RESET PLAYER AND THROW
    // ====================================

    private void ResetPlayerAndThrow()
    {
        // Reset the player to starting location.

        player.position =
            startingPosition;

        player.rotation =
            startingRotation;


        // Reset throw system.

        throwController.ResetThrow();


        // Reset running speed and input state.

        runController.ResetRunning();

        // Return camera to athlete.

        cameraDirector.ResetToPlayer();


        isAttemptComplete = false;

        resultText.text = "";
    }


    // ====================================
    // UPDATE ATTEMPT UI
    // ====================================

    private void UpdateAttemptUI()
    {
        attemptText.text =
            "ATTEMPT: " +
            currentAttempt +
            " / " +
            maximumAttempts;
    }

    public void ShowTutorial()
    {
        if (!ShouldShowTutorial())
        {
            HideTutorialPanel();
            return;
        }

        // Don't interrupt a throw or a completed result.
        if (isAttemptComplete || throwController.HasThrown)
        {
            return;
        }

        tutorialOpen = true;

        howToPlayPanel.SetActive(true);

        runController.StopRunning();

        throwController.enabled = false;
    }


    public void StartGameFromTutorial()
    {
        tutorialOpen = false;

        howToPlayPanel.SetActive(false);

        throwController.enabled = true;

        runController.ResumeRunning();
    }

    private bool ShouldShowTutorial()
    {
        return tutorialEnabled && !SceneManager.GetActiveScene().name.StartsWith(
            "Story_", System.StringComparison.OrdinalIgnoreCase);
    }

    private void HideTutorialPanel()
    {
        tutorialOpen = false;
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);
    }

    // ====================================
    // CLEANUP
    // ====================================

    private void OnDestroy()
    {
        if (throwController != null)
        {
            throwController.OnThrowCompleted -=
                HandleThrowCompleted;
        }
    }
}
