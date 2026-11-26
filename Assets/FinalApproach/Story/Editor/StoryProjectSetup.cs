#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using FinalApproach.Story;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Unity.Cinemachine;

namespace FinalApproach.Story.Editor
{
    /// <summary>
    /// Reproducibly creates the Assignment 03 foundation assets. It only writes inside
    /// Assets/FinalApproach/Story and prepends the new menu to the existing build list.
    /// </summary>
    public static class StoryProjectSetup
    {
        private const string Root = "Assets/FinalApproach/Story";
        private const string PolyHavenModels = Root + "/External/PolyHaven/Models";
        private const string RealisticMotherPrefabPath = "Assets/civilian_girl/Prefabs/civilian_girl.prefab";
        private const string LegacyMotherModelPath = "Assets/FinalApproach/Models/SittingPerson01/source/sitting01.fbx";
        private const string JavelinPrefabPath = "Assets/FinalApproach/Prefabs/Javelin.prefab";
        private const string RuntimePrefabPath = Root + "/Resources/StoryRuntime.prefab";
        private const string LegacyRuntimePrefabPath = Root + "/Prefabs/StoryRuntime.prefab";
        private const string ChoicePrefabPath = Root + "/Prefabs/UI/DialogueChoiceButton.prefab";
        private const string MainMenuScenePath = Root + "/Scenes/MainMenu.unity";
        private const string HomeScenePath = Root + "/Scenes/Story_Home.unity";
        private const string TrainingPrepScenePath = Root + "/Scenes/Story_TrainingPreparation.unity";
        private const string TrainingStadiumScenePath = Root + "/Scenes/Story_TrainingStadium.unity";
        private const string HospitalScenePath = Root + "/Scenes/Story_HospitalDecision.unity";
        private const string FinalStadiumScenePath = Root + "/Scenes/Story_FinalTournament.unity";
        private const string EpilogueScenePath = Root + "/Scenes/Story_Epilogue.unity";
        private const string HospitalPrefabs = "Assets/Dnk_Dev/HospitalHorrorPack/Prefab";

        [MenuItem("Final Approach/Assignment 03/Build Story Foundation")]
        public static void BuildFoundation()
        {
            EnsureFolders();
            Button choicePrefab = CreateChoiceButtonPrefab();
            CreateStoryRuntimePrefab(choicePrefab);
            CreateMainMenuScene();
            CreateHomeChapter();
            CreateTrainingChapters();
            CreateHospitalDecisionChapter();
            CreateFinalTournamentChapter();
            CreateEpilogueChapter();
            PrependStoryScenesToBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Assignment 03 story foundation created successfully.");
        }

        [MenuItem("Final Approach/Assignment 03/Validate Story Foundation")]
        public static void ValidateFoundation()
        {
            RequireAsset<GameObject>(RuntimePrefabPath);
            RequireAsset<GameObject>(ChoicePrefabPath);
            RequireAsset<SceneAsset>(MainMenuScenePath);
            RequireAsset<SceneAsset>(HomeScenePath);
            RequireAsset<SceneAsset>(TrainingPrepScenePath);
            RequireAsset<SceneAsset>(TrainingStadiumScenePath);
            RequireAsset<SceneAsset>(HospitalScenePath);
            RequireAsset<SceneAsset>(FinalStadiumScenePath);
            RequireAsset<SceneAsset>(EpilogueScenePath);

            string[] buildPaths = EditorBuildSettings.scenes.Select(item => item.path).ToArray();
            if (buildPaths.Length < 7 || buildPaths[0] != MainMenuScenePath || buildPaths[1] != HomeScenePath ||
                buildPaths[2] != TrainingPrepScenePath || buildPaths[3] != TrainingStadiumScenePath ||
                buildPaths[4] != HospitalScenePath || buildPaths[5] != FinalStadiumScenePath ||
                buildPaths[6] != EpilogueScenePath)
                throw new System.InvalidOperationException("Narrative scenes are not ordered first in Build Settings.");

            Scene menu = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            RequireSceneObject(menu, "Main Camera");
            RequireSceneObject(menu, "Directional Light");
            RequireSceneObject(menu, "MainMenuCanvas");
            RequireSceneObject(menu, "MainMenuController");
            ValidateMissingScripts(menu);

            Scene home = EditorSceneManager.OpenScene(HomeScenePath, OpenSceneMode.Single);
            RequireSceneObject(home, "Player");
            RequireSceneObject(home, "Mother");
            RequireSceneObject(home, "HomeStoryFlow");
            RequireSceneObject(home, "FrontDoor");
            if (Object.FindObjectsByType<StoryInteractable>().Length < 5)
                throw new System.InvalidOperationException("Story Home must contain five narrative interactions.");
            if (Object.FindAnyObjectByType<CinemachineCamera>() == null)
                throw new System.InvalidOperationException("Story Home is missing its Cinemachine camera.");
            ValidateMissingScripts(home);

            Scene preparation = EditorSceneManager.OpenScene(TrainingPrepScenePath, OpenSceneMode.Single);
            if (Object.FindAnyObjectByType<StadiumEntrance>() == null)
                throw new System.InvalidOperationException("Story Training Preparation is missing its stadium entrance.");
            if (Object.FindAnyObjectByType<StorySceneEntry>() == null)
                throw new System.InvalidOperationException("Story Training Preparation is missing narrative setup.");
            RequireSceneObject(preparation, "CompetitionJavelin_Check");
            GameObject preparationMother = RequireSceneObject(preparation, "Mother_TrainingSupport");
            ValidateInteractionDialogue(preparation, "CompetitionJavelin_Check_StoryInteraction");
            ValidateInteractionDialogue(preparation, "Mother_TrainingSupport_StoryInteraction");
            if (AssetDatabase.LoadAssetAtPath<GameObject>(RealisticMotherPrefabPath) != null)
            {
                string motherSourcePath = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(preparationMother);
                if (motherSourcePath != RealisticMotherPrefabPath)
                {
                    throw new System.InvalidOperationException(
                        "Story Training Preparation is stale and still uses the placeholder mother. " +
                        "Run Final Approach > Assignment 03 > Build Story Foundation again.");
                }
            }
            ValidateMissingScripts(preparation);

            Scene stadium = EditorSceneManager.OpenScene(TrainingStadiumScenePath, OpenSceneMode.Single);
            if (Object.FindAnyObjectByType<ThrowController>() == null ||
                Object.FindAnyObjectByType<CompetitionStoryAdapter>() == null)
                throw new System.InvalidOperationException("Story Training Stadium is missing its throw-story adapter.");
            if (Object.FindObjectsByType<StoryConditionalDialogue>().Length < 2)
                throw new System.InvalidOperationException("Story Training Stadium is missing performance story beats.");
            ValidateMissingScripts(stadium);

            Scene hospital = EditorSceneManager.OpenScene(HospitalScenePath, OpenSceneMode.Single);
            RequireSceneObject(hospital, "HospitalBed");
            RequireSceneObject(hospital, "Mother_Hospital");
            ValidateInteractionDialogue(hospital, "Mother_Hospital_StoryInteraction");
            if (Object.FindObjectsByType<StoryConditionalDialogue>().Length < 2)
                throw new System.InvalidOperationException("Hospital must contain both choice-dependent dream beats.");
            ValidateMissingScripts(hospital);

            Scene final = EditorSceneManager.OpenScene(FinalStadiumScenePath, OpenSceneMode.Single);
            if (Object.FindAnyObjectByType<CompetitionStoryAdapter>() == null)
                throw new System.InvalidOperationException("Final Tournament is missing its story adapter.");
            ValidateMissingScripts(final);

            Scene epilogue = EditorSceneManager.OpenScene(EpilogueScenePath, OpenSceneMode.Single);
            RequireSceneObject(epilogue, "GoldMedal");
            RequireSceneObject(epilogue, "MotherPhoto");
            ValidateMissingScripts(epilogue);

            Debug.Log("Assignment 03 story foundation validation passed.");
        }

        private static void RequireAsset<T>(string path) where T : Object
        {
            if (AssetDatabase.LoadAssetAtPath<T>(path) == null)
                throw new System.IO.FileNotFoundException("Required generated asset is missing.", path);
        }

        private static GameObject RequireSceneObject(Scene scene, string objectName)
        {
            GameObject result = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .Select(transform => transform.gameObject)
                .FirstOrDefault(gameObject => gameObject.name == objectName);
            if (result == null)
                throw new System.InvalidOperationException($"Scene '{scene.name}' is missing '{objectName}'.");
            return result;
        }

        private static void ValidateMissingScripts(Scene scene)
        {
            int missingCount = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .Select(transform => transform.gameObject)
                .Sum(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount);
            if (missingCount > 0)
                throw new System.InvalidOperationException($"Scene '{scene.name}' contains {missingCount} missing scripts.");
        }

        private static void ValidateInteractionDialogue(Scene scene, string interactionObjectName)
        {
            GameObject interactionObject = RequireSceneObject(scene, interactionObjectName);
            NarrativeTrigger trigger = interactionObject.GetComponent<NarrativeTrigger>();
            StoryInteractable interactable = interactionObject.GetComponent<StoryInteractable>();
            if (trigger == null || interactable == null)
                throw new System.InvalidOperationException($"'{interactionObjectName}' is missing its interaction chain.");

            SerializedProperty dialogueProperty = new SerializedObject(trigger).FindProperty("dialogue");
            if (dialogueProperty == null || dialogueProperty.objectReferenceValue == null)
            {
                throw new System.InvalidOperationException(
                    $"'{interactionObjectName}' has no dialogue reference. Rebuild the Assignment 03 foundation.");
            }
        }

        private static void EnsureFolders()
        {
            EnsureFolder("Assets/FinalApproach", "Story");
            EnsureFolder(Root, "Data");
            EnsureFolder(Root, "Dialogue");
            EnsureFolder(Root, "Prefabs");
            EnsureFolder(Root + "/Prefabs", "UI");
            EnsureFolder(Root, "Resources");
            EnsureFolder(Root, "Scenes");
            EnsureFolder(Root, "Timelines");
            EnsureFolder(Root, "UI");
            EnsureFolder(Root, "Materials");

            if (AssetDatabase.LoadAssetAtPath<GameObject>(LegacyRuntimePrefabPath) != null &&
                AssetDatabase.LoadAssetAtPath<GameObject>(RuntimePrefabPath) == null)
            {
                string moveError = AssetDatabase.MoveAsset(LegacyRuntimePrefabPath, RuntimePrefabPath);
                if (!string.IsNullOrEmpty(moveError))
                    Debug.LogError(moveError);
            }
        }

        private static void EnsureFolder(string parent, string child)
        {
            string path = parent + "/" + child;
            if (!AssetDatabase.IsValidFolder(path))
                AssetDatabase.CreateFolder(parent, child);
        }

