using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// ==================================================
// STORY CONTENT BUILDER
// One menu click: Story > Build Story Content
// Creates every dialogue asset, builds the three new story
// scenes (main menu, home, hospital + dream), adds the story
// layer to the two existing scenes, and fixes Build Settings.
// Everything new sits under roots named "STORY ..." so it is
// easy to find, adjust and review. Existing scripts and scene
// objects are never modified.
// ==================================================
public static class StoryContentBuilder
{
    private const string DialogueFolder =
        "Assets/FinalApproach/Dialogue";
    private const string StorySceneFolder =
        "Assets/FinalApproach/Scenes/Story";
    private const string PrefabFolder =
        "Assets/FinalApproach/Prefabs/Story";

    private const string SittingPersonModel =
        "Assets/FinalApproach/Models/SittingPerson01/source/sitting01.fbx";
    private const string AmbulancePrefab =
        "Assets/FinalApproach/Models/FreeAmbulance/prefabs/ambulance.prefab";
    private const string RealSofaModel =
        "Assets/FinalApproach/Story/External/PolyHaven/Models/sofa_02/sofa_02_1k.fbx";
    private const string RealDiningTableModel =
        "Assets/FinalApproach/Story/External/PolyHaven/Models/dining_table/dining_table_1k.fbx";
    private const string RealCabinetModel =
        "Assets/FinalApproach/Story/External/PolyHaven/Models/modern_wooden_cabinet/modern_wooden_cabinet_1k.fbx";
    private const string RealPictureFrameModel =
        "Assets/FinalApproach/Story/External/PolyHaven/Models/standing_picture_frame_01/standing_picture_frame_01_1k.fbx";

    private static readonly Dictionary<string, DialogueData> dialogues =
        new Dictionary<string, DialogueData>();

