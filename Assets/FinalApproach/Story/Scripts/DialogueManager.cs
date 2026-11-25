using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FinalApproach.Story
{
    /// <summary>
    /// Presents DialogueData through a reusable TextMeshPro UI. It supports portraits,
    /// typewriter text and choices while keeping gameplay scripts independent of UI.
    /// </summary>
    public sealed class DialogueManager : MonoBehaviour
    {
        public static DialogueManager Instance { get; private set; }

        [Header("Dialogue UI")]
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private TMP_Text speakerText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private Image portraitImage;
        [SerializeField] private Button nextButton;
        [SerializeField] private Transform choicesRoot;
        [SerializeField] private Button choiceButtonPrefab;

        [Header("Presentation")]
        [SerializeField, Min(0f)] private float charactersPerSecond = 45f;
        [SerializeField] private KeyCode advanceKey = KeyCode.Return;
        [SerializeField] private Behaviour[] gameplayBehavioursToDisable = Array.Empty<Behaviour>();

        private readonly List<Button> spawnedChoiceButtons = new();
        private DialogueData currentDialogue;
        private int currentLineIndex;
        private Coroutine typingRoutine;
        private bool lineIsTyping;
        private CursorLockMode previousCursorLockMode;
        private bool previousCursorVisible;

        public bool IsOpen => dialoguePanel != null && dialoguePanel.activeSelf;

        public event Action<DialogueData> OnDialogueStarted;
        public event Action<DialogueData> OnDialogueFinished;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if (dialoguePanel != null)
                dialoguePanel.SetActive(false);
        }

        private void OnEnable()
        {
            if (nextButton != null)
                nextButton.onClick.AddListener(Advance);
        }

        private void OnDisable()
        {
            if (nextButton != null)
                nextButton.onClick.RemoveListener(Advance);
        }

        private void Update()
        {
            if (IsOpen && spawnedChoiceButtons.Count == 0 &&
                (Input.GetKeyDown(advanceKey) || Input.GetKeyDown(KeyCode.E)))
                Advance();

            if (!IsOpen || spawnedChoiceButtons.Count == 0)
                return;

            if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
                spawnedChoiceButtons[0].onClick.Invoke();
            else if (spawnedChoiceButtons.Count > 1 &&
                (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)))
                spawnedChoiceButtons[1].onClick.Invoke();
        }

        public void StartDialogue(DialogueData dialogue)
        {
            if (dialogue == null || dialogue.lines == null || dialogue.lines.Length == 0)
            {
                Debug.LogWarning("DialogueManager: Cannot start empty dialogue data.");
                return;
            }

            bool wasAlreadyOpen = IsOpen;
            currentDialogue = dialogue;
            currentLineIndex = 0;
            ClearChoices();
            SetGameplayEnabled(false);
            if (!wasAlreadyOpen)
            {
                previousCursorLockMode = Cursor.lockState;
                previousCursorVisible = Cursor.visible;
            }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            dialoguePanel.SetActive(true);
            nextButton.gameObject.SetActive(true);
            ShowCurrentLine();
            OnDialogueStarted?.Invoke(currentDialogue);
        }

        public void Advance()
        {
            if (!IsOpen || currentDialogue == null)
                return;

            if (lineIsTyping)
            {
                FinishTypingImmediately();
                return;
            }

            currentLineIndex++;
            if (currentLineIndex < currentDialogue.lines.Length)
            {
                ShowCurrentLine();
                return;
            }

            if (BuildChoices())
                return;

            FinishDialogue();
        }

        private void ShowCurrentLine()
        {
            DialogueLine line = currentDialogue.lines[currentLineIndex];
            speakerText.text = line.speaker;

            if (portraitImage != null)
            {
                portraitImage.sprite = line.portrait;
                portraitImage.gameObject.SetActive(line.portrait != null);
            }

            if (typingRoutine != null)
                StopCoroutine(typingRoutine);

            typingRoutine = StartCoroutine(TypeLine(line.text ?? string.Empty));
        }

        private IEnumerator TypeLine(string text)
        {
            lineIsTyping = true;
            bodyText.text = text;
            bodyText.maxVisibleCharacters = 0;
            bodyText.ForceMeshUpdate();

            int totalCharacters = bodyText.textInfo.characterCount;
            if (charactersPerSecond <= 0f)
            {
                bodyText.maxVisibleCharacters = totalCharacters;
                lineIsTyping = false;
                yield break;
            }

            float visibleCharacters = 0f;
            while (bodyText.maxVisibleCharacters < totalCharacters)
            {
                visibleCharacters += charactersPerSecond * Time.unscaledDeltaTime;
                bodyText.maxVisibleCharacters = Mathf.Min(totalCharacters, Mathf.FloorToInt(visibleCharacters));
                yield return null;
            }

            lineIsTyping = false;
            typingRoutine = null;
        }

        private void FinishTypingImmediately()
        {
            if (typingRoutine != null)
                StopCoroutine(typingRoutine);

            bodyText.maxVisibleCharacters = int.MaxValue;
            lineIsTyping = false;
            typingRoutine = null;
        }

        private bool BuildChoices()
        {
            DialogueChoice[] choices = currentDialogue.choices;
            if (choices == null || choices.Length == 0 || choicesRoot == null || choiceButtonPrefab == null)
                return false;

            StoryStateManager storyState = StoryStateManager.Instance;
            foreach (DialogueChoice choice in choices)
            {
                if (!string.IsNullOrWhiteSpace(choice.requiredFlag) &&
                    (storyState == null || !storyState.HasFlag(choice.requiredFlag)))
                {
                    continue;
                }

                Button button = Instantiate(choiceButtonPrefab, choicesRoot);
                TMP_Text label = button.GetComponentInChildren<TMP_Text>();
                if (label != null)
                    label.text = choice.label;

                DialogueChoice capturedChoice = choice;
                button.onClick.AddListener(() => SelectChoice(capturedChoice));
                spawnedChoiceButtons.Add(button);
            }

            if (spawnedChoiceButtons.Count == 0)
                return false;

            nextButton.gameObject.SetActive(false);
            return true;
        }

        private void SelectChoice(DialogueChoice choice)
        {
            if (!string.IsNullOrWhiteSpace(choice.flagToSet))
                StoryStateManager.Instance?.SetFlag(choice.flagToSet);

            DialogueData nextDialogue = choice.nextDialogue;
            CompleteCurrentDialogueFlag();

            if (nextDialogue != null)
                StartDialogue(nextDialogue);
            else
                FinishDialogue(false);
        }

        private void FinishDialogue(bool setCompletionFlag = true)
        {
            DialogueData finishedDialogue = currentDialogue;
            if (setCompletionFlag)
                CompleteCurrentDialogueFlag();

            ClearChoices();
            currentDialogue = null;
            dialoguePanel.SetActive(false);
            SetGameplayEnabled(true);
            Cursor.lockState = previousCursorLockMode;
            Cursor.visible = previousCursorVisible;
            OnDialogueFinished?.Invoke(finishedDialogue);
        }

        private void CompleteCurrentDialogueFlag()
        {
            if (currentDialogue != null && !string.IsNullOrWhiteSpace(currentDialogue.flagToSetWhenFinished))
                StoryStateManager.Instance?.SetFlag(currentDialogue.flagToSetWhenFinished);
        }

        private void ClearChoices()
        {
            foreach (Button button in spawnedChoiceButtons)
            {
                if (button != null)
                    Destroy(button.gameObject);
            }

            spawnedChoiceButtons.Clear();
            if (nextButton != null)
                nextButton.gameObject.SetActive(true);
        }

        private void SetGameplayEnabled(bool enabled)
        {
            foreach (Behaviour behaviour in gameplayBehavioursToDisable)
            {
                if (behaviour != null)
                    behaviour.enabled = enabled;
            }
        }
    }
}