        private static Button CreateChoiceButtonPrefab()
        {
            GameObject buttonObject = CreateButtonObject("DialogueChoiceButton", "Choice");
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(760f, 52f);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(buttonObject, ChoicePrefabPath);
            Object.DestroyImmediate(buttonObject);
            return prefab.GetComponent<Button>();
        }

        private static GameObject CreateStoryRuntimePrefab(Button choicePrefab)
        {
            GameObject root = new("StoryRuntime");
            root.AddComponent<StoryStateManager>();
            root.AddComponent<StoryInventoryManager>();

            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            root.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            root.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920f, 1080f);
            root.AddComponent<GraphicRaycaster>();
            root.AddComponent<StoryInventoryUI>();

            DialogueManager dialogueManager = root.AddComponent<DialogueManager>();
            ObjectiveManager objectiveManager = root.AddComponent<ObjectiveManager>();

            GameObject objectivePanel = CreatePanel("ObjectivePanel", root.transform,
                new Vector2(0.58f, 0.82f), new Vector2(0.98f, 0.98f), new Color(0.02f, 0.05f, 0.09f, 0.86f));
            TMP_Text objectiveTitle = CreateText("ObjectiveTitle", objectivePanel.transform, "CURRENT OBJECTIVE", 25f, FontStyles.Bold);
            SetAnchors(objectiveTitle.rectTransform, new Vector2(0.05f, 0.58f), new Vector2(0.95f, 0.92f));
            TMP_Text objectiveBody = CreateText("ObjectiveBody", objectivePanel.transform, "", 20f, FontStyles.Normal);
            SetAnchors(objectiveBody.rectTransform, new Vector2(0.05f, 0.08f), new Vector2(0.95f, 0.58f));

            GameObject dialoguePanel = CreatePanel("DialoguePanel", root.transform,
                new Vector2(0.08f, 0.04f), new Vector2(0.92f, 0.34f), new Color(0.015f, 0.025f, 0.05f, 0.94f));
            TMP_Text speaker = CreateText("SpeakerText", dialoguePanel.transform, "SPEAKER", 28f, FontStyles.Bold);
            SetAnchors(speaker.rectTransform, new Vector2(0.22f, 0.72f), new Vector2(0.78f, 0.94f));
            TMP_Text body = CreateText("BodyText", dialoguePanel.transform, "Dialogue", 26f, FontStyles.Normal);
            SetAnchors(body.rectTransform, new Vector2(0.22f, 0.24f), new Vector2(0.78f, 0.74f));
            Image portrait = CreateImage("Portrait", dialoguePanel.transform, new Color(0.14f, 0.18f, 0.24f, 1f));
            SetAnchors(portrait.rectTransform, new Vector2(0.025f, 0.12f), new Vector2(0.19f, 0.88f));
            GameObject nextObject = CreateButtonObject("NextButton", "NEXT");
            nextObject.transform.SetParent(dialoguePanel.transform, false);
            SetAnchors(nextObject.GetComponent<RectTransform>(), new Vector2(0.80f, 0.10f), new Vector2(0.96f, 0.30f));
            GameObject choicesRoot = new("ChoicesRoot", typeof(RectTransform), typeof(VerticalLayoutGroup));
            choicesRoot.transform.SetParent(dialoguePanel.transform, false);
            SetAnchors(choicesRoot.GetComponent<RectTransform>(), new Vector2(0.22f, 0.06f), new Vector2(0.78f, 0.68f));
            VerticalLayoutGroup layout = choicesRoot.GetComponent<VerticalLayoutGroup>();
            layout.spacing = 8f;
            layout.childForceExpandHeight = false;

            GameObject inventoryPanel = CreatePanel("StoryInventoryPanel", root.transform,
                new Vector2(0.20f, 0.14f), new Vector2(0.80f, 0.86f), new Color(0.015f, 0.025f, 0.05f, 0.97f));
            TMP_Text inventoryTitle = CreateText("InventoryTitle", inventoryPanel.transform, "STORY ITEMS", 34f, FontStyles.Bold);
            SetAnchors(inventoryTitle.rectTransform, new Vector2(0.06f, 0.87f), new Vector2(0.94f, 0.96f));
            inventoryTitle.alignment = TextAlignmentOptions.Center;
            TMP_Text inventoryContents = CreateText("InventoryContents", inventoryPanel.transform,
                "Important story items will appear here.", 24f, FontStyles.Normal);
            SetAnchors(inventoryContents.rectTransform, new Vector2(0.08f, 0.10f), new Vector2(0.92f, 0.84f));

            GameObject promptPanel = CreatePanel("InteractionPrompt", root.transform,
                new Vector2(0.36f, 0.08f), new Vector2(0.64f, 0.15f), new Color(0.015f, 0.025f, 0.05f, 0.88f));
            TMP_Text promptText = CreateText("PromptText", promptPanel.transform, "[E] Interact", 24f, FontStyles.Bold);
            SetAnchors(promptText.rectTransform, new Vector2(0.04f, 0.05f), new Vector2(0.96f, 0.95f));
            promptText.alignment = TextAlignmentOptions.Center;
            StoryInteractionUI interactionUI = root.AddComponent<StoryInteractionUI>();

            Configure(dialogueManager, new Dictionary<string, Object>
            {
                ["dialoguePanel"] = dialoguePanel,
                ["speakerText"] = speaker,
                ["bodyText"] = body,
                ["portraitImage"] = portrait,
                ["nextButton"] = nextObject.GetComponent<Button>(),
                ["choicesRoot"] = choicesRoot.transform,
                ["choiceButtonPrefab"] = choicePrefab
            });

            Configure(objectiveManager, new Dictionary<string, Object>
            {
                ["objectivePanel"] = objectivePanel,
                ["titleText"] = objectiveTitle,
                ["descriptionText"] = objectiveBody
            });

            Configure(root.GetComponent<StoryInventoryUI>(), new Dictionary<string, Object>
            {
                ["inventoryPanel"] = inventoryPanel,
                ["contentsText"] = inventoryContents
            });

            Configure(interactionUI, new Dictionary<string, Object>
            {
                ["promptPanel"] = promptPanel,
                ["promptText"] = promptText
            });

            dialoguePanel.SetActive(false);
            inventoryPanel.SetActive(false);
            promptPanel.SetActive(false);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, RuntimePrefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static void CreateMainMenuScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientIntensity = 0.55f;
            RenderSettings.reflectionIntensity = 0.45f;