    [MenuItem("Story/Build Story Content")]
    public static void BuildAll()
    {
        dialogues.Clear();

        EnsureFolders();
        CreateDialogueAssets();
        GameObject choiceButtonPrefab = CreateChoiceButtonPrefab();

        BuildMainMenuScene();
        BuildHomeScene(choiceButtonPrefab);
        BuildHospitalDreamScene(choiceButtonPrefab);
        AddStoryToPreparationScene(choiceButtonPrefab);
        AddStoryToStadiumScene();
        UpdateBuildSettings();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[StoryBuilder] DONE. Open StoryMainMenu and press Play. " +
            "In AthletePreparation, drag the STORY Coach and Mom's Note into " +
            "good positions if needed.");
    }

    private static void EnsureFolders()
    {
        StoryBuildHelpers.EnsureFolder("Assets/FinalApproach", "Dialogue");
        StoryBuildHelpers.EnsureFolder("Assets/FinalApproach/Scenes", "Story");
        StoryBuildHelpers.EnsureFolder("Assets/FinalApproach/Prefabs", "Story");
    }

    // ==================================================
    // DIALOGUE ASSETS
    // ==================================================

    private static DialogueData D(string key, string flagWhenFinished,
        params string[] speakerTextPairs)
    {
        DialogueData data = ScriptableObject.CreateInstance<DialogueData>();
        data.flagToSetWhenFinished = flagWhenFinished;

        var lines = new List<DialogueData.DialogueLine>();
        for (int i = 0; i + 1 < speakerTextPairs.Length; i += 2)
        {
            lines.Add(new DialogueData.DialogueLine
            {
                speaker = speakerTextPairs[i],
                text = speakerTextPairs[i + 1]
            });
        }
        data.lines = lines.ToArray();

        AssetDatabase.CreateAsset(data, DialogueFolder + "/" + key + ".asset");
        dialogues[key] = data;
        return data;
    }

    private static void CreateDialogueAssets()
    {
        // ---------- Level 1: Home ----------

        D("D_Mom_Morning", "talkedToMom",
            "Mom", "You are up early, champion. Nervous?",
            "Adam", "A little. It is the qualifier, Mom.",
            "Mom", "Eat first. A full stomach throws further than an empty one.",
            "Mom", "I have never missed one of your tournaments. Not when you were seven. Not today.",
            "Adam", "I know. Front row. Loudest voice in the crowd.",
            "Mom", "Pack your bag: your spikes, your bottle. And take the photo, the one from your first medal.",
            "Adam", "The photo? Why?",
            "Mom", "So when you stand on that runway, you remember who taught you to never give up. Go. My champion.");

        D("D_Mom_Morning_After", "",
            "Mom", "Go on, habibi. Pack your bag. I will be watching, I promise.");

        D("D_Coach_Call", "coachCalled",
            "Coach Hany", "Adam! Bus leaves at six. Are you ready?",
            "Adam", "Ready, Coach.",
            "Coach Hany", "Is your mother coming? She scares the other athletes more than you do.",
            "Adam", "She would not miss it.",
            "Coach Hany", "Good. Qualifier today, the final on Sunday. One throw at a time, boy.");

        // ---------- Level 2: Hospital and the dream ----------

        D("D_Doctor", "metDoctor",
            "Dr. Layla", "You are her son. She collapsed this morning. Her heart has been weak for a long time.",
            "Adam", "She never said anything.",
            "Dr. Layla", "She asked us not to. She said her boy has a final to win.",
            "Dr. Layla", "She is awake now. Room 2, at the end of the corridor. Keep her calm, and keep it short.");

        DialogueData farewellStayed = D("D_Mom_Farewell_Stayed", "momSaidGoodbye",
            "Mom", "Stubborn. Like your father.",
            "Mom", "Stay then, habibi. Hold my hand. Tell me about your run-up.",
            "Adam", "Seven steps. Rhythm. You always said I run like the wind owes me.",
            "Mom", "And it does. My champion. My whole heart.");

        DialogueData farewellWent = D("D_Mom_Farewell_Went", "momSaidGoodbye",
            "Mom", "That is my boy.",
            "Mom", "Train hard. Eat. Sleep. And when you stand on that runway, do not be sad. Be tall.",
            "Adam", "I promise, Mom. Gold. You will see.",
            "Mom", "I always see you, habibi. Always.");

        DialogueData bedside = D("D_Mom_Bedside", "",
            "Adam", "Mom! Why did you never tell me?",
            "Mom", "Because you would have done exactly what you are doing now. Panicking.",
            "Adam", "The final is Sunday. I am staying here.",
            "Mom", "Listen to me. I have watched every throw you ever made. I will watch this one too, from wherever I am.",
            "Mom", "So tell me. What will you do?");

        bedside.choices = new[]
        {
            new DialogueData.DialogueChoice
            {
                choiceText = "I will stay with you. The final can wait.",
                nextDialogue = farewellStayed,
                flagToSet = "stayedWithMom",
                objectiveOnChoose = "Stay with her"
            },
            new DialogueData.DialogueChoice
            {
                choiceText = "I will win it. For you.",
                nextDialogue = farewellWent,
                flagToSet = "wentToTraining",
                objectiveOnChoose = "Rest before the final"
            }
        };
        EditorUtility.SetDirty(bedside);

        D("D_Mom_Dream", "dreamMet",
            "Mom", "You kept your promise. Look at you. Shoulders like your grandfather.",
            "Adam", "Mom? Is this a dream?",
            "Mom", "A good one. You needed rest before the final.",
            "Mom", "Remember: seven steps. Trust the rhythm. And when you release, let it go like you are letting go of every doubt.",
            "Adam", "I miss you already.",
            "Mom", "I am in the front row of every throw. Always. Now wake up, champion. Sunday is waiting.");

        D("D_Mom_Dream_Stayed", "dreamMet",
            "Mom", "You stayed with me until the end. Do you know what that means to a mother?",
            "Adam", "Mom? Is this a dream?",
            "Mom", "The best kind. You gave me your days. Now give the final your best.",
            "Mom", "Seven steps. Trust the rhythm. Let it fly.",
            "Adam", "I do not want to wake up.",
            "Mom", "You must. I have the best seat in the stadium now: everywhere. Wake up, my champion.");

        // ---------- Level 3: Preparation ----------

        D("D_Coach_Stadium", "metCoach",
            "Coach Hany", "There he is. I heard about your mother, son. I am sorry.",
            "Adam", "Thanks, Coach.",
            "Coach Hany", "She would want you on that runway. Take your time in here. When you are ready, go get it.");

        // ---------- Journal samples live on pickups, not here ----------

        AssetDatabase.SaveAssets();
    }

    private static GameObject CreateChoiceButtonPrefab()
    {
        GameObject temp = new GameObject("ChoiceButton");
        Image image = temp.AddComponent<Image>();
        image.color = new Color(0.16f, 0.3f, 0.45f, 0.95f);
        temp.AddComponent<Button>();

        RectTransform rect = temp.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(700, 64);

        StoryBuildHelpers.MakeText("Label", temp.transform, "Choice",
            26, TextAlignmentOptions.Center, Color.white);

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(
            temp, PrefabFolder + "/ChoiceButton.prefab");
        Object.DestroyImmediate(temp);
        return prefab;
    }

    // ==================================================
    // SHARED STORY UI
    // ==================================================

    private class StoryUIRefs
    {
        public StoryBootstrapper bootstrapper;
        public DialogueManager dialogueManager;
        public ObjectiveManager objectiveManager;
        public JournalUI journal;
        public TMP_Text promptText;
        public GameObject promptObject;
    }

    private static StoryUIRefs BuildStoryCanvas(Transform parent,
        GameObject choiceButtonPrefab, string startingObjective)
    {
        var refs = new StoryUIRefs();

        GameObject storyRoot = new GameObject("STORY Canvas");
        storyRoot.transform.SetParent(parent, false);

        StoryBuildHelpers.MakeCanvas("StoryCanvas", storyRoot.transform);
        Transform canvas = storyRoot.transform.Find("StoryCanvas");

        refs.bootstrapper =
            storyRoot.AddComponent<StoryBootstrapper>();
        refs.dialogueManager =
            storyRoot.AddComponent<DialogueManager>();
        refs.objectiveManager =
            storyRoot.AddComponent<ObjectiveManager>();
        refs.journal = storyRoot.AddComponent<JournalUI>();

        // Objective line, top left.
        TMP_Text objective = StoryBuildHelpers.MakeText("ObjectiveText",
            canvas, "OBJECTIVE:  " + startingObjective, 26,
            TextAlignmentOptions.TopLeft, Color.white,
            new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(30, -70), new Vector2(1200, -20));
        refs.objectiveManager.objectiveText = objective;
        refs.objectiveManager.startingObjective = startingObjective;

        // Shared interaction prompt, bottom centre.
        TMP_Text prompt = StoryBuildHelpers.MakeText("PromptText",
            canvas, "", 28, TextAlignmentOptions.Center,
            new Color(1f, 0.9f, 0.4f),
            new Vector2(0.5f, 0), new Vector2(0.5f, 0),
            new Vector2(-400, 300), new Vector2(400, 350));
        refs.promptText = prompt;
        refs.promptObject = prompt.gameObject;
        refs.promptObject.SetActive(false);

        // Note line, top centre (pickups, locked doors, memories).
        TMP_Text note = StoryBuildHelpers.MakeText("NoteText",
            canvas, "", 26, TextAlignmentOptions.Center,
            new Color(0.85f, 0.95f, 1f),
            new Vector2(0.5f, 1), new Vector2(0.5f, 1),
            new Vector2(-600, -160), new Vector2(600, -100));
        refs.bootstrapper.noteText = note;
        note.gameObject.SetActive(false);

        // Dialogue panel, bottom.
        RectTransform dialoguePanel = StoryBuildHelpers.MakePanel(
            "DialoguePanel", canvas, new Color(0.05f, 0.05f, 0.08f, 0.92f),
            new Vector2(0, 0), new Vector2(1, 0),
            new Vector2(60, 30), new Vector2(-60, 260));

        TMP_Text speaker = StoryBuildHelpers.MakeText("SpeakerName",
            dialoguePanel, "Mom", 30, TextAlignmentOptions.TopLeft,
            new Color(1f, 0.85f, 0.4f),
            new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(30, -50), new Vector2(700, -10));

        StoryBuildHelpers.MakeText("Body", dialoguePanel, "...", 28,
            TextAlignmentOptions.TopLeft, Color.white,
            new Vector2(0, 0), new Vector2(1, 1),
            new Vector2(30, 20), new Vector2(-260, -60));

        Button nextButton = StoryBuildHelpers.MakeButton("NextButton",
            dialoguePanel, "Next [E]", new Color(0.16f, 0.3f, 0.45f, 1f),
            Vector2.zero, new Vector2(190, 56));
        RectTransform nextRect =
            nextButton.GetComponent<RectTransform>();
        nextRect.anchorMin = nextRect.anchorMax = new Vector2(1, 0);
        nextRect.anchoredPosition = new Vector2(-120, 60);

        GameObject choiceContainer = new GameObject("ChoiceContainer");
        choiceContainer.transform.SetParent(dialoguePanel, false);
        RectTransform choiceRect =
            choiceContainer.AddComponent<RectTransform>();
        choiceRect.anchorMin = new Vector2(1, 0);
        choiceRect.anchorMax = new Vector2(1, 0);
        choiceRect.pivot = new Vector2(1, 0);
        choiceRect.anchoredPosition = new Vector2(-20, 130);
        choiceRect.sizeDelta = new Vector2(720, 130);
        VerticalLayoutGroup layout =
            choiceContainer.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 10;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        refs.dialogueManager.dialoguePanel = dialoguePanel.gameObject;
        refs.dialogueManager.speakerNameText = speaker;
        refs.dialogueManager.bodyText =
            dialoguePanel.Find("Body").GetComponent<TMP_Text>();
        refs.dialogueManager.nextButton = nextButton;
        refs.dialogueManager.choiceButtonPrefab = choiceButtonPrefab;
        refs.dialogueManager.choiceContainer = choiceContainer.transform;
        dialoguePanel.gameObject.SetActive(false);

        UnityEventTools.AddPersistentListener(
            nextButton.onClick, refs.dialogueManager.Advance);

        // Journal panel (Tab).
        RectTransform journalPanel = StoryBuildHelpers.MakePanel(
            "JournalPanel", canvas, new Color(0.05f, 0.05f, 0.08f, 0.94f));
        StoryBuildHelpers.MakeText("JournalTitle", journalPanel,
            "JOURNAL   [Tab to close]", 32,
            TextAlignmentOptions.TopLeft, new Color(1f, 0.85f, 0.4f),
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(60, -70), new Vector2(-60, -10));
        TMP_Text entries = StoryBuildHelpers.MakeText("JournalEntries",
            journalPanel, "Nothing yet.", 26,
            TextAlignmentOptions.TopLeft, Color.white,
            new Vector2(0, 0), new Vector2(1, 1),
            new Vector2(60, 40), new Vector2(-60, -120));
        refs.journal.journalPanel = journalPanel.gameObject;
        refs.journal.entriesText = entries;
        journalPanel.gameObject.SetActive(false);

        // Hint line, bottom right.
        StoryBuildHelpers.MakeText("HintText", canvas,
            "WASD move   E talk / continue   Tab journal", 20,
            TextAlignmentOptions.BottomRight, new Color(1, 1, 1, 0.5f),
            new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-700, 8), new Vector2(-16, 36));

        StoryBuildHelpers.EnsureEventSystem();
        return refs;
    }

    private static LoadingScreenManager BuildLoadingCanvas(Transform parent)
    {
        GameObject loadingRoot = new GameObject("STORY Loading");
        loadingRoot.transform.SetParent(parent, false);

        LoadingScreenManager manager =
            loadingRoot.AddComponent<LoadingScreenManager>();

        StoryBuildHelpers.MakeCanvas("LoadingCanvas",
            loadingRoot.transform);
        Transform canvas = loadingRoot.transform.Find("LoadingCanvas");
        canvas.GetComponent<Canvas>().sortingOrder = 50;

        RectTransform panel = StoryBuildHelpers.MakePanel("LoadingPanel",
            canvas, new Color(0.02f, 0.02f, 0.04f, 1f));

        TMP_Text recap = StoryBuildHelpers.MakeText("Recap", panel,
            "...", 34, TextAlignmentOptions.Center, Color.white,
            new Vector2(0.15f, 0.45f), new Vector2(0.85f, 0.85f),
            Vector2.zero, Vector2.zero);

        GameObject barBack = StoryBuildHelpers.MakePanel("ProgressBack",
            panel, new Color(1, 1, 1, 0.15f),
            new Vector2(0.3f, 0.38f), new Vector2(0.7f, 0.42f),
            Vector2.zero, Vector2.zero).gameObject;

        Slider slider = barBack.AddComponent<Slider>();
        GameObject fill = StoryBuildHelpers.MakePanel("Fill",
            barBack.transform, new Color(1f, 0.85f, 0.4f, 1f)).gameObject;
        slider.fillRect = fill.GetComponent<RectTransform>();
        slider.minValue = 0;
        slider.maxValue = 1;
        slider.interactable = false;

        manager.loadingPanel = panel.gameObject;
        manager.recapText = recap;
        manager.progressBar = slider;
        panel.gameObject.SetActive(false);
        return manager;
    }

    private static void AddStoryState(Transform parent)
    {
        GameObject state = new GameObject("STORY State");
        state.transform.SetParent(parent, false);
        state.AddComponent<StoryStateManager>();
    }

    private static void AddBasicLighting(Transform parent, Color ambient,
        float directionalIntensity)
    {
        GameObject sun = new GameObject("Sun");
        sun.transform.SetParent(parent, false);
        sun.transform.eulerAngles = new Vector3(50, -30, 0);
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = directionalIntensity;
        RenderSettings.ambientLight = ambient;
    }

    // ==================================================
    // SCENE 0: MAIN MENU
    // ==================================================

    private static void BuildMainMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject root = new GameObject("STORY MainMenu");
        StoryMenuController menu =
            root.AddComponent<StoryMenuController>();

        StoryBuildHelpers.MakeCanvas("MenuCanvas", root.transform);
        Transform canvas = root.transform.Find("MenuCanvas");

        // Menu panel
        RectTransform menuPanel = StoryBuildHelpers.MakePanel("MenuPanel",
            canvas, new Color(0.03f, 0.03f, 0.06f, 1f));
        StoryBuildHelpers.MakeText("Title", menuPanel,
            "FINAL APPROACH", 90, TextAlignmentOptions.Center,
            Color.white, new Vector2(0, 0.62f), new Vector2(1, 0.85f),
            Vector2.zero, Vector2.zero);
        StoryBuildHelpers.MakeText("Subtitle", menuPanel,
            "For Mom", 40, TextAlignmentOptions.Center,
            new Color(1f, 0.85f, 0.4f),
            new Vector2(0, 0.55f), new Vector2(1, 0.64f),
            Vector2.zero, Vector2.zero);

        Button startButton = StoryBuildHelpers.MakeButton("StartButton",
            menuPanel, "START", new Color(0.16f, 0.3f, 0.45f, 1f),
            new Vector2(0, 40), new Vector2(320, 80));
        Button quitButton = StoryBuildHelpers.MakeButton("QuitButton",
            menuPanel, "QUIT", new Color(0.3f, 0.3f, 0.35f, 1f),
            new Vector2(0, -70), new Vector2(320, 80));

        UnityEventTools.AddPersistentListener(
            startButton.onClick, menu.StartGame);
        UnityEventTools.AddPersistentListener(
            quitButton.onClick, menu.QuitGame);

        // Intro story card (the opening narrative)
        RectTransform introPanel = StoryBuildHelpers.MakePanel("IntroPanel",
            canvas, new Color(0.03f, 0.03f, 0.06f, 1f));
        StoryBuildHelpers.MakeText("IntroText", introPanel,
            "Adam Samir threw his first javelin when he was seven.\n\n" +
            "His mother was there. Every tournament since, the same:\n" +
            "front row, loudest voice in the crowd.\n\n" +
            "Today is the national qualifier.\n" +
            "This week will change everything.",
            36, TextAlignmentOptions.Center, Color.white,
            new Vector2(0.12f, 0.35f), new Vector2(0.88f, 0.9f),
            Vector2.zero, Vector2.zero);
        Button continueButton = StoryBuildHelpers.MakeButton(
            "ContinueButton", introPanel, "CONTINUE",
            new Color(0.16f, 0.3f, 0.45f, 1f),
            new Vector2(0, -330), new Vector2(320, 80));
        UnityEventTools.AddPersistentListener(
            continueButton.onClick, menu.BeginFirstLevel);
        introPanel.gameObject.SetActive(false);

        // Pause panel (used in every scene via Esc)
        RectTransform pausePanel = StoryBuildHelpers.MakePanel("PausePanel",
            canvas, new Color(0.03f, 0.03f, 0.06f, 0.95f));
        StoryBuildHelpers.MakeText("PauseTitle", pausePanel, "PAUSED",
            60, TextAlignmentOptions.Center, Color.white,
            new Vector2(0, 0.6f), new Vector2(1, 0.8f),
            Vector2.zero, Vector2.zero);
        Button resumeButton = StoryBuildHelpers.MakeButton("ResumeButton",
            pausePanel, "RESUME", new Color(0.16f, 0.3f, 0.45f, 1f),
            new Vector2(0, 30), new Vector2(320, 80));
        Button restartButton = StoryBuildHelpers.MakeButton("RestartButton",
            pausePanel, "RESTART", new Color(0.3f, 0.3f, 0.35f, 1f),
            new Vector2(0, -80), new Vector2(320, 80));
        UnityEventTools.AddPersistentListener(
            resumeButton.onClick, menu.Resume);
        UnityEventTools.AddPersistentListener(
            restartButton.onClick, menu.Restart);
        pausePanel.gameObject.SetActive(false);

        menu.menuPanel = menuPanel.gameObject;
        menu.introPanel = introPanel.gameObject;
        menu.pausePanel = pausePanel.gameObject;
        menu.firstLevelScene = "StoryLevel1_Home";

        // Menu scene also needs a camera.
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();

        AddStoryState(root.transform);
        BuildLoadingCanvas(root.transform);
        StoryBuildHelpers.EnsureEventSystem();

        EditorSceneManager.SaveScene(scene,
            StorySceneFolder + "/StoryMainMenu.unity");
    }

    // ==================================================
    // SCENE 1: HOME
    // ==================================================

    private static void BuildHomeScene(GameObject choiceButtonPrefab)
    {
        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject root = new GameObject("STORY Level1 Home");

        Material wallMat = StoryBuildHelpers.MakeMaterial(
            "M_StoryWall", new Color(0.85f, 0.78f, 0.68f));
        Material floorMat = StoryBuildHelpers.MakeMaterial(
            "M_StoryFloor", new Color(0.45f, 0.33f, 0.22f));
        Material sofaMat = StoryBuildHelpers.MakeMaterial(
            "M_StorySofa", new Color(0.45f, 0.15f, 0.15f));
        Material woodMat = StoryBuildHelpers.MakeMaterial(
            "M_StoryWood", new Color(0.35f, 0.24f, 0.14f));
        Material goldMat = StoryBuildHelpers.MakeMaterial(
            "M_StoryGold", new Color(0.9f, 0.75f, 0.25f), 0.6f, true);
        Material whiteMat = StoryBuildHelpers.MakeMaterial(
            "M_StoryWhite", new Color(0.92f, 0.92f, 0.9f));
        Material blueMat = StoryBuildHelpers.MakeMaterial(
            "M_StoryBlue", new Color(0.2f, 0.3f, 0.55f));

        // Room 16 x 12, walls 3 high.
        GameObject room = new GameObject("Home");
        room.transform.SetParent(root.transform, false);
        StoryBuildHelpers.MakeBox("Floor", room.transform,
            new Vector3(0, -0.1f, 0), new Vector3(16, 0.2f, 12), floorMat);
        StoryBuildHelpers.MakeBox("Ceiling", room.transform,
            new Vector3(0, 3.1f, 0), new Vector3(16, 0.2f, 12), whiteMat);
        StoryBuildHelpers.MakeRoomWalls("Home", room.transform,
            16, 12, 3, 0.3f, wallMat);

        // Warm interior light.
        StoryBuildHelpers.MakePointLight("WarmLight", room.transform,
            new Vector3(0, 2.7f, 0), new Color(1f, 0.9f, 0.75f), 1.6f, 18);

        // Prefer the imported PBR furniture; retain primitive fallbacks so the
        // scene remains buildable if an optional art folder is removed.
        GameObject realSofa = StoryBuildHelpers.LoadFittedModel(RealSofaModel,
            room.transform, "Sofa", new Vector3(-5, 0, -3.2f),
            new Vector3(3.2f, 1.25f, 1.5f), new Vector3(0, 180, 0));
        if (realSofa == null)
        {
            StoryBuildHelpers.MakeBox("SofaBase", room.transform,
                new Vector3(-5, 0.3f, -3), new Vector3(3, 0.6f, 1.2f), sofaMat);
            StoryBuildHelpers.MakeBox("SofaBack", room.transform,
                new Vector3(-5, 0.9f, -3.5f), new Vector3(3, 1.2f, 0.3f), sofaMat);
            StoryBuildHelpers.MakeBox("SofaArmL", room.transform,
                new Vector3(-6.4f, 0.7f, -3), new Vector3(0.3f, 0.8f, 1.2f), sofaMat);
            StoryBuildHelpers.MakeBox("SofaArmR", room.transform,
                new Vector3(-3.6f, 0.7f, -3), new Vector3(0.3f, 0.8f, 1.2f), sofaMat);
        }

        GameObject mom = StoryBuildHelpers.LoadModel(SittingPersonModel,
            room.transform, new Vector3(-5, 0.6f, -2.9f),
            new Vector3(0, 180, 0), Vector3.one);
        if (mom == null)
        {
            mom = StoryBuildHelpers.MakeBox("Mom", room.transform,
                new Vector3(-5, 0.9f, -2.9f),
                new Vector3(0.6f, 1.2f, 0.4f), sofaMat);
        }
        mom.name = "Mom";
        StoryNPC momNpc = mom.AddComponent<StoryNPC>();
        momNpc.npcName = "Mom";
        momNpc.defaultDialogue = dialogues["D_Mom_Morning"];
        momNpc.alternateDialogue = dialogues["D_Mom_Morning_After"];
        momNpc.conditionFlag = "talkedToMom";

        // Table with the phone (coach call trigger).
        GameObject realTable = StoryBuildHelpers.LoadFittedModel(
            RealDiningTableModel, room.transform, "DiningTable",
            new Vector3(0, 0, -1), new Vector3(2.2f, 0.85f, 1.25f),
            Vector3.zero);
        if (realTable == null)
        {
            StoryBuildHelpers.MakeBox("Table", room.transform,
                new Vector3(0, 0.5f, -1), new Vector3(2, 0.1f, 1), woodMat);
            StoryBuildHelpers.MakeBox("TableLeg", room.transform,
                new Vector3(0, 0.25f, -1), new Vector3(0.15f, 0.5f, 0.15f), woodMat);
        }
        GameObject phone = StoryBuildHelpers.MakeBox("Phone", room.transform,
            new Vector3(0, 0.62f, -1), new Vector3(0.25f, 0.14f, 0.16f),
            blueMat);
        BoxCollider phoneZone = phone.AddComponent<BoxCollider>();
        phoneZone.isTrigger = true;
        phoneZone.size = new Vector3(6, 8, 6);
        StoryTrigger call = phone.AddComponent<StoryTrigger>();
        call.dialogue = dialogues["D_Coach_Call"];
        call.noteOnEnter = "";

        // Bed corner.
        StoryBuildHelpers.MakeBox("BedBase", room.transform,
            new Vector3(-5, 0.3f, 3.5f), new Vector3(2.4f, 0.6f, 4), whiteMat);
        StoryBuildHelpers.MakeBox("Blanket", room.transform,
            new Vector3(-5, 0.65f, 4.2f), new Vector3(2.4f, 0.15f, 2.4f), blueMat);

        // Kitchen counter.
        GameObject realCabinet = StoryBuildHelpers.LoadFittedModel(
            RealCabinetModel, room.transform, "KitchenCabinet",
            new Vector3(5, 0, 3.5f), new Vector3(3f, 1.05f, 1.1f),
            new Vector3(0, 180, 0));
        if (realCabinet == null)
            StoryBuildHelpers.MakeBox("Counter", room.transform,
                new Vector3(5, 0.5f, 3.5f), new Vector3(3, 1, 1), whiteMat);

        // Shelf with trophies and framed photos.
        StoryBuildHelpers.MakeBox("Shelf", room.transform,
            new Vector3(6.5f, 1.4f, -3), new Vector3(0.4f, 0.08f, 3), woodMat);
        for (int i = 0; i < 3; i++)
        {
            StoryBuildHelpers.MakeCylinder("Trophy" + (i + 1),
                room.transform,
                new Vector3(6.5f, 1.65f, -4 + i),
                new Vector3(0.25f, 0.2f, 0.25f), goldMat);
        }
        StoryBuildHelpers.MakeQuad("WallPhoto1", room.transform,
            new Vector3(7.8f, 1.8f, -3), new Vector3(0.8f, 0.6f, 1),
            new Vector3(0, -90, 0), whiteMat);
        StoryBuildHelpers.MakeQuad("WallPhoto2", room.transform,
            new Vector3(7.8f, 1.8f, -4.2f), new Vector3(0.8f, 0.6f, 1),
            new Vector3(0, -90, 0), whiteMat);
        StoryBuildHelpers.LoadFittedModel(RealPictureFrameModel,
            room.transform, "FamilyPhotoFrame", new Vector3(6.25f, 1.44f, -3.8f),
            new Vector3(0.65f, 0.6f, 0.18f), new Vector3(0, -90, 0), false);

        // Calendar by the door: the final, circled.
        StoryBuildHelpers.MakeQuad("Calendar", room.transform,
            new Vector3(2, 1.7f, 5.8f), new Vector3(0.9f, 0.9f, 1),
            new Vector3(0, 180, 0), goldMat);

        // The three bag pickups.
        MakePickup(room.transform, "Photo",
            new Vector3(6.5f, 1.2f, -2.6f),
            new Vector3(0.5f, 0.4f, 0.05f), whiteMat,
            "The Photo",
            "A photo from your first medal. Mom is mid-cheer, half out of her seat. She has carried this in her wallet for years.",
            "Photo packed. Her loudest-cheer face goes with you.");

        MakePickup(room.transform, "Spikes",
            new Vector3(-4.4f, 0.5f, 5),
            new Vector3(0.4f, 0.15f, 0.6f), goldMat,
            "Your Spikes",
            "Your throwing spikes. Mom polished them after every training session, even the ones you lost.",
            "Spikes packed.");

        MakePickup(room.transform, "Bottle",
            new Vector3(5, 1.3f, 3.5f),
            new Vector3(0.15f, 0.35f, 0.15f), blueMat,
            "Water Bottle",
            "The bottle Mom fills every morning. Today it was already full, waiting by the door of the kitchen.",
            "Bottle packed.");

        // Front door: the gate to Level 2.
        GameObject door = StoryBuildHelpers.MakeBox("FrontDoor",
            room.transform, new Vector3(2, 1.5f, 5.85f),
            new Vector3(1.6f, 3, 0.15f), woodMat);
        StorySceneGate gate = door.AddComponent<StorySceneGate>();
        gate.requiredFlag = "bagPacked";
        gate.flagSetOnPass = "act1Complete";
        gate.nextSceneName = "StoryLevel2_HospitalDream";
        gate.loadingRecap =
            "Two days later, Mom collapses at home. " +
            "The qualifier happens without you.";
        gate.lockedMessage =
            "Not yet. Talk to Mom, then pack your bag: " +
            "spikes, bottle, and the photo.";
        gate.promptLabel = "[E] Leave for the hospital";
        gate.interactionDistance = 3f;

        // Player.
        StoryBuildHelpers.MakePlayer(new Vector3(0, 1, -4.5f), 0);

        // Story UI + systems.
        StoryUIRefs ui = BuildStoryCanvas(root.transform,
            choiceButtonPrefab, "Talk to Mom");
        momNpc.promptObject = ui.promptObject;
        momNpc.promptText = ui.promptText;
        gate.promptObject = ui.promptObject;
        gate.promptText = ui.promptText;

        // Objectives for this scene.
        ui.objectiveManager.steps = new[]
        {
            Step("talkedToMom", "Pack your bag: spikes, bottle, photo"),
            Step("bagPacked", "Leave for the hospital"),
        };

        AddStoryState(root.transform);
        BuildLoadingCanvas(root.transform);
        AddBasicLighting(root.transform, new Color(0.5f, 0.45f, 0.4f), 0.6f);

        EditorSceneManager.SaveScene(scene,
            StorySceneFolder + "/StoryLevel1_Home.unity");
    }

    private static ObjectiveManager.ObjectiveStep Step(
        string flag, string objective)
    {
        return new ObjectiveManager.ObjectiveStep
        { flag = flag, objective = objective };
    }

    private static void MakePickup(Transform parent, string name,
        Vector3 position, Vector3 size, Material material,
        string itemName, string journal, string note)
    {
        GameObject item = StoryBuildHelpers.MakeBox(name, parent,
            position, size, material);
        BoxCollider trigger = item.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(2.2f, 3f, 2.2f);

        StoryItemPickup pickup = item.AddComponent<StoryItemPickup>();
        pickup.itemName = itemName;
        pickup.journalEntry = journal;
        pickup.pickupNote = note;
        pickup.counterToIncrement = "bagItems";
        pickup.counterTargetValue = 3;
        pickup.counterTargetFlag = "bagPacked";
    }

    // ==================================================
    // SCENE 2: HOSPITAL + DREAM
    // ==================================================

    private static void BuildHospitalDreamScene(
        GameObject choiceButtonPrefab)
    {
        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject root = new GameObject("STORY Level2 HospitalDream");

        Material wallMat = StoryBuildHelpers.MakeMaterial(
            "M_StoryHospitalWall", new Color(0.82f, 0.88f, 0.85f));
        Material floorMat = StoryBuildHelpers.MakeMaterial(
            "M_StoryHospitalFloor", new Color(0.6f, 0.68f, 0.65f));
        Material whiteMat = StoryBuildHelpers.MakeMaterial(
            "M_StoryWhite", new Color(0.92f, 0.92f, 0.9f));
        Material blueMat = StoryBuildHelpers.MakeMaterial(
            "M_StoryBlue", new Color(0.2f, 0.3f, 0.55f));
        Material redMat = StoryBuildHelpers.MakeMaterial(
            "M_StoryRed", new Color(0.6f, 0.15f, 0.15f));
        Material doctorMat = StoryBuildHelpers.MakeMaterial(
            "M_StoryDoctor", new Color(0.95f, 0.95f, 0.95f));
        Material monitorMat = StoryBuildHelpers.MakeMaterial(
            "M_StoryMonitor", new Color(0.2f, 0.9f, 0.4f), 0.4f, true);
        Material dreamMat = StoryBuildHelpers.MakeMaterial(
            "M_StoryDream", new Color(0.9f, 0.95f, 1f), 0.5f, true);
        Material goldMat = StoryBuildHelpers.MakeMaterial(
            "M_StoryGold", new Color(0.9f, 0.75f, 0.25f), 0.6f, true);

        // ---------- HOSPITAL (active at scene start) ----------

        GameObject hospital = new GameObject("HospitalRoot");
        hospital.transform.SetParent(root.transform, false);

        // Corridor: 24 x 6, open at the west end (main entrance).
        StoryBuildHelpers.MakeBox("CorridorFloor", hospital.transform,
            new Vector3(0, -0.1f, 0), new Vector3(24, 0.2f, 6), floorMat);
        StoryBuildHelpers.MakeBox("CorridorWallN", hospital.transform,
            new Vector3(0, 1.5f, 3), new Vector3(24, 3, 0.3f), wallMat);
        StoryBuildHelpers.MakeBox("CorridorWallS", hospital.transform,
            new Vector3(0, 1.5f, -3), new Vector3(24, 3, 0.3f), wallMat);
        StoryBuildHelpers.MakeBox("CorridorCeiling", hospital.transform,
            new Vector3(0, 3.05f, 0), new Vector3(24, 0.2f, 6), whiteMat);

        // Ambulance outside the entrance: how she got here.
        StoryBuildHelpers.LoadModel(AmbulancePrefab, hospital.transform,
            new Vector3(-15, 0, 1.5f), new Vector3(0, 90, 0), Vector3.one);

        // Reception desk and the doctor.
        StoryBuildHelpers.MakeBox("Reception", hospital.transform,
            new Vector3(-8, 0.55f, -1.5f), new Vector3(3, 1.1f, 1), whiteMat);

        GameObject doctor = StoryBuildHelpers.MakeBox("DrLayla",
            hospital.transform, new Vector3(-8, 0.9f, -2.2f),
            new Vector3(0.6f, 1.8f, 0.4f), doctorMat);
        StoryNPC doctorNpc = doctor.AddComponent<StoryNPC>();
        doctorNpc.npcName = "Dr. Layla";
        doctorNpc.defaultDialogue = dialogues["D_Doctor"];

        // Waiting chairs.
        for (int i = 0; i < 3; i++)
        {
            StoryBuildHelpers.MakeBox("Chair" + i, hospital.transform,
                new Vector3(-2 + i * 1.2f, 0.3f, 2.4f),
                new Vector3(0.6f, 0.6f, 0.6f), blueMat);
        }

        // Wheelchair: quiet environmental storytelling.
        StoryBuildHelpers.MakeBox("WheelchairSeat", hospital.transform,
            new Vector3(4, 0.5f, 2), new Vector3(0.6f, 0.1f, 0.6f), redMat);
        StoryBuildHelpers.MakeBox("WheelchairBack", hospital.transform,
            new Vector3(4, 0.9f, 2.3f), new Vector3(0.6f, 0.8f, 0.1f), redMat);
        StoryBuildHelpers.MakeCylinder("WheelL", hospital.transform,
            new Vector3(3.7f, 0.3f, 2), new Vector3(0.6f, 0.05f, 0.6f),
            whiteMat).transform.eulerAngles = new Vector3(0, 0, 90);
        StoryBuildHelpers.MakeCylinder("WheelR", hospital.transform,
            new Vector3(4.3f, 0.3f, 2), new Vector3(0.6f, 0.05f, 0.6f),
            whiteMat).transform.eulerAngles = new Vector3(0, 0, 90);

        // Notice boards along the corridor.
        StoryBuildHelpers.MakeQuad("Notice1", hospital.transform,
            new Vector3(-4, 1.7f, 2.8f), new Vector3(1, 0.7f, 1),
            new Vector3(0, 180, 0), whiteMat);
        StoryBuildHelpers.MakeQuad("Notice2", hospital.transform,
            new Vector3(2, 1.7f, -2.8f), new Vector3(1, 0.7f, 1),
            Vector3.zero, whiteMat);

        // Mom's room at the east end: floor 10 x 10 with a doorway.
        StoryBuildHelpers.MakeBox("RoomFloor", hospital.transform,
            new Vector3(17, -0.1f, 0), new Vector3(10, 0.2f, 10), floorMat);
        // Corridor east wall, split around the doorway.
        StoryBuildHelpers.MakeBox("RoomWallDoorA", hospital.transform,
            new Vector3(12, 1.5f, 2.75f), new Vector3(0.3f, 3, 4.5f), wallMat);
        StoryBuildHelpers.MakeBox("RoomWallDoorB", hospital.transform,
            new Vector3(12, 1.5f, -2.75f), new Vector3(0.3f, 3, 4.5f), wallMat);
        StoryBuildHelpers.MakeBox("RoomWallN", hospital.transform,
            new Vector3(17, 1.5f, 5), new Vector3(10, 3, 0.3f), wallMat);
        StoryBuildHelpers.MakeBox("RoomWallS", hospital.transform,
            new Vector3(17, 1.5f, -5), new Vector3(10, 3, 0.3f), wallMat);
        StoryBuildHelpers.MakeBox("RoomWallE", hospital.transform,
            new Vector3(22, 1.5f, 0), new Vector3(0.3f, 3, 10), wallMat);
        StoryBuildHelpers.MakeBox("RoomCeiling", hospital.transform,
            new Vector3(17, 3.05f, 0), new Vector3(10, 0.2f, 10), whiteMat);

        // Her bed, blanket, pillow.
        StoryBuildHelpers.MakeBox("BedBase", hospital.transform,
            new Vector3(20, 0.4f, 0), new Vector3(2.2f, 0.5f, 4), whiteMat);
        StoryBuildHelpers.MakeBox("Blanket", hospital.transform,
            new Vector3(20, 0.72f, -0.7f),
            new Vector3(2.2f, 0.14f, 2.4f), blueMat);
        StoryBuildHelpers.MakeBox("Pillow", hospital.transform,
            new Vector3(20, 0.78f, 1.6f),
            new Vector3(1, 0.18f, 0.8f), whiteMat);

        // Mom in the bed, facing the doorway.
        GameObject momBed = StoryBuildHelpers.LoadModel(SittingPersonModel,
            hospital.transform, new Vector3(20, 0.75f, 0.6f),
            new Vector3(0, -90, 0), Vector3.one);
        if (momBed == null)
        {
            momBed = StoryBuildHelpers.MakeBox("MomInBed",
                hospital.transform, new Vector3(20, 1.3f, 0.6f),
                new Vector3(0.6f, 1.1f, 0.4f), blueMat);
        }
        momBed.name = "MomInBed";
        StoryNPC momNpc = momBed.AddComponent<StoryNPC>();
        momNpc.npcName = "Mom";
        momNpc.defaultDialogue = dialogues["D_Mom_Bedside"];
        momNpc.interactionDistance = 3.5f;

        // Heart monitor, IV stand, flowers: the room tells the story.
        StoryBuildHelpers.MakeBox("MonitorBody", hospital.transform,
            new Vector3(20, 1.2f, 3), new Vector3(0.7f, 0.6f, 0.5f), whiteMat);
        StoryBuildHelpers.MakeQuad("MonitorScreen", hospital.transform,
            new Vector3(19.7f, 1.3f, 3), new Vector3(0.45f, 0.3f, 1),
            new Vector3(0, -90, 0), monitorMat);
        StoryBuildHelpers.MakeCylinder("IVStand", hospital.transform,
            new Vector3(21.5f, 0.9f, -1.5f),
            new Vector3(0.06f, 0.9f, 0.06f), whiteMat);
        StoryBuildHelpers.MakeBox("IVBag", hospital.transform,
            new Vector3(21.5f, 1.8f, -1.5f),
            new Vector3(0.25f, 0.4f, 0.1f), whiteMat);
        StoryBuildHelpers.MakeCylinder("Vase", hospital.transform,
            new Vector3(21.5f, 0.85f, 1.8f),
            new Vector3(0.18f, 0.25f, 0.18f), redMat);

        StoryBuildHelpers.MakePointLight("HospitalLight",
            hospital.transform, new Vector3(17, 2.8f, 0),
            new Color(0.95f, 1f, 0.95f), 1.4f, 14);
        StoryBuildHelpers.MakePointLight("CorridorLight",
            hospital.transform, new Vector3(0, 2.8f, 0),
            new Color(0.95f, 1f, 0.95f), 1.2f, 20);

        // ---------- DREAM (inactive until her farewell) ----------

        GameObject dream = new GameObject("DreamRoot");
        dream.transform.SetParent(root.transform, false);
        dream.transform.localPosition = new Vector3(0, 0, 80);

        // A white platform floating in fog and warm light.
        StoryBuildHelpers.MakeBox("DreamFloor", dream.transform,
            new Vector3(0, -0.1f, 0), new Vector3(16, 0.2f, 16), dreamMat);

        // Bench where Mom waits.
        StoryBuildHelpers.MakeBox("Bench", dream.transform,
            new Vector3(0, 0.35f, 4), new Vector3(2.4f, 0.15f, 0.8f),
            dreamMat);
        StoryBuildHelpers.MakeBox("BenchLegL", dream.transform,
            new Vector3(-1, 0.15f, 4), new Vector3(0.15f, 0.3f, 0.7f),
            dreamMat);
        StoryBuildHelpers.MakeBox("BenchLegR", dream.transform,
            new Vector3(1, 0.15f, 4), new Vector3(0.15f, 0.3f, 0.7f),
            dreamMat);

        GameObject dreamMom = StoryBuildHelpers.LoadModel(
            SittingPersonModel, dream.transform,
            new Vector3(0, 0.45f, 4), new Vector3(0, 180, 0), Vector3.one);
        if (dreamMom == null)
        {
            dreamMom = StoryBuildHelpers.MakeBox("DreamMom",
                dream.transform, new Vector3(0, 1f, 4),
                new Vector3(0.6f, 1.1f, 0.4f), dreamMat);
        }
        dreamMom.name = "DreamMom";
        StoryNPC dreamMomNpc = dreamMom.AddComponent<StoryNPC>();
        dreamMomNpc.npcName = "Mom";
        dreamMomNpc.defaultDialogue = dialogues["D_Mom_Dream"];
        dreamMomNpc.alternateDialogue = dialogues["D_Mom_Dream_Stayed"];
        dreamMomNpc.conditionFlag = "stayedWithMom";
        dreamMomNpc.interactionDistance = 4f;

        // The photo, huge and glowing, hanging in the air.
        StoryBuildHelpers.MakeQuad("DreamPhoto", dream.transform,
            new Vector3(0, 2.4f, 6.5f), new Vector3(3, 2, 1),
            new Vector3(0, 180, 0), goldMat);

        // A ring of small lights, like a stadium seen from above.
        for (int i = 0; i < 6; i++)
        {
            float angle = i * Mathf.PI * 2f / 6f;
            StoryBuildHelpers.MakePointLight("DreamLight" + i,
                dream.transform,
                new Vector3(Mathf.Cos(angle) * 6, 2.5f,
                    Mathf.Sin(angle) * 6),
                new Color(1f, 0.95f, 0.85f), 1.5f, 10);
        }

        // The way out: a glowing door home.
        GameObject wakeDoor = StoryBuildHelpers.MakeBox("WakeDoor",
            dream.transform, new Vector3(0, 1.5f, -6.5f),
            new Vector3(1.8f, 3, 0.3f), dreamMat);
        StorySceneGate wakeGate =
            wakeDoor.AddComponent<StorySceneGate>();
        wakeGate.requiredFlag = "dreamMet";
        wakeGate.flagSetOnPass = "act2Complete";
        wakeGate.nextSceneName = "AthletePreparation";
        wakeGate.loadingRecap =
            "Sunday. The national final. She is watching.";
        wakeGate.lockedMessage = "Not yet. She is waiting on the bench.";
        wakeGate.promptLabel = "[E] Wake up";

        dream.SetActive(false);

        // ---------- Story director: hospital -> dream ----------

        GameObject director = new GameObject("STORY Director");
        director.transform.SetParent(root.transform, false);

        // ---------- Player + UI ----------

        StoryBuildHelpers.MakePlayer(new Vector3(-11, 1, 0), 90);

        StoryUIRefs ui = BuildStoryCanvas(root.transform,
            choiceButtonPrefab, "Find Mom's room");
        doctorNpc.promptObject = ui.promptObject;
        doctorNpc.promptText = ui.promptText;
        momNpc.promptObject = ui.promptObject;
        momNpc.promptText = ui.promptText;
        dreamMomNpc.promptObject = ui.promptObject;
        dreamMomNpc.promptText = ui.promptText;
        wakeGate.promptObject = ui.promptObject;
        wakeGate.promptText = ui.promptText;

        ui.objectiveManager.steps = new[]
        {
            Step("metDoctor", "Sit with Mom. Room 2, end of the corridor"),
            Step("momSaidGoodbye", "Rest now"),
            Step("dreamMet", "Wake up"),
        };

        // Story card shown between the worlds.
        Transform canvas =
            root.transform.Find("STORY Canvas/StoryCanvas");
        RectTransform cardPanel = StoryBuildHelpers.MakePanel(
            "StoryCardPanel", canvas, new Color(0, 0, 0, 1f));
        TMP_Text cardLabel = StoryBuildHelpers.MakeText("StoryCardText",
            cardPanel, "", 40, TextAlignmentOptions.Center, Color.white,
            new Vector2(0.12f, 0.3f), new Vector2(0.88f, 0.7f),
            Vector2.zero, Vector2.zero);
        cardPanel.gameObject.SetActive(false);

        StoryTeleport teleport =
            director.AddComponent<StoryTeleport>();
        teleport.watchFlag = "momSaidGoodbye";
        teleport.storyCardText =
            "That night, Mom passed away in her sleep.\n\n" +
            "The final is on Sunday.";
        teleport.cardSeconds = 6f;
        teleport.storyCardPanel = cardPanel.gameObject;
        teleport.storyCardLabel = cardLabel;
        teleport.rootToDisable = hospital;
        teleport.rootToEnable = dream;
        teleport.changeFog = true;
        teleport.fogColor = new Color(0.9f, 0.93f, 1f);
        teleport.fogDensity = 0.045f;

        // Dream spawn point inside the dream area.
        GameObject dreamSpawn = new GameObject("DreamSpawn");
        dreamSpawn.transform.SetParent(root.transform, false);
        dreamSpawn.transform.localPosition = new Vector3(0, 1, 74);
        dreamSpawn.transform.localEulerAngles = new Vector3(0, 0, 0);
        teleport.destination = dreamSpawn.transform;

        AddStoryState(root.transform);
        BuildLoadingCanvas(root.transform);
        AddBasicLighting(root.transform, new Color(0.45f, 0.5f, 0.48f), 0.5f);

        EditorSceneManager.SaveScene(scene,
            StorySceneFolder + "/StoryLevel2_HospitalDream.unity");
    }

    // ==================================================
    // GENERATED SPRITES (photo + medal, no external art)
    // ==================================================

    private static Sprite MakeSprite(string name, int width, int height,
        System.Func<float, float, Color> shade)
    {
        StoryBuildHelpers.EnsureFolder(
            "Assets/FinalApproach/Textures", "Story");
        string path =
            "Assets/FinalApproach/Textures/Story/" + name + ".png";

        Texture2D texture =
            new Texture2D(width, height, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[width * height];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                pixels[y * width + x] = shade(
                    (float)x / width, (float)y / height);
        texture.SetPixels(pixels);
        texture.Apply();

        System.IO.File.WriteAllBytes(path, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path);

        TextureImporter importer =
            (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    // The photo: a small sunset at the stadium, two figures together.
    private static Color ShadePhoto(float u, float v)
    {
        // Sky: warm gradient, brighter toward the top.
        Color skyTop = new Color(0.99f, 0.80f, 0.52f);
        Color skyLow = new Color(0.90f, 0.55f, 0.38f);
        Color color = Color.Lerp(skyLow, skyTop,
            Mathf.InverseLerp(0.32f, 1f, v));

        // Low sun.
        float sunDist = Vector2.Distance(
            new Vector2(u, v), new Vector2(0.80f, 0.74f));
        if (sunDist < 0.10f)
            color = new Color(1f, 0.88f, 0.5f);

        // Ground.
        if (v < 0.32f)
            color = new Color(0.22f, 0.18f, 0.15f);

        // Two silhouettes side by side: the athlete and his mother.
        if (Silhouette(u, v, 0.22f, 0.62f) ||
            Silhouette(u, v, 0.36f, 0.53f))
            color = new Color(0.13f, 0.11f, 0.10f);

        return color;
    }

    private static bool Silhouette(float u, float v,
        float cx, float height)
    {
        float ground = 0.32f;
        float headY = ground + height * 0.75f;
        float bodyTop = ground + height * 0.62f;

        bool head = Vector2.Distance(
            new Vector2(u, v), new Vector2(cx, headY)) < height * 0.13f;
        float t01 = Mathf.InverseLerp(ground, bodyTop, v);
        float halfW = Mathf.Lerp(height * 0.16f, height * 0.075f, t01);
        bool body = Mathf.Abs(u - cx) < halfW &&
                    v > ground && v < bodyTop;
        return head || body;
    }

    // The medal: a warm gold disc with a soft highlight.
    private static Color ShadeMedal(float u, float v)
    {
        float dist = Vector2.Distance(
            new Vector2(u, v), new Vector2(0.5f, 0.5f));

        if (dist > 0.48f)
            return new Color(0, 0, 0, 0);            // transparent edge

        if (dist > 0.40f)
            return new Color(0.55f, 0.42f, 0.12f);   // rim

        float highlight = Mathf.Clamp01(
            1f - Vector2.Distance(
                new Vector2(u, v), new Vector2(0.38f, 0.63f)) / 0.55f);
        float brightness = 0.8f + 0.45f * highlight;
        return new Color(0.83f * brightness,
            0.68f * brightness, 0.24f * brightness);
    }

    // Re-running the builder replaces its own additions cleanly.
    private static void DestroyStoryRoot(string name)
    {
        GameObject existing = GameObject.Find(name);
        if (existing != null)
            Object.DestroyImmediate(existing);
    }

    private static RectTransform MakeCenteredPanel(string name,
        Transform parent, Color color, Vector2 size,
        Vector2 anchoredPosition)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        Image image = panel.AddComponent<Image>();
        image.color = color;
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPosition;
        return rect;
    }

    // ==================================================
    // LEVEL 3 PART 1: EXISTING PREPARATION SCENE
    // Adds a coach and Mom's note. Existing objects untouched.
    // Positions come from the scene's own StadiumEntrance.
    // ==================================================

    private static void AddStoryToPreparationScene(
        GameObject choiceButtonPrefab)
    {
        Scene scene = EditorSceneManager.OpenScene(
            "Assets/FinalApproach/Scenes/AthletePreparation.unity");

        DestroyStoryRoot("STORY Level3 Prep");

        GameObject root = new GameObject("STORY Level3 Prep");

        Material coachMat = StoryBuildHelpers.MakeMaterial(
            "M_StoryCoach", new Color(0.15f, 0.2f, 0.4f));

        StoryUIRefs ui = BuildStoryCanvas(root.transform,
            choiceButtonPrefab, "Get ready for the final");

        // Anchor everything to the stadium entrance that is already
        // in this scene, so placement is automatic and correct.
        GameObject entrance = GameObject.Find("StadiumEntrance");
        Vector3 anchor = entrance != null
            ? entrance.transform.position
            : Vector3.zero;

        if (entrance == null)
            Debug.LogWarning("[StoryBuilder] StadiumEntrance not found " +
                "in AthletePreparation; placed story objects at origin. " +
                "Drag them into position.");

        GameObject coach = StoryBuildHelpers.MakeBox("CoachHany",
            root.transform, anchor + new Vector3(3f, 0.9f, 0f),
            new Vector3(0.6f, 1.8f, 0.4f), coachMat);
        StoryNPC coachNpc = coach.AddComponent<StoryNPC>();
        coachNpc.npcName = "Coach Hany";
        coachNpc.defaultDialogue = dialogues["D_Coach_Stadium"];
        coachNpc.promptObject = ui.promptObject;
        coachNpc.promptText = ui.promptText;

        // Mom's note, waiting by the door on the way in.
        GameObject note = StoryBuildHelpers.MakeBox("MomsNote",
            root.transform, anchor + new Vector3(-3f, 1.1f, 0f),
            new Vector3(0.3f, 0.02f, 0.4f),
            StoryBuildHelpers.MakeMaterial("M_StoryWhite",
                new Color(0.92f, 0.92f, 0.9f)));
        BoxCollider noteTrigger = note.AddComponent<BoxCollider>();
        noteTrigger.isTrigger = true;
        noteTrigger.size = new Vector3(10, 8, 10);
        StoryItemPickup notePickup =
            note.AddComponent<StoryItemPickup>();
        notePickup.itemName = "Mom's Note";
        notePickup.journalEntry =
            "Found folded by the stadium door: \"My champion. " +
            "Whatever happens today, you already made me the proudest " +
            "mother in the stands. Throw tall. - Mom\"";
        notePickup.pickupNote =
            "Mom's note is in your journal. [Tab]";
        notePickup.flagToSet = "foundMomsNote";

        ui.objectiveManager.steps = new[]
        {
            Step("metCoach", "Enter the stadium when you are ready"),
        };

        // Pause the prep countdown and run input during dialogue.
        root.AddComponent<StoryPrepGuard>();

        AddStoryState(root.transform);
        BuildLoadingCanvas(root.transform);

        EditorSceneManager.SaveScene(scene);
    }

    // ==================================================
    // LEVEL 3 PART 2: EXISTING STADIUM SCENE
    // Adds Mom's remembered voice and the staged medal ending.
    // Existing objects untouched.
    // ==================================================

    private static void AddStoryToStadiumScene()
    {
        Scene scene = EditorSceneManager.OpenScene(
            "Assets/FinalApproach/Scenes/FinalApproach_Stadium.unity");

        DestroyStoryRoot("STORY Level3 Stadium");

        GameObject root = new GameObject("STORY Level3 Stadium");

        StoryBuildHelpers.MakeCanvas("StoryCanvas", root.transform);
        Transform canvas = root.transform.Find("StoryCanvas");
        canvas.GetComponent<Canvas>().sortingOrder = 20;

        StoryBootstrapper bootstrapper =
            root.AddComponent<StoryBootstrapper>();
        TMP_Text note = StoryBuildHelpers.MakeText("NoteText", canvas,
            "", 28, TextAlignmentOptions.Center,
            new Color(1f, 0.9f, 0.6f),
            new Vector2(0.5f, 1), new Vector2(0.5f, 1),
            new Vector2(-700, -180), new Vector2(700, -110));
        bootstrapper.noteText = note;
        bootstrapper.noteSeconds = 5f;
        note.gameObject.SetActive(false);

        // ----- Staged ending: her photo, the medal -----
        Sprite photoSprite = MakeSprite("StoryPhoto", 560, 380, ShadePhoto);
        Sprite medalSprite = MakeSprite("StoryMedal", 256, 256, ShadeMedal);

        RectTransform endingPanel = StoryBuildHelpers.MakePanel(
            "EndingPanel", canvas, new Color(0.03f, 0.03f, 0.07f, 1f));

        // The framed photo, hanging center-wall.
        RectTransform frame = MakeCenteredPanel("PhotoFrame",
            endingPanel, new Color(0.35f, 0.24f, 0.14f, 1f),
            new Vector2(640, 460), new Vector2(0, 60));

        GameObject photoInner = new GameObject("Photo");
        photoInner.transform.SetParent(frame, false);
        Image photoImage = photoInner.AddComponent<Image>();
        photoImage.sprite = photoSprite;
        photoImage.preserveAspect = true;
        RectTransform photoRect =
            photoInner.GetComponent<RectTransform>();
        photoRect.anchorMin = Vector2.zero;
        photoRect.anchorMax = Vector2.one;
        photoRect.offsetMin = new Vector2(24, 24);
        photoRect.offsetMax = new Vector2(-24, -24);

        // Where the medal comes to rest: over the frame's top edge.
        GameObject medalHomeObject = new GameObject("MedalHome");
        medalHomeObject.transform.SetParent(frame, false);
        RectTransform medalHome =
            medalHomeObject.AddComponent<RectTransform>();
        medalHome.anchorMin = medalHome.anchorMax =
            new Vector2(0.5f, 1f);
        medalHome.anchoredPosition = new Vector2(0, -60);

        // The medal: ribbon strips above a gold disc.
        GameObject medalObject = new GameObject("Medal");
        medalObject.transform.SetParent(frame, false);
        RectTransform medalRect =
            medalObject.AddComponent<RectTransform>();
        medalRect.anchorMin = medalRect.anchorMax =
            new Vector2(0.5f, 1f);
        medalRect.sizeDelta = new Vector2(220, 300);

        RectTransform ribbonL = MakeCenteredPanel("RibbonL",
            medalObject.transform, new Color(0.55f, 0.1f, 0.12f, 1f),
            new Vector2(34, 190), new Vector2(-32, -20));
        ribbonL.localEulerAngles = new Vector3(0, 0, 12);
        RectTransform ribbonR = MakeCenteredPanel("RibbonR",
            medalObject.transform, new Color(0.55f, 0.1f, 0.12f, 1f),
            new Vector2(34, 190), new Vector2(32, -20));
        ribbonR.localEulerAngles = new Vector3(0, 0, -12);

        GameObject disc = new GameObject("Disc");
        disc.transform.SetParent(medalObject.transform, false);
        Image discImage = disc.AddComponent<Image>();
        discImage.sprite = medalSprite;
        RectTransform discRect = disc.GetComponent<RectTransform>();
        discRect.anchorMin = discRect.anchorMax =
            new Vector2(0.5f, 0f);
        discRect.pivot = new Vector2(0.5f, 0.5f);
        discRect.sizeDelta = new Vector2(180, 180);
        discRect.anchoredPosition = new Vector2(0, -10);

        // Full-screen black for the curtain-lift fade.
        GameObject fadeObject = StoryBuildHelpers.MakePanel("FadeBlack",
            endingPanel, new Color(0, 0, 0, 1f)).gameObject;
        Image fadeImage = fadeObject.GetComponent<Image>();
        // Keep the fade above the photo but below the text:
        fadeObject.transform.SetAsLastSibling();

        TMP_Text endingTitle = StoryBuildHelpers.MakeText("EndingTitle",
            endingPanel, "NATIONAL CHAMPION", 72,
            TextAlignmentOptions.Center, new Color(1f, 0.85f, 0.4f),
            new Vector2(0, 0.06f), new Vector2(1, 0.18f),
            Vector2.zero, Vector2.zero);
        endingTitle.gameObject.SetActive(false);

        TMP_Text endingBody = StoryBuildHelpers.MakeText("EndingBody",
            endingPanel, "", 28, TextAlignmentOptions.Center,
            Color.white, new Vector2(0.14f, -0.06f), new Vector2(0.86f, 0.30f),
            Vector2.zero, Vector2.zero);
        endingBody.gameObject.SetActive(false);

        StadiumStoryHook hook = root.AddComponent<StadiumStoryHook>();
        StoryMedalEnding medalEnding =
            root.AddComponent<StoryMedalEnding>();
        medalEnding.medal = medalRect;
        medalEnding.medalHome = medalHome;
        medalEnding.fadeBlack = fadeImage;
        medalEnding.endingTitle = endingTitle;
        medalEnding.endingBody = endingBody;

        Button menuButton = StoryBuildHelpers.MakeButton("MenuButton",
            endingPanel, "RETURN TO MENU",
            new Color(0.16f, 0.3f, 0.45f, 1f),
            new Vector2(0, -450), new Vector2(380, 80));
        menuButton.gameObject.SetActive(false);
        medalEnding.menuButton = menuButton.gameObject;

        hook.endingPanel = endingPanel.gameObject;
        hook.medalEnding = medalEnding;
        hook.endingTitle = endingTitle;
        hook.endingBody = endingBody;
        hook.menuButton = menuButton;
        UnityEventTools.AddPersistentListener(
            menuButton.onClick, hook.ReturnToMenu);

        endingPanel.gameObject.SetActive(false);

        AddStoryState(root.transform);
        StoryBuildHelpers.EnsureEventSystem();

        EditorSceneManager.SaveScene(scene);
    }

    // ==================================================
    // BUILD SETTINGS
    // ==================================================

    private static void UpdateBuildSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(
                StorySceneFolder + "/StoryMainMenu.unity", true),
            new EditorBuildSettingsScene(
                StorySceneFolder + "/StoryLevel1_Home.unity", true),
            new EditorBuildSettingsScene(
                StorySceneFolder + "/StoryLevel2_HospitalDream.unity", true),
            new EditorBuildSettingsScene(
                "Assets/FinalApproach/Scenes/AthletePreparation.unity", true),
            new EditorBuildSettingsScene(
                "Assets/FinalApproach/Scenes/FinalApproach_Stadium.unity", true),
        };
    }
}
