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
                    Debug.Log("Assignment 03 Play Mode smoke test passed: MainMenu -> Story_Home -> dialogue/objective/state.");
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

            if (EditorApplication.timeSinceStartup - startTime > 25d)
            {
                Fail("Timed out after 25 seconds.");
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

            if (stage != 1 || SceneManager.GetActiveScene().name != "Story_Home")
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

            Pass();
        }

        private static void Pass()
        {
            EditorApplication.update -= Tick;
            SessionState.SetString(ResultKey, "PASS");
            EditorApplication.ExitPlaymode();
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