            GameObject cameraObject = new("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.015f, 0.025f, 0.055f, 1f);

            GameObject lightObject = new("Directional Light", typeof(Light));
            lightObject.GetComponent<Light>().type = LightType.Directional;
            lightObject.transform.rotation = Quaternion.Euler(45f, -30f, 0f);

            GameObject eventSystem = new("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            GameObject menuCanvasObject = new("MainMenuCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas menuCanvas = menuCanvasObject.GetComponent<Canvas>();
            menuCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = menuCanvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            Image background = CreateImage("Background", menuCanvasObject.transform, new Color(0.015f, 0.025f, 0.055f, 1f));
            SetAnchors(background.rectTransform, Vector2.zero, Vector2.one);

            TMP_Text title = CreateText("Title", menuCanvasObject.transform, "FINAL APPROACH", 78f, FontStyles.Bold);
            SetAnchors(title.rectTransform, new Vector2(0.15f, 0.64f), new Vector2(0.85f, 0.82f));
            title.alignment = TextAlignmentOptions.Center;

            TMP_Text subtitle = CreateText("Subtitle", menuCanvasObject.transform, "FOR HER", 34f, FontStyles.Normal);
            SetAnchors(subtitle.rectTransform, new Vector2(0.20f, 0.56f), new Vector2(0.80f, 0.66f));
            subtitle.alignment = TextAlignmentOptions.Center;
            subtitle.color = new Color(0.78f, 0.66f, 0.35f, 1f);

            GameObject startObject = CreateButtonObject("StartStoryButton", "BEGIN STORY");
            startObject.transform.SetParent(menuCanvasObject.transform, false);
            SetAnchors(startObject.GetComponent<RectTransform>(), new Vector2(0.35f, 0.34f), new Vector2(0.65f, 0.43f));

            GameObject quitObject = CreateButtonObject("QuitButton", "QUIT");
            quitObject.transform.SetParent(menuCanvasObject.transform, false);
            SetAnchors(quitObject.GetComponent<RectTransform>(), new Vector2(0.35f, 0.22f), new Vector2(0.65f, 0.31f));

            Image fadeImage = CreateImage("Fade", menuCanvasObject.transform, Color.black);
            SetAnchors(fadeImage.rectTransform, Vector2.zero, Vector2.one);
            fadeImage.raycastTarget = true;
            CanvasGroup fadeGroup = fadeImage.gameObject.AddComponent<CanvasGroup>();
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;
            fadeImage.gameObject.SetActive(false);

            MainMenuController controller = new GameObject("MainMenuController").AddComponent<MainMenuController>();
            Configure(controller, new Dictionary<string, Object> { ["fadeCanvas"] = fadeGroup });
            UnityEventTools.AddPersistentListener(startObject.GetComponent<Button>().onClick, controller.StartStory);
            UnityEventTools.AddPersistentListener(quitObject.GetComponent<Button>().onClick, controller.QuitGame);

            EditorSceneManager.SaveScene(scene, MainMenuScenePath);
        }

        private static void CreateHomeChapter()
        {
            DialogueData openingDialogue = CreateDialogue(
                Root + "/Dialogue/Home_Opening.asset",
                "home_intro_complete",
                new DialogueLine { speaker = "Mother", text = "You are awake early. Thinking about the trials again?" },
                new DialogueLine { speaker = "Athlete", text = "Every day. One day I want to stand on the world stage." },
                new DialogueLine { speaker = "Mother", text = "Then we begin here. Help me prepare the house, and we will leave for training together." });

            DialogueData dishesDialogue = CreateDialogue(
                Root + "/Dialogue/Home_Dishes.asset", null,
                new DialogueLine { speaker = "Athlete", text = "She never asks for much. I can at least make the morning easier." });
            DialogueData laundryDialogue = CreateDialogue(
                Root + "/Dialogue/Home_Laundry.asset", null,
                new DialogueLine { speaker = "Athlete", text = "My training kit is ready. Mum folded it before I even woke up." });
            DialogueData medicineDialogue = CreateDialogue(
                Root + "/Dialogue/Home_Medicine.asset", null,
                new DialogueLine { speaker = "Athlete", text = "Her medicine is still on the table. She says she is only tired." });
            DialogueData afterTasksDialogue = CreateDialogue(
                Root + "/Dialogue/Home_AfterTasks.asset",
                "chapter1_complete",
                new DialogueLine { speaker = "Mother", text = "Thank you. You work hard here and at the field. I see all of it." },
                new DialogueLine { speaker = "Athlete", text = "When I win, I want you in the front row." },
                new DialogueLine { speaker = "Mother", text = "Win or lose, I will always be your biggest champion." });

            ObjectiveData leaveObjective = CreateObjective(
                Root + "/Data/Objective_Home_Leave.asset", "home_leave", "Leave for Training",
                "Meet your mother by the door and leave for the training ground.", "chapter2_started", null);
            ObjectiveData returnObjective = CreateObjective(
                Root + "/Data/Objective_Home_Return.asset", "home_return", "Return to Mother",
                "The house is ready. Speak with your mother before training.", "chapter1_complete", leaveObjective);
            ObjectiveData tasksObjective = CreateObjective(
                Root + "/Data/Objective_Home_Tasks.asset", "home_tasks", "Help at Home",
                "Follow the gold markers: wash the dishes, collect your training clothes, and bring your mother's medicine.",
                "home_tasks_complete", returnObjective);
            ObjectiveData introObjective = CreateObjective(
                Root + "/Data/Objective_Home_Intro.asset", "home_intro", "A New Morning",
                "Listen to your mother and prepare for training.", "home_intro_complete", tasksObjective);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Material wallMaterial = GetOrCreateMaterial("Home_Wall", new Color(0.76f, 0.68f, 0.56f));
            Material floorMaterial = GetOrCreateMaterial("Home_Floor", new Color(0.22f, 0.14f, 0.09f));
            Material furnitureMaterial = GetOrCreateMaterial("Home_Furniture", new Color(0.27f, 0.12f, 0.07f));
            Material accentMaterial = GetOrCreateMaterial("Home_Accent", new Color(0.10f, 0.28f, 0.35f));
            Material clueMaterial = GetOrCreateMaterial("Home_StoryClue", new Color(0.72f, 0.56f, 0.18f));

            CreateCube("Floor", new Vector3(0f, -0.1f, 0f), new Vector3(12f, 0.2f, 10f), floorMaterial);
            CreateCube("Wall_North", new Vector3(0f, 1.5f, 5f), new Vector3(12f, 3f, 0.2f), wallMaterial);
            CreateCube("Wall_South", new Vector3(0f, 1.5f, -5f), new Vector3(12f, 3f, 0.2f), wallMaterial);
            CreateCube("Wall_East", new Vector3(6f, 1.5f, 0f), new Vector3(0.2f, 3f, 10f), wallMaterial);
            CreateCube("Wall_West", new Vector3(-6f, 1.5f, 0f), new Vector3(0.2f, 3f, 10f), wallMaterial);
            CreateFittedAsset(PolyHavenModels + "/modern_wooden_cabinet/modern_wooden_cabinet_1k.fbx",
                "KitchenCabinet", new Vector3(-4.4f, 0f, 2.4f), new Vector3(2.4f, 1.15f, 0.8f), Quaternion.Euler(0f, 180f, 0f));
            CreateFittedAsset(PolyHavenModels + "/dining_table/dining_table_1k.fbx",
                "DiningTable", new Vector3(-1.2f, 0f, 2.2f), new Vector3(2.2f, 0.9f, 1.3f), Quaternion.identity);
            CreateFittedAsset(PolyHavenModels + "/sofa_02/sofa_02_1k.fbx",
                "Sofa", new Vector3(3.3f, 0f, 2.8f), new Vector3(2.8f, 1.05f, 1.2f), Quaternion.Euler(0f, 180f, 0f));
            CreateFittedAsset(PolyHavenModels + "/standing_picture_frame_01/standing_picture_frame_01_1k.fbx",
                "PhotoFrame", new Vector3(3.5f, 0.95f, 4.62f), new Vector3(0.8f, 0.7f, 0.18f), Quaternion.Euler(0f, 180f, 0f));
            CreateCube("OldTrainingTrophy", new Vector3(4.8f, 1.05f, 4.4f), new Vector3(0.35f, 0.75f, 0.35f), clueMaterial);
            CreateCube("HospitalLetter_Foreshadowing", new Vector3(-0.7f, 0.93f, 2.1f), new Vector3(0.55f, 0.03f, 0.35f), Color.white, null);

            GameObject sink = CreateCube("DishesAtSink", new Vector3(-4.4f, 1.18f, 2.4f), new Vector3(0.9f, 0.15f, 0.55f), Color.white, null);
            GameObject laundry = CreateFittedAsset(PolyHavenModels + "/wicker_basket_02/wicker_basket_02_1k.fbx",
                "TrainingLaundry", new Vector3(0.8f, 0f, -3.4f), new Vector3(0.9f, 0.75f, 0.9f), Quaternion.identity);
            GameObject medicine = CreateCube("MotherMedicine", new Vector3(-0.2f, 1.0f, 2.3f), new Vector3(0.18f, 0.35f, 0.18f), Color.white, null);

            GameObject player = InstantiateAsset("Assets/Starter Assets/Runtime/ThirdPersonController/Prefabs/PlayerArmature.prefab", "Player");
            player.transform.SetPositionAndRotation(new Vector3(0f, 0.05f, -3f), Quaternion.identity);
            player.tag = "Player";
            GameObject mainCamera = InstantiateAsset("Assets/Starter Assets/Runtime/ThirdPersonController/Prefabs/MainCamera.prefab", "Main Camera");
            GameObject followCamera = InstantiateAsset("Assets/Starter Assets/Runtime/ThirdPersonController/Prefabs/PlayerFollowCamera.prefab", "HomeFollowCamera");
            Transform cameraRoot = FindDeepChild(player.transform, "PlayerCameraRoot") ?? player.transform;
            CinemachineCamera cinemachineCamera = followCamera.GetComponent<CinemachineCamera>();
            if (cinemachineCamera != null)
                cinemachineCamera.Target.TrackingTarget = cameraRoot;

            GameObject mother = CreateMotherCharacter("Mother", new Vector3(3.1f, 0f, 1.55f),
                Quaternion.Euler(0f, 205f, 0f), player.transform);

            GameObject lightObject = new("Warm Directional Light", typeof(Light));
            Light directional = lightObject.GetComponent<Light>();
            directional.type = LightType.Directional;
            directional.color = new Color(1f, 0.82f, 0.63f);
            directional.intensity = 0.58f;
            lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            GameObject lampObject = new("Home Lamp", typeof(Light));
            Light lamp = lampObject.GetComponent<Light>();
            lamp.type = LightType.Point;
            lamp.range = 6.5f;
            lamp.intensity = 260f;
            lamp.color = new Color(1f, 0.62f, 0.32f);
            lampObject.transform.position = new Vector3(0f, 2.5f, 1f);

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            GameObject storyFlow = new("HomeStoryFlow");
            StorySceneEntry sceneEntry = storyFlow.AddComponent<StorySceneEntry>();
            sceneEntry.ConfigureEntry("home_entered", openingDialogue, introObjective);
            EditorUtility.SetDirty(sceneEntry);

            StoryFlagGate taskGate = storyFlow.AddComponent<StoryFlagGate>();
            SetStringArray(taskGate, "requiredFlags", new[] { "home_dishes_done", "home_laundry_done", "home_medicine_done" });
            SetString(taskGate, "resultFlag", "home_tasks_complete");

            NarrativeInputGate inputGate = storyFlow.AddComponent<NarrativeInputGate>();
            Behaviour playerController = player.GetComponent("ThirdPersonController") as Behaviour;
            if (playerController != null)
                SetObjectArray(inputGate, "gameplayBehaviours", new Object[] { playerController });

            AddTaskInteraction(sink, player.transform, "[E] Wash the dishes", "Wash Dishes", "home_dishes_done", dishesDialogue, 1.1f);
            AddTaskInteraction(laundry, player.transform, "[E] Collect training clothes", "Collect Training Clothes", "home_laundry_done", laundryDialogue, 1.5f);
            AddTaskInteraction(medicine, player.transform, "[E] Bring mother's medicine", "Take Mother's Medicine", "home_medicine_done", medicineDialogue, 1.1f);
            AddDialogueInteraction(mother, player.transform, "[E] Talk to Mother", afterTasksDialogue,
                new[] { "home_tasks_complete" }, "mother_conversation_started");
            AddWorldMarker(mother, "Talk to Mother", new[] { "home_tasks_complete" }, "chapter1_complete", 2.2f, false);

            GameObject exitDoor = CreateCube("FrontDoor", new Vector3(0f, 1.25f, 4.84f), new Vector3(1.4f, 2.5f, 0.16f), accentMaterial);
            NarrativeTrigger doorTrigger = exitDoor.AddComponent<NarrativeTrigger>();
            SetStringArray(doorTrigger, "requiredFlags", new[] { "chapter1_complete" });
            SetString(doorTrigger, "flagToSet", "chapter2_started");
            StorySceneTransition transition = exitDoor.AddComponent<StorySceneTransition>();
            SetString(transition, "destinationScene", "Story_TrainingPreparation");
            SetStringArray(transition, "requiredFlags", new[] { "chapter1_complete" });
            StoryInteractable doorInteraction = exitDoor.AddComponent<StoryInteractable>();
            Configure(doorInteraction, new Dictionary<string, Object>
            {
                ["player"] = player.transform,
                ["narrativeTrigger"] = doorTrigger
            });
            SetString(doorInteraction, "prompt", "[E] Leave for training");
            UnityEventTools.AddPersistentListener(doorInteraction.OnInteracted, transition.TryLoadDestination);
            AddWorldMarker(exitDoor, "Leave for Training", new[] { "chapter1_complete" }, "chapter2_started", 2.8f, false);

            EditorSceneManager.SaveScene(scene, HomeScenePath);
        }

        private static void CreateTrainingChapters()
        {
            DialogueData prepOpening = CreateDialogue(
                Root + "/Dialogue/Training_PreparationOpening.asset",
                "training_prep_intro_complete",
                new DialogueLine { speaker = "Mother", text = "The stadium feels far away when you stand here, but every champion starts with one ordinary morning." },
                new DialogueLine { speaker = "Athlete", text = "Stay where I can see you when I throw." });
            DialogueData prepMotherDialogue = CreateDialogue(
                Root + "/Dialogue/Training_MotherEncouragement.asset",
                "prep_mother_encouragement",
                new DialogueLine { speaker = "Mother", text = "Take your time. Rhythm first, then the line, then the release." },
                new DialogueLine { speaker = "Athlete", text = "You remembered all of it." },
                new DialogueLine { speaker = "Mother", text = "I remember everything that matters to you." });
            DialogueData equipmentDialogue = CreateDialogue(
                Root + "/Dialogue/Training_EquipmentCheck.asset",
                "prep_equipment_checked",
                new DialogueLine { speaker = "Athlete", text = "Grip cord secure. Shaft straight. Competition javelin ready." },
                new DialogueLine { speaker = "Coach", text = "Good. Preparation removes doubt before the first step of the run-up." });
            DialogueData stadiumOpening = CreateDialogue(
                Root + "/Dialogue/Training_StadiumOpening.asset",
                "training_stadium_intro_complete",
                new DialogueLine { speaker = "Coach", text = "Three attempts. I want control before distance." },
                new DialogueLine { speaker = "Mother", text = "You know the rhythm. Trust it." });
            DialogueData firstThrow = CreateDialogue(
                Root + "/Dialogue/Training_FirstThrow.asset",
                "training_feedback_seen",
                new DialogueLine { speaker = "Coach", text = "A legal mark. Now use the feedback: speed, angle, and how close you released to the line." });
            DialogueData targetThrow = CreateDialogue(
                Root + "/Dialogue/Training_TargetReached.asset",
                "chapter2_complete",
                new DialogueLine { speaker = "Coach", text = "That distance qualifies as real progress. Remember how it felt." },
                new DialogueLine { speaker = "Mother", text = "I told you. One ordinary morning at a time." });

            ObjectiveData completeObjective = CreateObjective(
                Root + "/Data/Objective_Training_Complete.asset", "training_complete", "Training Complete",
                "Review the result and speak with your supporters.", "chapter2_complete", null);
            ObjectiveData targetObjective = CreateObjective(
                Root + "/Data/Objective_Training_Target.asset", "training_target", "Reach the Training Mark",
                "Land a legal throw of at least 8 metres.", "story_target_reached", completeObjective);
            ObjectiveData legalObjective = CreateObjective(
                Root + "/Data/Objective_Training_Legal.asset", "training_legal", "Build a Legal Throw",
                "Use your run-up, release before the line, and complete one legal throw.", "story_valid_throw", targetObjective);
            ObjectiveData enterStadiumObjective = CreateObjective(
                Root + "/Data/Objective_Training_Enter.asset", "training_enter_stadium", "Enter the Stadium",
                "Follow the gold marker to the stadium entrance and press E.",
                "chapter2_stadium_entered", legalObjective);
            ObjectiveData speakToMotherObjective = CreateObjective(
                Root + "/Data/Objective_Training_Mother.asset", "training_speak_mother", "A Familiar Voice",
                "Speak with Mom before going onto the field.",
                "prep_mother_encouragement", enterStadiumObjective);
            ObjectiveData equipmentObjective = CreateObjective(
                Root + "/Data/Objective_Training_Equipment.asset", "training_check_equipment", "Check Your Javelin",
                "Approach the competition javelin marked in the room and press E to inspect it.",
                "prep_equipment_checked", speakToMotherObjective);
            ObjectiveData preparationObjective = CreateObjective(
                Root + "/Data/Objective_Training_Prepare.asset", "training_prepare", "Before the Qualifier",
                "Listen to the opening conversation. Your next task will appear here.",
                "training_prep_intro_complete", equipmentObjective);

            Scene sourcePreparation = EditorSceneManager.OpenScene(
                "Assets/FinalApproach/Scenes/AthletePreparation.unity", OpenSceneMode.Single);
            EditorSceneManager.SaveScene(sourcePreparation, TrainingPrepScenePath, true);
            Scene preparation = EditorSceneManager.OpenScene(TrainingPrepScenePath, OpenSceneMode.Single);

            GameObject prepPlayer = GameObject.FindGameObjectWithTag("Player");
            if (prepPlayer == null)
                throw new System.InvalidOperationException("AthletePreparation does not contain a tagged Player.");
            StadiumEntrance stadiumEntrance = Object.FindAnyObjectByType<StadiumEntrance>();
            if (stadiumEntrance == null)
                throw new System.InvalidOperationException("AthletePreparation does not contain StadiumEntrance.");
            stadiumEntrance.stadiumSceneName = "Story_TrainingStadium";
            stadiumEntrance.enabled = false;

            GameObject prepFlow = new("TrainingPreparationStoryFlow");
            StorySceneEntry prepEntry = prepFlow.AddComponent<StorySceneEntry>();
            prepEntry.ConfigureEntry("chapter2_preparation_entered", prepOpening, preparationObjective);
            EditorUtility.SetDirty(prepEntry);
            GameObject stadiumDoorHost = new("StadiumEntrance_StoryInteraction");
            stadiumDoorHost.transform.position = stadiumEntrance.transform.position;
            NarrativeTrigger stadiumDoorTrigger = stadiumDoorHost.AddComponent<NarrativeTrigger>();
            SetBool(stadiumDoorTrigger, "activateOnPlayerEnter", false);
            SetStringArray(stadiumDoorTrigger, "requiredFlags", new[] { "prep_mother_encouragement" });
            SetString(stadiumDoorTrigger, "flagToSet", "chapter2_stadium_entered");
            StorySceneTransition stadiumDoorTransition = stadiumDoorHost.AddComponent<StorySceneTransition>();
            SetString(stadiumDoorTransition, "destinationScene", "Story_TrainingStadium");
            SetStringArray(stadiumDoorTransition, "requiredFlags", new[] { "prep_mother_encouragement" });
            StoryInteractable stadiumDoorInteraction = stadiumDoorHost.AddComponent<StoryInteractable>();
            Configure(stadiumDoorInteraction, new Dictionary<string, Object>
            {
                ["player"] = prepPlayer.transform,
                ["interactionTarget"] = stadiumDoorHost.transform,
                ["narrativeTrigger"] = stadiumDoorTrigger
            });
            SetString(stadiumDoorInteraction, "prompt", "[E] Enter Stadium");
            SetFloat(stadiumDoorInteraction, "interactionDistance", 40f);
            UnityEventTools.AddPersistentListener(stadiumDoorInteraction.OnInteracted,
                stadiumDoorTransition.TryLoadDestination);

            Vector3 equipmentPosition = prepPlayer.transform.position +
                prepPlayer.transform.right * 2.4f + prepPlayer.transform.forward * 2.2f + Vector3.up * 1.05f;
            GameObject equipmentJavelin = CreateDisplayJavelin("CompetitionJavelin_Check", equipmentPosition,
                Quaternion.Euler(90f, prepPlayer.transform.eulerAngles.y, 0f), prepPlayer.transform);
            AddDialogueInteraction(equipmentJavelin, prepPlayer.transform, "[E] Inspect Competition Javelin",
                equipmentDialogue, System.Array.Empty<string>(), "prep_equipment_checked", 15f);
            AddWorldMarker(equipmentJavelin, "Inspect Competition Javelin",
                System.Array.Empty<string>(), "prep_equipment_checked", 1.4f, false);

            Vector3 preparationMotherPosition = prepPlayer.transform.position +
                prepPlayer.transform.right * 3.2f + prepPlayer.transform.forward * 3f;
            GameObject motherObject = CreateMotherCharacter("Mother_TrainingSupport", preparationMotherPosition,
                Quaternion.LookRotation(-prepPlayer.transform.forward, Vector3.up), prepPlayer.transform);
            AddDialogueInteraction(motherObject, prepPlayer.transform, "[E] Talk to Mother", prepMotherDialogue,
                new[] { "prep_equipment_checked" }, "prep_mother_encouragement", 15f);
            AddWorldMarker(motherObject, "Talk to Mother", new[] { "prep_equipment_checked" },
                "prep_mother_encouragement", 2.2f, false);
            float entranceMarkerHeight = TryGetRendererBounds(prepPlayer.transform, out Bounds prepPlayerBounds)
                ? prepPlayerBounds.size.y * 0.9f
                : 40f;
            AddWorldMarker(stadiumDoorHost, "Enter the Stadium", new[] { "prep_mother_encouragement" },
                "chapter2_stadium_entered", entranceMarkerHeight, false);

            EditorSceneManager.SaveScene(preparation, TrainingPrepScenePath);

            Scene sourceStadium = EditorSceneManager.OpenScene(
                "Assets/FinalApproach/Scenes/FinalApproach_Stadium.unity", OpenSceneMode.Single);
            EditorSceneManager.SaveScene(sourceStadium, TrainingStadiumScenePath, true);
            Scene stadium = EditorSceneManager.OpenScene(TrainingStadiumScenePath, OpenSceneMode.Single);

            ThrowController throwController = Object.FindAnyObjectByType<ThrowController>();
            PlayerRunController runController = Object.FindAnyObjectByType<PlayerRunController>();
            GameManager gameManager = Object.FindAnyObjectByType<GameManager>();
            if (throwController == null || runController == null || gameManager == null)
                throw new System.InvalidOperationException("The existing stadium gameplay controllers are incomplete.");
            DisableCompetitionTutorial(gameManager);
            DisableCompetitionTimer(throwController);
            gameManager.enabled = false;
            runController.StopRunning();
            EditorUtility.SetDirty(runController);

            GameObject stadiumFlow = new("TrainingStadiumStoryFlow");
            StorySceneEntry stadiumEntry = stadiumFlow.AddComponent<StorySceneEntry>();
            stadiumEntry.ConfigureEntry("training_stadium_scene_entered", stadiumOpening, legalObjective);
            EditorUtility.SetDirty(stadiumEntry);

            CompetitionStoryAdapter adapter = stadiumFlow.AddComponent<CompetitionStoryAdapter>();
            Configure(adapter, new Dictionary<string, Object> { ["throwController"] = throwController });
            SetFloat(adapter, "targetDistance", 8f);

            NarrativeInputGate stadiumInputGate = stadiumFlow.AddComponent<NarrativeInputGate>();
            SetObjectArray(stadiumInputGate, "gameplayBehaviours", new Object[] { runController, throwController });
            EnableBehaviourOnFlag gameManagerGate = stadiumFlow.AddComponent<EnableBehaviourOnFlag>();
            Configure(gameManagerGate, new Dictionary<string, Object> { ["target"] = gameManager });
            SetString(gameManagerGate, "requiredFlag", "training_run_started");

            StoryConditionalDialogue firstThrowBeat = stadiumFlow.AddComponent<StoryConditionalDialogue>();
            firstThrowBeat.ConfigureBeat(firstThrow, new[] { "story_valid_throw" }, "training_feedback_seen");
            EditorUtility.SetDirty(firstThrowBeat);

            StoryConditionalDialogue targetBeat = stadiumFlow.AddComponent<StoryConditionalDialogue>();
            targetBeat.ConfigureBeat(targetThrow, new[] { "story_target_reached", "training_feedback_seen" },
                "chapter2_complete");
            EditorUtility.SetDirty(targetBeat);

            Transform stadiumPlayer = throwController.transform;
            GameObject spectatorMother = CreateMotherCharacter("Mother_StadiumSupport",
                stadiumPlayer.position + new Vector3(5f, 0f, 7f), Quaternion.Euler(0f, 210f, 0f), stadiumPlayer);

            GameObject hospitalExit = new("HospitalCall_Exit");
            hospitalExit.transform.position = stadiumPlayer.position + stadiumPlayer.forward * 7f;
            NarrativeTrigger hospitalExitTrigger = hospitalExit.AddComponent<NarrativeTrigger>();
            SetStringArray(hospitalExitTrigger, "requiredFlags", new[] { "chapter2_complete" });
            SetString(hospitalExitTrigger, "flagToSet", "hospital_called");
            StorySceneTransition hospitalTransition = hospitalExit.AddComponent<StorySceneTransition>();
            SetString(hospitalTransition, "destinationScene", "Story_HospitalDecision");
            SetStringArray(hospitalTransition, "requiredFlags", new[] { "chapter2_complete" });
            StoryInteractable hospitalInteraction = hospitalExit.AddComponent<StoryInteractable>();
            Configure(hospitalInteraction, new Dictionary<string, Object>
            {
                ["player"] = stadiumPlayer,
                ["interactionTarget"] = hospitalExit.transform,
                ["narrativeTrigger"] = hospitalExitTrigger
            });
            SetString(hospitalInteraction, "prompt", "[E] Answer the hospital call");
            SetFloat(hospitalInteraction, "interactionDistance", 5f);
            UnityEventTools.AddPersistentListener(hospitalInteraction.OnInteracted,
                hospitalTransition.TryLoadDestination);
            AddWorldMarker(hospitalExit, "Answer Hospital Call", new[] { "chapter2_complete" },
                "hospital_called", 3.5f, false);

            EditorSceneManager.SaveScene(stadium, TrainingStadiumScenePath);
        }

        private static void CreateHospitalDecisionChapter()
        {
            DialogueData stayResponse = CreateDialogue(
                Root + "/Dialogue/Hospital_StayResponse.asset", "hospital_choice_complete",
                new DialogueLine { speaker = "Athlete", text = "I am staying. The final can wait; you cannot." },
                new DialogueLine { speaker = "Mother", text = "Then sit with me for a while. No stadium ever gave me more pride than this moment." });
            DialogueData trainResponse = CreateDialogue(
                Root + "/Dialogue/Hospital_TrainResponse.asset", "hospital_choice_complete",
                new DialogueLine { speaker = "Athlete", text = "I will keep training, and I will carry you into every step of the run-up." },
                new DialogueLine { speaker = "Mother", text = "Then go without guilt. Let every throw say what words cannot." });
            DialogueData choiceDialogue = CreateDialogue(
                Root + "/Dialogue/Hospital_Choice.asset", "hospital_choice_presented",
                new DialogueLine { speaker = "Mother", text = "The final is close. You must choose what you can live with: stay here, or keep preparing." });
            choiceDialogue.choices = new[]
            {
                new DialogueChoice { label = "1 — Stay with Mother", flagToSet = "choice_stayed_with_mother", nextDialogue = stayResponse },
                new DialogueChoice { label = "2 — Train for Her", flagToSet = "choice_trained_for_mother", nextDialogue = trainResponse }
            };
            EditorUtility.SetDirty(choiceDialogue);

            DialogueData opening = CreateDialogue(
                Root + "/Dialogue/Hospital_Opening.asset", "hospital_intro_complete",
                new DialogueLine { speaker = "Dr. Layla", text = "Her condition changed quickly. She is stable for now, but the next hours matter." },
                new DialogueLine { speaker = "Athlete", text = "She never missed one of my tournaments. I should have noticed how tired she was." });
            DialogueData chart = CreateDialogue(
                Root + "/Dialogue/Hospital_Chart.asset", "hospital_chart_read",
                new DialogueLine { speaker = "Athlete", text = "The chart confirms months of treatment. She hid the appointments so I would keep training." });
            DialogueData stayedDream = CreateDialogue(
                Root + "/Dialogue/Hospital_DreamStayed.asset", "hospital_dream_complete",
                new DialogueLine { speaker = "Mother", text = "You stayed when I needed you. Tomorrow, compete without wondering whether you chose love." },
                new DialogueLine { speaker = "Athlete", text = "I will throw with the calm you gave me." });
            DialogueData trainedDream = CreateDialogue(
                Root + "/Dialogue/Hospital_DreamTrained.asset", "hospital_dream_complete",
                new DialogueLine { speaker = "Mother", text = "You kept moving because I asked you to. Do not turn that promise into guilt." },
                new DialogueLine { speaker = "Athlete", text = "Every step tomorrow will be for you." });

            ObjectiveData leaveObjective = CreateObjective(
                Root + "/Data/Objective_Hospital_Leave.asset", "hospital_leave", "Carry Her With You",
                "Follow the gold marker and leave for the final tournament.", "hospital_departed", null);
            ObjectiveData dreamObjective = CreateObjective(
                Root + "/Data/Objective_Hospital_Dream.asset", "hospital_dream", "A Last Conversation",
                "Listen to the memory shaped by your decision.", "hospital_dream_complete", leaveObjective);
            ObjectiveData choiceObjective = CreateObjective(
                Root + "/Data/Objective_Hospital_Choice.asset", "hospital_choice", "The Choice",
                "Speak to Mother, then choose with the mouse or press 1 or 2.", "hospital_choice_complete", dreamObjective);
            ObjectiveData chartObjective = CreateObjective(
                Root + "/Data/Objective_Hospital_Chart.asset", "hospital_chart", "What She Hid",
                "Inspect the medical box beside the bed.", "hospital_chart_read", choiceObjective);
            ObjectiveData introObjective = CreateObjective(
                Root + "/Data/Objective_Hospital_Intro.asset", "hospital_intro", "The Hospital Call",
                "Listen to Dr. Layla.", "hospital_intro_complete", chartObjective);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject player = CreateNarrativePlayer("HospitalFollowCamera", new Vector3(0f, 0.05f, -3.2f));
            Behaviour playerController = player.GetComponent("ThirdPersonController") as Behaviour;

            GameObject floorCollider = new("HospitalFloor_Collider", typeof(BoxCollider));
            floorCollider.transform.position = new Vector3(0f, -0.12f, 1f);
            floorCollider.transform.localScale = new Vector3(12f, 0.2f, 12f);
            CreatePlacedAsset(HospitalPrefabs + "/P_Floor_01.prefab", "HospitalFloor", Vector3.zero, Quaternion.identity);
            CreatePlacedAsset(HospitalPrefabs + "/P_Wall_01.prefab", "HospitalWall_North", new Vector3(0f, 0f, 5f), Quaternion.identity);
            CreatePlacedAsset(HospitalPrefabs + "/P_Wall_01.prefab", "HospitalWall_South", new Vector3(0f, 0f, -5f), Quaternion.Euler(0f, 180f, 0f));
            CreatePlacedAsset(HospitalPrefabs + "/P_Wall_02.prefab", "HospitalWall_East", new Vector3(5f, 0f, 0f), Quaternion.Euler(0f, 90f, 0f));
            CreatePlacedAsset(HospitalPrefabs + "/P_Module_DoorRoom_01.prefab", "HospitalExitDoor", new Vector3(-5f, 0f, 0f), Quaternion.Euler(0f, -90f, 0f));
            GameObject bed = CreatePlacedAsset(HospitalPrefabs + "/P_Bed_01.prefab", "HospitalBed", new Vector3(2.2f, 0f, 1.7f), Quaternion.Euler(0f, 180f, 0f));
            CreatePlacedAsset(HospitalPrefabs + "/P_BedBedding.prefab", "HospitalBedding", new Vector3(2.2f, 0f, 1.7f), Quaternion.Euler(0f, 180f, 0f));
            GameObject medicalBox = CreatePlacedAsset(HospitalPrefabs + "/P_Med_box_01.prefab", "MotherMedicalBox", new Vector3(0.9f, 0.75f, 1.7f), Quaternion.identity);
            CreatePlacedAsset(HospitalPrefabs + "/P_Lamp.prefab", "HospitalLamp", new Vector3(0f, 2.8f, 1f), Quaternion.identity);

            GameObject mother = CreateMotherCharacter("Mother_Hospital", new Vector3(2.2f, 0f, 1.7f),
                Quaternion.Euler(0f, 180f, 0f), player.transform);
            mother.transform.SetPositionAndRotation(new Vector3(2.2f, 1.05f, 1.7f), Quaternion.Euler(72f, 180f, 0f));
            GameObject doctor = CreateCharacterAtHeight(
                "Assets/Starter Assets/Runtime/ThirdPersonController/Character/Models/Armature.fbx",
                "Doctor_Layla", new Vector3(-1.6f, 0f, 1.4f), 1.7f, Quaternion.Euler(0f, 145f, 0f));

            CreateStoryLight("Hospital Directional Light", LightType.Directional,
                new Color(0.76f, 0.85f, 1f), 0.65f, new Vector3(50f, -30f, 0f), Vector3.zero);
            CreateStoryLight("Bedside Light", LightType.Point,
                new Color(1f, 0.82f, 0.62f), 8f, Vector3.zero, new Vector3(1.2f, 2.4f, 1.2f));
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            GameObject flow = new("HospitalStoryFlow");
            StorySceneEntry entry = flow.AddComponent<StorySceneEntry>();
            entry.ConfigureEntry("hospital_entered", opening, introObjective);
            EditorUtility.SetDirty(entry);
            NarrativeInputGate inputGate = flow.AddComponent<NarrativeInputGate>();
            if (playerController != null)
                SetObjectArray(inputGate, "gameplayBehaviours", new Object[] { playerController });

            AddDialogueInteraction(medicalBox, player.transform, "[E] Inspect Medical Box", chart,
                new[] { "hospital_intro_complete" }, "hospital_chart_read", 5f);
            AddWorldMarker(medicalBox, "Inspect Medical Box", new[] { "hospital_intro_complete" },
                "hospital_chart_read", 1.8f, false);
            AddDialogueInteraction(mother, player.transform, "[E] Speak to Mother", choiceDialogue,
                new[] { "hospital_chart_read" }, "hospital_choice_presented", 5f);
            AddWorldMarker(mother, "Speak to Mother", new[] { "hospital_chart_read" },
                "hospital_choice_complete", 2.2f, false);

            StoryConditionalDialogue stayedBeat = flow.AddComponent<StoryConditionalDialogue>();
            stayedBeat.ConfigureBeat(stayedDream,
                new[] { "hospital_choice_complete", "choice_stayed_with_mother" }, "hospital_dream_complete");
            EditorUtility.SetDirty(stayedBeat);
            StoryConditionalDialogue trainedBeat = flow.AddComponent<StoryConditionalDialogue>();
            trainedBeat.ConfigureBeat(trainedDream,
                new[] { "hospital_choice_complete", "choice_trained_for_mother" }, "hospital_dream_complete");
            EditorUtility.SetDirty(trainedBeat);

            GameObject exit = new("HospitalToFinal_StoryInteraction");
            exit.transform.position = new Vector3(-4.2f, 0f, 0f);
            AddSceneTransitionInteraction(exit, player.transform, "[E] Leave for the Final",
                "Story_FinalTournament", new[] { "hospital_dream_complete" }, "hospital_departed", 5f);
            AddWorldMarker(exit, "Leave for the Final", new[] { "hospital_dream_complete" },
                "hospital_departed", 3f, false);

            AddEstablishingShot(flow, "Hospital Establishing Camera", new Vector3(-5.5f, 4.2f, -6.5f),
                new Vector3(0.5f, 1.1f, 1.2f), playerController, "hospital_cutscene_complete", 4.5f);
            EditorSceneManager.SaveScene(scene, HospitalScenePath);
        }

        private static void CreateFinalTournamentChapter()
        {
            DialogueData opening = CreateDialogue(
                Root + "/Dialogue/Final_Opening.asset", "final_intro_complete",
                new DialogueLine { speaker = "Coach Hany", text = "This is the final. Do not chase the crowd; repeat the rhythm you built in training." },
                new DialogueLine { speaker = "Athlete", text = "One run-up. One release. Everything she taught me comes with me." });
            DialogueData victory = CreateDialogue(
                Root + "/Dialogue/Final_Victory.asset", "final_won",
                new DialogueLine { speaker = "Announcer", text = "A legal winning mark. The gold medal belongs to our new champion!" },
                new DialogueLine { speaker = "Athlete", text = "This medal was never mine alone." });

            ObjectiveData podiumObjective = CreateObjective(
                Root + "/Data/Objective_Final_Podium.asset", "final_podium", "The Medal",
                "The medal ceremony begins after the winning announcement.", "epilogue_started", null);
            ObjectiveData winningObjective = CreateObjective(
                Root + "/Data/Objective_Final_Win.asset", "final_win", "Throw for Her",
                "Land a legal throw of at least 10 metres.", "final_winning_throw", podiumObjective);
            ObjectiveData introObjective = CreateObjective(
                Root + "/Data/Objective_Final_Intro.asset", "final_intro", "The Final Approach",
                "Listen to Coach Hany, then begin your run-up.", "final_intro_complete", winningObjective);

            Scene source = EditorSceneManager.OpenScene(
                "Assets/FinalApproach/Scenes/FinalApproach_Stadium.unity", OpenSceneMode.Single);
            EditorSceneManager.SaveScene(source, FinalStadiumScenePath, true);
            Scene scene = EditorSceneManager.OpenScene(FinalStadiumScenePath, OpenSceneMode.Single);
            ThrowController throwController = Object.FindAnyObjectByType<ThrowController>();
            PlayerRunController runController = Object.FindAnyObjectByType<PlayerRunController>();
            GameManager gameManager = Object.FindAnyObjectByType<GameManager>();
            if (throwController == null || runController == null || gameManager == null)
                throw new System.InvalidOperationException("The final stadium gameplay controllers are incomplete.");

            DisableCompetitionTutorial(gameManager);
            DisableCompetitionTimer(throwController);
            gameManager.enabled = false;
            runController.StopRunning();
            GameObject flow = new("FinalTournamentStoryFlow");
            StorySceneEntry entry = flow.AddComponent<StorySceneEntry>();
            entry.ConfigureEntry("final_entered", opening, introObjective);
            EditorUtility.SetDirty(entry);
            CompetitionStoryAdapter adapter = flow.AddComponent<CompetitionStoryAdapter>();
            Configure(adapter, new Dictionary<string, Object> { ["throwController"] = throwController });
            SetFloat(adapter, "targetDistance", 10f);
            SetString(adapter, "validThrowFlag", "final_valid_throw");
            SetString(adapter, "targetReachedFlag", "final_winning_throw");
            SetString(adapter, "perfectReleaseFlag", "final_perfect_release");
            NarrativeInputGate inputGate = flow.AddComponent<NarrativeInputGate>();
            SetObjectArray(inputGate, "gameplayBehaviours", new Object[] { runController, throwController });
            EnableBehaviourOnFlag managerGate = flow.AddComponent<EnableBehaviourOnFlag>();
            Configure(managerGate, new Dictionary<string, Object> { ["target"] = gameManager });
            SetString(managerGate, "requiredFlag", "final_run_started");
            StoryConditionalDialogue winBeat = flow.AddComponent<StoryConditionalDialogue>();
            winBeat.ConfigureBeat(victory, new[] { "final_winning_throw" }, "final_won");
            EditorUtility.SetDirty(winBeat);

            Transform player = throwController.transform;
            GameObject podium = new("FinalPodium_StoryInteraction");
            podium.transform.position = player.position + new Vector3(7f, 0f, 6f);
            AddSceneTransitionInteraction(podium, player, "[E] Accept the Gold Medal",
                "Story_Epilogue", new[] { "final_won" }, "epilogue_started", 5f);
            AddWorldMarker(podium, "Accept Gold Medal", new[] { "final_won" },
                "epilogue_started", 3.5f, false);
            CreateMotherCharacter("Mother_Memory", player.position + new Vector3(5f, 0f, 7f),
                Quaternion.Euler(0f, 210f, 0f), player);
            AddEstablishingShot(flow, "Final Stadium Cinemachine Shot", player.position + new Vector3(-10f, 6f, -12f),
                player.position + new Vector3(0f, 1.5f, 14f), runController, "final_cutscene_complete", 5f);
            EditorSceneManager.SaveScene(scene, FinalStadiumScenePath);
        }

        private static void CreateEpilogueChapter()
        {
            DialogueData opening = CreateDialogue(
                Root + "/Dialogue/Epilogue_Opening.asset", "epilogue_intro_complete",
                new DialogueLine { speaker = "Athlete", text = "The stadium is quiet now. Home is where the promise began." });
            DialogueData stayedReflection = CreateDialogue(
                Root + "/Dialogue/Epilogue_Stayed.asset", "epilogue_reflection_complete",
                new DialogueLine { speaker = "Athlete", text = "I remember holding her hand, not the hours I missed at training. That choice steadied me in the final." });
            DialogueData trainedReflection = CreateDialogue(
                Root + "/Dialogue/Epilogue_Trained.asset", "epilogue_reflection_complete",
                new DialogueLine { speaker = "Athlete", text = "I remember leaving because she asked me to. The guilt followed me, but so did her trust." });
            DialogueData medalDialogue = CreateDialogue(
                Root + "/Dialogue/Epilogue_Medal.asset", "story_complete",
                new DialogueLine { speaker = "Athlete", text = "You never missed a tournament, Mom. This time, I brought the tournament home to you." },
                new DialogueLine { speaker = "Athlete", text = "The gold hangs beside her photograph. The final approach is over; her voice remains." });

            ObjectiveData returnObjective = CreateObjective(
                Root + "/Data/Objective_Epilogue_Return.asset", "epilogue_return", "Story Complete",
                "Use the front door to return to the main menu.", "returned_to_menu", null);
            ObjectiveData medalObjective = CreateObjective(
                Root + "/Data/Objective_Epilogue_Medal.asset", "epilogue_medal", "For Mother",
                "Place the gold medal beside Mother's photograph.", "story_complete", returnObjective);
            ObjectiveData reflectionObjective = CreateObjective(
                Root + "/Data/Objective_Epilogue_Reflection.asset", "epilogue_reflection", "What Remains",
                "Listen to how your hospital decision shaped the memory.", "epilogue_reflection_complete", medalObjective);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Material wall = GetOrCreateMaterial("Epilogue_Wall", new Color(0.49f, 0.42f, 0.34f));
            Material floor = GetOrCreateMaterial("Epilogue_Floor", new Color(0.16f, 0.10f, 0.07f));
            CreateCube("EpilogueFloor", new Vector3(0f, -0.1f, 0f), new Vector3(10f, 0.2f, 8f), floor);
            CreateCube("EpilogueWall", new Vector3(0f, 1.5f, 4f), new Vector3(10f, 3f, 0.2f), wall);
            CreateFittedAsset(PolyHavenModels + "/sofa_02/sofa_02_1k.fbx", "EpilogueSofa",
                new Vector3(-2.8f, 0f, 2.7f), new Vector3(2.8f, 1.05f, 1.2f), Quaternion.Euler(0f, 180f, 0f));
            CreateFittedAsset(PolyHavenModels + "/dining_table/dining_table_1k.fbx", "MemoryTable",
                new Vector3(2f, 0f, 2.4f), new Vector3(2.2f, 0.9f, 1.3f), Quaternion.identity);
            GameObject photo = CreateFittedAsset(
                PolyHavenModels + "/standing_picture_frame_01/standing_picture_frame_01_1k.fbx",
                "MotherPhoto", new Vector3(2f, 0.92f, 2.5f), new Vector3(0.8f, 0.7f, 0.18f), Quaternion.Euler(0f, 180f, 0f));
            Material gold = GetOrCreateMaterial("GoldMedal_Material", new Color(0.94f, 0.68f, 0.12f));
            GameObject medal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            medal.name = "GoldMedal";
            medal.transform.SetPositionAndRotation(new Vector3(1.55f, 0.96f, 2.4f), Quaternion.Euler(90f, 0f, 0f));
            medal.transform.localScale = new Vector3(0.22f, 0.035f, 0.22f);
            medal.GetComponent<Renderer>().sharedMaterial = gold;

            GameObject player = CreateNarrativePlayer("EpilogueFollowCamera", new Vector3(0f, 0.05f, -2.8f));
            Behaviour playerController = player.GetComponent("ThirdPersonController") as Behaviour;
            CreateStoryLight("Epilogue Directional Light", LightType.Directional,
                new Color(1f, 0.76f, 0.55f), 0.45f, new Vector3(46f, -30f, 0f), Vector3.zero);
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            GameObject flow = new("EpilogueStoryFlow");
            StorySceneEntry entry = flow.AddComponent<StorySceneEntry>();
            entry.ConfigureEntry("epilogue_entered", opening, reflectionObjective);
            EditorUtility.SetDirty(entry);
            NarrativeInputGate inputGate = flow.AddComponent<NarrativeInputGate>();
            if (playerController != null)
                SetObjectArray(inputGate, "gameplayBehaviours", new Object[] { playerController });
            StoryConditionalDialogue stayedBeat = flow.AddComponent<StoryConditionalDialogue>();
            stayedBeat.ConfigureBeat(stayedReflection,
                new[] { "epilogue_intro_complete", "choice_stayed_with_mother" }, "epilogue_reflection_complete");
            EditorUtility.SetDirty(stayedBeat);
            StoryConditionalDialogue trainedBeat = flow.AddComponent<StoryConditionalDialogue>();
            trainedBeat.ConfigureBeat(trainedReflection,
                new[] { "epilogue_intro_complete", "choice_trained_for_mother" }, "epilogue_reflection_complete");
            EditorUtility.SetDirty(trainedBeat);
            AddDialogueInteraction(medal, player.transform, "[E] Place Medal by Mother's Photo", medalDialogue,
                new[] { "epilogue_reflection_complete" }, "story_complete", 4.5f);
            AddWorldMarker(photo, "Place the Gold Medal", new[] { "epilogue_reflection_complete" },
                "story_complete", 2f, false);

            GameObject exit = CreateCube("EpilogueFrontDoor", new Vector3(0f, 1.25f, 3.85f),
                new Vector3(1.4f, 2.5f, 0.16f), GetOrCreateMaterial("Epilogue_Door", new Color(0.12f, 0.22f, 0.28f)));
            AddSceneTransitionInteraction(exit, player.transform, "[E] Return to Main Menu", "MainMenu",
                new[] { "story_complete" }, "returned_to_menu", 4.5f);
            AddWorldMarker(exit, "Return to Main Menu", new[] { "story_complete" },
                "returned_to_menu", 2.8f, false);
            AddEstablishingShot(flow, "Epilogue Cinemachine Shot", new Vector3(-4.5f, 3.2f, -4.5f),
                new Vector3(1.4f, 1.0f, 2.4f), playerController, "epilogue_cutscene_complete", 4f);
            EditorSceneManager.SaveScene(scene, EpilogueScenePath);
        }

        private static GameObject CreateNarrativePlayer(string followCameraName, Vector3 position)
        {
            GameObject player = InstantiateAsset(
                "Assets/Starter Assets/Runtime/ThirdPersonController/Prefabs/PlayerArmature.prefab", "Player");
            player.transform.SetPositionAndRotation(position, Quaternion.identity);
            player.tag = "Player";
            InstantiateAsset("Assets/Starter Assets/Runtime/ThirdPersonController/Prefabs/MainCamera.prefab", "Main Camera");
            GameObject followCamera = InstantiateAsset(
                "Assets/Starter Assets/Runtime/ThirdPersonController/Prefabs/PlayerFollowCamera.prefab", followCameraName);
            Transform cameraRoot = FindDeepChild(player.transform, "PlayerCameraRoot") ?? player.transform;
            CinemachineCamera camera = followCamera.GetComponent<CinemachineCamera>();
            if (camera != null)
                camera.Target.TrackingTarget = cameraRoot;
            return player;
        }

        private static void DisableCompetitionTutorial(GameManager gameManager)
        {
            SetBool(gameManager, "tutorialEnabled", false);
            SerializedProperty panelProperty = new SerializedObject(gameManager).FindProperty("howToPlayPanel");
            if (panelProperty?.objectReferenceValue is GameObject panel)
                panel.SetActive(false);
        }

        private static void DisableCompetitionTimer(ThrowController throwController)
        {
            SerializedObject throwObject = new(throwController);
            SerializedProperty timerProperty = throwObject.FindProperty("preparationTimer");
            PreparationTimer timer = timerProperty?.objectReferenceValue as PreparationTimer;
            if (timerProperty != null)
            {
                timerProperty.objectReferenceValue = null;
                throwObject.ApplyModifiedPropertiesWithoutUndo();
            }

            if (timer == null)
                return;

            timer.StopTimer();
            timer.enabled = false;
            if (timer.timerText != null)
                timer.timerText.gameObject.SetActive(false);
        }

        private static GameObject CreatePlacedAsset(string path, string name, Vector3 position, Quaternion rotation)
        {
            GameObject instance = InstantiateAsset(path, name);
            instance.transform.SetPositionAndRotation(position, rotation);
            return instance;
        }

        private static Light CreateStoryLight(string name, LightType type, Color color, float intensity,
            Vector3 eulerAngles, Vector3 position)
        {
            GameObject lightObject = new(name, typeof(Light));
            lightObject.transform.SetPositionAndRotation(position, Quaternion.Euler(eulerAngles));
            Light light = lightObject.GetComponent<Light>();
            light.type = type;
            light.color = color;
            light.intensity = intensity;
            if (type == LightType.Point)
                light.range = 10f;
            return light;
        }

        private static void AddSceneTransitionInteraction(GameObject target, Transform player, string prompt,
            string destinationScene, string[] requiredFlags, string flagToSet, float interactionDistance)
        {
            NarrativeTrigger trigger = target.AddComponent<NarrativeTrigger>();
            trigger.ConfigureInteraction(null, requiredFlags, flagToSet);
            EditorUtility.SetDirty(trigger);
            StorySceneTransition transition = target.AddComponent<StorySceneTransition>();
            SetString(transition, "destinationScene", destinationScene);
            SetStringArray(transition, "requiredFlags", requiredFlags);
            StoryInteractable interactable = target.AddComponent<StoryInteractable>();
            Configure(interactable, new Dictionary<string, Object>
            {
                ["player"] = player,
                ["interactionTarget"] = target.transform,
                ["narrativeTrigger"] = trigger
            });
            SetString(interactable, "prompt", prompt);
            SetFloat(interactable, "interactionDistance", interactionDistance);
            UnityEventTools.AddPersistentListener(interactable.OnInteracted, transition.TryLoadDestination);
        }

        private static void AddEstablishingShot(GameObject host, string cameraName, Vector3 cameraPosition,
            Vector3 lookAtPosition, Behaviour gameplayBehaviour, string completionFlag, float duration)
        {
            GameObject cameraObject = new(cameraName, typeof(CinemachineCamera));
            cameraObject.transform.position = cameraPosition;
            cameraObject.transform.LookAt(lookAtPosition);
            CinemachineCamera camera = cameraObject.GetComponent<CinemachineCamera>();
            StoryCinemachineBeat beat = host.AddComponent<StoryCinemachineBeat>();
            Configure(beat, new Dictionary<string, Object> { ["cinematicCamera"] = camera });
            if (gameplayBehaviour != null)
                SetObjectArray(beat, "gameplayBehavioursToDisable", new Object[] { gameplayBehaviour });
            SetString(beat, "completionFlag", completionFlag);
            SetFloat(beat, "duration", duration);
        }

        private static void AddTaskInteraction(GameObject target, Transform player, string prompt, string markerLabel,
            string flag, DialogueData dialogue, float markerHeight)
        {
            NarrativeTrigger trigger = target.AddComponent<NarrativeTrigger>();
            trigger.ConfigureInteraction(dialogue, System.Array.Empty<string>(), flag);
            EditorUtility.SetDirty(trigger);

            StoryInteractable interactable = target.AddComponent<StoryInteractable>();
            Configure(interactable, new Dictionary<string, Object>
            {
                ["player"] = player,
                ["narrativeTrigger"] = trigger
            });
            SetString(interactable, "prompt", prompt);
            AddWorldMarker(target, markerLabel, new[] { "home_intro_complete" }, flag, markerHeight, false);
        }

        private static void AddWorldMarker(GameObject target, string label, string[] requiredFlags,
            string completionFlag, float height, bool optional)
        {
            StoryWorldMarker marker = target.AddComponent<StoryWorldMarker>();
            SetString(marker, "label", label);
            SetStringArray(marker, "requiredFlags", requiredFlags);
            SetString(marker, "completionFlag", completionFlag);
            SetFloat(marker, "markerHeight", height);
            SetBool(marker, "optional", optional);
        }

        private static void AddDialogueInteraction(GameObject target, Transform player, string prompt,
            DialogueData dialogue, string[] requiredFlags, string flagToSet, float interactionDistance = 4.5f)
        {
            GameObject interactionHost = new(target.name + "_StoryInteraction");
            interactionHost.transform.position = target.transform.position;

            NarrativeTrigger trigger = interactionHost.AddComponent<NarrativeTrigger>();
            trigger.ConfigureInteraction(dialogue, requiredFlags, flagToSet);
            EditorUtility.SetDirty(trigger);

            StoryInteractable interactable = interactionHost.AddComponent<StoryInteractable>();
            Configure(interactable, new Dictionary<string, Object>
            {
                ["player"] = player,
                ["interactionTarget"] = target.transform,
                ["narrativeTrigger"] = trigger
            });
            SetString(interactable, "prompt", prompt);
            SetFloat(interactable, "interactionDistance", interactionDistance);
        }

        private static DialogueData CreateDialogue(string path, string completionFlag, params DialogueLine[] lines)
        {
            DialogueData asset = AssetDatabase.LoadAssetAtPath<DialogueData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<DialogueData>();
                AssetDatabase.CreateAsset(asset, path);
            }
            asset.lines = lines;
            asset.choices = System.Array.Empty<DialogueChoice>();
            asset.flagToSetWhenFinished = completionFlag;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static ObjectiveData CreateObjective(string path, string id, string title, string description,
            string completionFlag, ObjectiveData next)
        {
            ObjectiveData asset = AssetDatabase.LoadAssetAtPath<ObjectiveData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<ObjectiveData>();
                AssetDatabase.CreateAsset(asset, path);
            }
            asset.objectiveId = id;
            asset.title = title;
            asset.description = description;
            asset.completionFlag = completionFlag;
            asset.nextObjective = next;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static Material GetOrCreateMaterial(string name, Color color)
        {
            string path = Root + "/Materials/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                material = new Material(shader) { name = name };
                AssetDatabase.CreateAsset(material, path);
            }
            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static GameObject CreateCube(string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.SetPositionAndRotation(position, Quaternion.identity);
            cube.transform.localScale = scale;
            if (material != null)
                cube.GetComponent<Renderer>().sharedMaterial = material;
            return cube;
        }

        private static GameObject CreateCube(string name, Vector3 position, Vector3 scale, Color color, Material ignored)
        {
            Material material = GetOrCreateMaterial(name + "_Material", color);
            return CreateCube(name, position, scale, material);
        }

        private static GameObject InstantiateAsset(string path, string name)
        {
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (asset == null)
                throw new System.IO.FileNotFoundException("Required Unity asset is missing.", path);
            GameObject instance = PrefabUtility.InstantiatePrefab(asset) as GameObject;
            instance.name = name;
            return instance;
        }

        private static GameObject CreateMotherCharacter(string name, Vector3 floorPosition, Quaternion rotation,
            Transform heightReference = null)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(RealisticMotherPrefabPath) != null)
            {
                GameObject mother = CreateCharacterAtHeight(RealisticMotherPrefabPath, name, floorPosition, 1.67f,
                    rotation);
                MatchCharacterHeight(mother, heightReference, floorPosition, 0.96f);
                ApplyUrpMotherMaterials(mother);
                return mother;
            }

