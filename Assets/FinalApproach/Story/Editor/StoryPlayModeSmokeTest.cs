#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FinalApproach.Story.Editor
{
    /// <summary>
    /// Headless end-to-end check for the first narrative path. SessionState allows
    /// the test to survive the domain reload that occurs when Play Mode begins.
    /// </summary>
    [InitializeOnLoad]
    public static class StoryPlayModeSmokeTest
    {
        private const string ActiveKey = "FinalApproach.StorySmokeTest.Active";
        private const string ResultKey = "FinalApproach.StorySmokeTest.Result";
        private const string MenuScene = "Assets/FinalApproach/Story/Scenes/MainMenu.unity";

        private static double startTime;
        private static int stage;

        static StoryPlayModeSmokeTest()
        {
            EditorApplication.playModeStateChanged -= HandlePlayModeStateChanged;
            EditorApplication.playModeStateChanged += HandlePlayModeStateChanged;

            if (SessionState.GetBool(ActiveKey, false) && EditorApplication.isPlaying)
                BeginTicking();
        }

        [MenuItem("Final Approach/Assignment 03/Run Story Play Mode Smoke Test")]
        public static void Run()
        {
            SessionState.SetBool(ActiveKey, true);
            SessionState.SetString(ResultKey, string.Empty);
            EditorSceneManager.OpenScene(MenuScene, OpenSceneMode.Single);
            EditorApplication.EnterPlaymode();
        }

        private static void HandlePlayModeStateChanged(PlayModeStateChange state)
        {
            if (!SessionState.GetBool(ActiveKey, false))
                return;

            if (state == PlayModeStateChange.EnteredPlayMode)
            {
                BeginTicking();
            }
            else if (state == PlayModeStateChange.EnteredEditMode)
            {
                string result = SessionState.GetString(ResultKey, "Story smoke test did not finish.");
                bool passed = result == "PASS";
                SessionState.EraseBool(ActiveKey);
                SessionState.EraseString(ResultKey);

                if (passed)
                    Debug.Log("Assignment 03 Play Mode smoke test passed: MainMenu -> Home markers -> Preparation markers -> Stadium -> throw state.");
                else
                    Debug.LogError("Assignment 03 Play Mode smoke test failed: " + result);

                if (Application.isBatchMode)
                    EditorApplication.Exit(passed ? 0 : 1);
            }
        }

        private static void BeginTicking()
        {
            startTime = EditorApplication.timeSinceStartup;
            stage = 0;
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }

        private static void Tick()
        {
            if (!EditorApplication.isPlaying)
                return;

            if (EditorApplication.timeSinceStartup - startTime > 40d)
            {
                Fail("Timed out after 40 seconds.");
                return;
            }

            if (stage == 0)
            {
                if (SceneManager.GetActiveScene().name != "MainMenu" || StoryStateManager.Instance == null)
                    return;

                MainMenuController menu = Object.FindAnyObjectByType<MainMenuController>();
                if (menu == null)
                {
                    Fail("MainMenuController was not found.");
                    return;
                }

                menu.StartStory();
                stage = 1;
                return;
            }

            if (stage == 1)
            {
                if (SceneManager.GetActiveScene().name != "Story_Home")
                    return;

                StoryStateManager state = StoryStateManager.Instance;
                ObjectiveManager objectives = ObjectiveManager.Instance;
                DialogueManager dialogue = DialogueManager.Instance;

            if (state == null || !state.HasFlag("home_entered"))
                return;

            if (!state.HasFlag("story_started"))
            {
                Fail("The story_started flag was lost during the scene transition.");
                return;
            }
            if (objectives?.CurrentObjective == null || objectives.CurrentObjective.objectiveId != "home_intro")
            {
                Fail("The opening home objective did not activate.");
                return;
            }
            if (dialogue == null || !dialogue.IsOpen)
            {
                Fail("The opening mother dialogue did not activate.");
                return;
            }
            if (!HasMarker("DishesAtSink") || !HasMarker("TrainingLaundry") || !HasMarker("MotherMedicine") ||
                !HasMarker("Mother") || !HasMarker("FrontDoor"))
            {
                Fail("The home scene is missing required world-space objective markers.");
                return;
            }

                state.SetFlag("home_dishes_done");
                state.SetFlag("home_laundry_done");
                state.SetFlag("home_medicine_done");
                state.SetFlag("chapter1_complete");
                SceneManager.LoadSceneAsync("Story_TrainingPreparation");
                stage = 2;
                return;
            }

            if (stage == 2 && SceneManager.GetActiveScene().name == "Story_TrainingPreparation")
            {
            StoryStateManager state = StoryStateManager.Instance;
            StadiumEntrance entrance = Object.FindAnyObjectByType<StadiumEntrance>();
            if (state == null || entrance == null)
            {
                Fail("Training preparation scene did not initialize.");
                return;
            }
            if (entrance.enabled)
            {
                Fail("The legacy stadium entrance must remain disabled in the story scene.");
                return;
            }
            GameObject entranceInteraction = GameObject.Find("StadiumEntrance_StoryInteraction");
            NarrativeTrigger trigger = entranceInteraction != null ? entranceInteraction.GetComponent<NarrativeTrigger>() : null;
            StorySceneTransition transition = entranceInteraction != null ? entranceInteraction.GetComponent<StorySceneTransition>() : null;
            StoryInteractable interactable = entranceInteraction != null ? entranceInteraction.GetComponent<StoryInteractable>() : null;
            if (trigger == null || transition == null || interactable == null)
            {
                Fail("The story stadium entrance interaction chain is incomplete.");
                return;
            }
            if (!HasMarker("CompetitionJavelin_Check") || !HasMarker("Mother_TrainingSupport") ||
                entranceInteraction == null || entranceInteraction.GetComponent<StoryWorldMarker>() == null)
            {
                Fail("The preparation scene is missing an equipment, mother, or stadium waypoint marker.");
                return;
            }

            state.SetFlag("training_prep_intro_complete");
            state.SetFlag("prep_equipment_checked");
            state.SetFlag("prep_mother_encouragement");
            stage = 3;
            return;
            }

            if (stage == 3 && SceneManager.GetActiveScene().name == "Story_TrainingPreparation")
            {
            GameObject entranceInteraction = GameObject.Find("StadiumEntrance_StoryInteraction");
            NarrativeTrigger trigger = entranceInteraction != null ? entranceInteraction.GetComponent<NarrativeTrigger>() : null;
            StorySceneTransition transition = entranceInteraction != null ? entranceInteraction.GetComponent<StorySceneTransition>() : null;
            if (trigger == null || transition == null || !trigger.TryTrigger())
            {
                Fail("The story stadium entrance did not unlock after equipment and mother preparation beats.");
                return;
            }

            transition.TryLoadDestination();
            stage = 4;
            return;
            }

            if (stage == 4 && SceneManager.GetActiveScene().name == "Story_TrainingStadium")
            {
            StoryStateManager state = StoryStateManager.Instance;
            CompetitionStoryAdapter adapter = Object.FindAnyObjectByType<CompetitionStoryAdapter>();
            GameManager gameManager = Object.FindAnyObjectByType<GameManager>();
            if (state == null || adapter == null || gameManager == null)
            {
                Fail("Training stadium narrative integration did not initialize.");
                return;
            }
            if (gameManager.enabled)
            {
                Fail("GameManager started before the stadium opening dialogue completed.");
                return;
            }

            state.SetFlag("training_stadium_intro_complete");
            adapter.RecordThrow(true, 40f, "PERFECT");
            if (!state.HasFlag("story_valid_throw") || !state.HasFlag("story_target_reached") ||
                !state.HasFlag("story_perfect_release"))
            {
                Fail("Throw results did not update narrative flags.");
                return;
            }

            stage = 5;
            return;
            }

            if (stage == 5 && SceneManager.GetActiveScene().name == "Story_TrainingStadium")
            {
            GameManager gameManager = Object.FindAnyObjectByType<GameManager>();
            if (gameManager == null || !gameManager.enabled)
                return;

                Pass();
            }
        }

        private static void Pass()
        {
            EditorApplication.update -= Tick;
            SessionState.SetString(ResultKey, "PASS");
            EditorApplication.ExitPlaymode();
        }

        private static bool HasMarker(string objectName)
        {
            GameObject target = GameObject.Find(objectName);
            return target != null && target.GetComponent<StoryWorldMarker>() != null;
        }

        private static void Fail(string reason)
        {
            EditorApplication.update -= Tick;
            SessionState.SetString(ResultKey, reason);
            EditorApplication.ExitPlaymode();
        }
    }
}
#endif
