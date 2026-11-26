using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FinalApproach.Story
{
    /// <summary>
    /// Adds an explicit E-key start to story competitions. It keeps the athlete and
    /// throw controls disabled after the opening dialogue until the player confirms
    /// they are ready, and works even with already-generated stadium scenes.
    /// </summary>
    public sealed class StoryCompetitionStartGate : MonoBehaviour
    {
        private PlayerRunController runController;
        private ThrowController throwController;
        private GameManager gameManager;
        private string startFlag;
        private StorySceneTransition finalTransition;
        private bool started;
        private bool finalAdvanceStarted;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            SceneManager.sceneLoaded -= SetupForScene;
            SceneManager.sceneLoaded += SetupForScene;
        }

        private static void SetupForScene(Scene scene, LoadSceneMode mode)
        {
            bool isTraining = scene.name == "Story_TrainingStadium";
            bool isFinal = scene.name == "Story_FinalTournament";
            if (!isTraining && !isFinal)
                return;

            ThrowController throwController = Object.FindAnyObjectByType<ThrowController>();
            PlayerRunController runController = Object.FindAnyObjectByType<PlayerRunController>();
            GameManager gameManager = Object.FindAnyObjectByType<GameManager>(FindObjectsInactive.Include);
            if (throwController == null || runController == null || gameManager == null)
            {
                Debug.LogError("Story competition start gate could not find the stadium controllers.");
                return;
            }

            string introFlag = isTraining ? "training_stadium_intro_complete" : "final_intro_complete";
            string startFlag = isTraining ? "training_run_started" : "final_run_started";
            string label = isTraining ? "Begin Training Run-Up" : "Begin Final Run-Up";

            GameObject host = new("CompetitionStart_StoryInteraction");
            host.transform.position = runController.transform.position + Vector3.up * 0.25f;
            StoryCompetitionStartGate gate = host.AddComponent<StoryCompetitionStartGate>();
            gate.runController = runController;
            gate.throwController = throwController;
            gate.gameManager = gameManager;
            gate.startFlag = startFlag;
            if (isFinal)
            {
                GameObject podium = GameObject.Find("FinalPodium_StoryInteraction");
                gate.finalTransition = podium != null ? podium.GetComponent<StorySceneTransition>() : null;
            }

            NarrativeTrigger trigger = host.AddComponent<NarrativeTrigger>();
            trigger.ConfigureInteraction(null, new[] { introFlag }, startFlag);
            StoryInteractable interaction = host.AddComponent<StoryInteractable>();
            interaction.ConfigureInteraction(runController.transform, host.transform, trigger,
                "[E] Begin Run-Up", 5f);
            StoryWorldMarker marker = host.AddComponent<StoryWorldMarker>();
            marker.ConfigureMarker(label, new[] { introFlag }, startFlag, 3.2f);

            gate.ApplyCurrentState();
        }

        private void Start()
        {
            if (StoryStateManager.Instance != null)
                StoryStateManager.Instance.OnFlagSet += HandleFlagSet;
            ApplyCurrentState();
            TryBeginFinalAdvance();
        }

        private void Update()
        {
            if (!started)
                LockCompetitionControls();
        }

        private void OnDestroy()
        {
            if (StoryStateManager.Instance != null)
                StoryStateManager.Instance.OnFlagSet -= HandleFlagSet;
        }

        private void HandleFlagSet(string flag)
        {
            if (flag == startFlag)
                BeginCompetition();
            if (flag == "final_won")
                TryBeginFinalAdvance();
        }

        private void ApplyCurrentState()
        {
            if (StoryStateManager.Instance?.HasFlag(startFlag) == true)
                BeginCompetition();
            else
                LockCompetitionControls();
        }

        private void LockCompetitionControls()
        {
            if (runController != null)
            {
                runController.StopRunning();
                runController.enabled = false;
            }
            if (throwController != null)
                throwController.enabled = false;
            if (gameManager != null)
                gameManager.enabled = false;
        }

        private void BeginCompetition()
        {
            if (started)
                return;

            started = true;
            if (runController != null)
            {
                runController.enabled = true;
                runController.ResumeRunning();
            }
            if (throwController != null)
                throwController.enabled = true;
            if (gameManager != null)
                gameManager.enabled = true;
        }

        private void TryBeginFinalAdvance()
        {
            if (finalAdvanceStarted || finalTransition == null ||
                StoryStateManager.Instance?.HasFlag("final_won") != true)
                return;

            finalAdvanceStarted = true;
            StartCoroutine(AdvanceAfterVictoryDialogue());
        }

        private IEnumerator AdvanceAfterVictoryDialogue()
        {
            while (DialogueManager.Instance != null && DialogueManager.Instance.IsOpen)
                yield return null;

            // Leave a short beat after the winning announcement before the epilogue fade.
            yield return new WaitForSecondsRealtime(1f);
            finalTransition.TryLoadDestination();
        }
    }
}