            GameObject fallback = InstantiateAsset(LegacyMotherModelPath, name);
            fallback.transform.SetPositionAndRotation(floorPosition + Vector3.up * 0.85f, rotation);
            return fallback;
        }

        private static void MatchCharacterHeight(GameObject character, Transform reference, Vector3 floorPosition,
            float heightRatio)
        {
            if (reference == null || !TryGetRendererBounds(character.transform, out Bounds characterBounds) ||
                !TryGetRendererBounds(reference, out Bounds referenceBounds))
                return;

            float targetHeight = referenceBounds.size.y * heightRatio;
            if (targetHeight <= 0.01f || characterBounds.size.y <= 0.01f)
                return;

            character.transform.localScale *= targetHeight / characterBounds.size.y;
            TryGetRendererBounds(character.transform, out characterBounds);
            character.transform.position += new Vector3(floorPosition.x - characterBounds.center.x,
                floorPosition.y - characterBounds.min.y, floorPosition.z - characterBounds.center.z);
        }

        private static bool TryGetRendererBounds(Transform root, out Bounds bounds)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
            {
                bounds = default;
                return false;
            }

            bounds = renderers[0].bounds;
            for (int index = 1; index < renderers.Length; index++)
                bounds.Encapsulate(renderers[index].bounds);
            return true;
        }

        private static GameObject CreateDisplayJavelin(string name, Vector3 position, Quaternion rotation,
            Transform sizeReference)
        {
            GameObject javelin = CreateFittedAsset(JavelinPrefabPath, name, position,
                new Vector3(0.12f, 0.12f, 2.25f), rotation);
            MatchPropLength(javelin, sizeReference, position, 1.35f);

            Rigidbody rigidbody = javelin.GetComponent<Rigidbody>();
            if (rigidbody != null)
                Object.DestroyImmediate(rigidbody);
            JavelinController controller = javelin.GetComponent<JavelinController>();
            if (controller != null)
                Object.DestroyImmediate(controller);
            Collider collider = javelin.GetComponent<Collider>();
            if (collider != null)
                collider.enabled = false;

            return javelin;
        }

        private static void MatchPropLength(GameObject prop, Transform reference, Vector3 placement,
            float referenceHeightMultiplier)
        {
            if (reference == null || !TryGetRendererBounds(prop.transform, out Bounds propBounds) ||
                !TryGetRendererBounds(reference, out Bounds referenceBounds))
                return;

            float currentLength = Mathf.Max(propBounds.size.x, propBounds.size.y, propBounds.size.z);
            float targetLength = referenceBounds.size.y * referenceHeightMultiplier;
            if (currentLength <= 0.01f || targetLength <= 0.01f)
                return;

            prop.transform.localScale *= targetLength / currentLength;
            TryGetRendererBounds(prop.transform, out propBounds);
            prop.transform.position += new Vector3(placement.x - propBounds.center.x,
                placement.y - propBounds.min.y, placement.z - propBounds.center.z);
        }

        private static void ApplyUrpMotherMaterials(GameObject character)
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null)
                return;

            foreach (Renderer renderer in character.GetComponentsInChildren<Renderer>(true))
            {
                Material[] converted = renderer.sharedMaterials;
                for (int index = 0; index < converted.Length; index++)
                {
                    Material source = converted[index];
                    if (source == null)
                        continue;

                    string safeName = source.name.Replace(" (Instance)", string.Empty).Replace(" ", "_");
                    string convertedPath = Root + "/Materials/Mother_" + safeName + "_URP.mat";
                    Material target = AssetDatabase.LoadAssetAtPath<Material>(convertedPath);
                    if (target == null)
                    {
                        target = new Material(urpLit) { name = "Mother_" + safeName + "_URP" };
                        AssetDatabase.CreateAsset(target, convertedPath);
                    }
                    else
                    {
                        target.shader = urpLit;
                    }

                    Texture baseMap = source.HasProperty("_MainTex") ? source.GetTexture("_MainTex") : null;
                    if (baseMap != null)
                        target.SetTexture("_BaseMap", baseMap);
                    if (source.HasProperty("_Color"))
                        target.SetColor("_BaseColor", source.GetColor("_Color"));

                    Texture normalMap = source.HasProperty("_BumpMap") ? source.GetTexture("_BumpMap") : null;
                    if (normalMap != null)
                    {
                        target.SetTexture("_BumpMap", normalMap);
                        target.EnableKeyword("_NORMALMAP");
                    }

                    bool alphaCutout = safeName.ToLowerInvariant().Contains("hair") ||
                        safeName.ToLowerInvariant().Contains("eyelah");
                    target.SetFloat("_AlphaClip", alphaCutout ? 1f : 0f);
                    if (alphaCutout)
                    {
                        target.SetFloat("_Cutoff", 0.35f);
                        target.EnableKeyword("_ALPHATEST_ON");
                        target.renderQueue = 2450;
                    }
                    else
                    {
                        target.DisableKeyword("_ALPHATEST_ON");
                        target.renderQueue = -1;
                    }

                    EditorUtility.SetDirty(target);
                    converted[index] = target;
                }
                renderer.sharedMaterials = converted;
            }
        }

        private static GameObject CreateCharacterAtHeight(string path, string name, Vector3 floorPosition,
            float targetHeight, Quaternion rotation)
        {
            GameObject instance = InstantiateAsset(path, name);
            instance.transform.SetPositionAndRotation(Vector3.zero, rotation);

            Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
                return instance;

            Bounds bounds = renderers[0].bounds;
            for (int index = 1; index < renderers.Length; index++)
                bounds.Encapsulate(renderers[index].bounds);

            float scale = targetHeight / Mathf.Max(bounds.size.y, 0.001f);
            instance.transform.localScale *= scale;

            bounds = renderers[0].bounds;
            for (int index = 1; index < renderers.Length; index++)
                bounds.Encapsulate(renderers[index].bounds);
            instance.transform.position += new Vector3(floorPosition.x - bounds.center.x,
                floorPosition.y - bounds.min.y, floorPosition.z - bounds.center.z);
            return instance;
        }

        private static GameObject CreateFittedAsset(string path, string name, Vector3 floorPosition,
            Vector3 targetSize, Quaternion rotation)
        {
            GameObject instance = InstantiateAsset(path, name);
            instance.transform.SetPositionAndRotation(Vector3.zero, rotation);

            Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
                return instance;

            Bounds bounds = renderers[0].bounds;
            for (int index = 1; index < renderers.Length; index++)
                bounds.Encapsulate(renderers[index].bounds);

            Vector3 size = bounds.size;
            float uniformScale = Mathf.Min(
                targetSize.x / Mathf.Max(size.x, 0.001f),
                targetSize.y / Mathf.Max(size.y, 0.001f),
                targetSize.z / Mathf.Max(size.z, 0.001f));
            instance.transform.localScale *= uniformScale;

            bounds = renderers[0].bounds;
            for (int index = 1; index < renderers.Length; index++)
                bounds.Encapsulate(renderers[index].bounds);
            Vector3 offsetToFloor = new(floorPosition.x - bounds.center.x, floorPosition.y - bounds.min.y,
                floorPosition.z - bounds.center.z);
            instance.transform.position += offsetToFloor;
            return instance;
        }

        private static Transform FindDeepChild(Transform parent, string name)
        {
            foreach (Transform child in parent)
            {
                if (child.name == name)
                    return child;
                Transform result = FindDeepChild(child, name);
                if (result != null)
                    return result;
            }
            return null;
        }

        private static void PrependStoryScenesToBuildSettings()
        {
            List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes
                .Where(scene => scene.path != MainMenuScenePath && scene.path != HomeScenePath &&
                    scene.path != TrainingPrepScenePath && scene.path != TrainingStadiumScenePath &&
                    scene.path != HospitalScenePath && scene.path != FinalStadiumScenePath &&
                    scene.path != EpilogueScenePath)
                .ToList();
            scenes.Insert(0, new EditorBuildSettingsScene(EpilogueScenePath, true));
            scenes.Insert(0, new EditorBuildSettingsScene(FinalStadiumScenePath, true));
            scenes.Insert(0, new EditorBuildSettingsScene(HospitalScenePath, true));
            scenes.Insert(0, new EditorBuildSettingsScene(TrainingStadiumScenePath, true));
            scenes.Insert(0, new EditorBuildSettingsScene(TrainingPrepScenePath, true));
            scenes.Insert(0, new EditorBuildSettingsScene(HomeScenePath, true));
            scenes.Insert(0, new EditorBuildSettingsScene(MainMenuScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static GameObject CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            Image image = CreateImage(name, parent, color);
            SetAnchors(image.rectTransform, anchorMin, anchorMax);
            return image.gameObject;
        }

        private static Image CreateImage(string name, Transform parent, Color color)
        {
            GameObject gameObject = new(name, typeof(RectTransform), typeof(Image));
            gameObject.transform.SetParent(parent, false);
            Image image = gameObject.GetComponent<Image>();
            image.color = color;
            return image;
        }

        private static TMP_Text CreateText(string name, Transform parent, string text, float size, FontStyles style)
        {
            GameObject gameObject = new(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            gameObject.transform.SetParent(parent, false);
            TMP_Text label = gameObject.GetComponent<TMP_Text>();
            label.text = text;
            label.fontSize = size;
            label.fontStyle = style;
            label.color = Color.white;
            label.textWrappingMode = TextWrappingModes.Normal;
            return label;
        }

        private static GameObject CreateButtonObject(string name, string label)
        {
            GameObject buttonObject = new(name, typeof(RectTransform), typeof(Image), typeof(Button));
            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.08f, 0.18f, 0.28f, 0.96f);

            TMP_Text text = CreateText("Label", buttonObject.transform, label, 26f, FontStyles.Bold);
            SetAnchors(text.rectTransform, Vector2.zero, Vector2.one);
            text.alignment = TextAlignmentOptions.Center;
            return buttonObject;
        }

        private static void SetAnchors(RectTransform rect, Vector2 min, Vector2 max)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void Configure(Object target, Dictionary<string, Object> references)
        {
            SerializedObject serializedObject = new(target);
            foreach ((string propertyName, Object value) in references)
            {
                SerializedProperty property = serializedObject.FindProperty(propertyName);
                if (property == null)
                    Debug.LogError($"Missing serialized property '{propertyName}' on {target.name}.");
                else
                    property.objectReferenceValue = value;
            }
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetString(Object target, string propertyName, string value)
        {
            SerializedObject serializedObject = new(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property == null)
                Debug.LogError($"Missing serialized property '{propertyName}' on {target.name}.");
            else
                property.stringValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetStringArray(Object target, string propertyName, string[] values)
        {
            SerializedObject serializedObject = new(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property == null)
            {
                Debug.LogError($"Missing serialized property '{propertyName}' on {target.name}.");
            }
            else
            {
                property.arraySize = values.Length;
                for (int index = 0; index < values.Length; index++)
                    property.GetArrayElementAtIndex(index).stringValue = values[index];
            }
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetFloat(Object target, string propertyName, float value)
        {
            SerializedObject serializedObject = new(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property == null)
                Debug.LogError($"Missing serialized property '{propertyName}' on {target.name}.");
            else
                property.floatValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetBool(Object target, string propertyName, bool value)
        {
            SerializedObject serializedObject = new(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property == null)
                Debug.LogError($"Missing serialized property '{propertyName}' on {target.name}.");
            else
                property.boolValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetObjectArray(Object target, string propertyName, Object[] values)
        {
            SerializedObject serializedObject = new(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property == null)
            {
                Debug.LogError($"Missing serialized property '{propertyName}' on {target.name}.");
            }
            else
            {
                property.arraySize = values.Length;
                for (int index = 0; index < values.Length; index++)
                    property.GetArrayElementAtIndex(index).objectReferenceValue = values[index];
            }
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
#endif
