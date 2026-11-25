using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// ==================================================
// DIALOGUE MANAGER
// Shows a conversation one line at a time with a typewriter
// effect, offers choice buttons when the story branches, and
// sets story flags when a conversation or choice finishes.
// The UI panel is built and wired by StoryBootstrapper.
// ==================================================
public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [Header("UI References (wired by StoryBootstrapper)")]
    public GameObject dialoguePanel;
    public TMP_Text speakerNameText;
    public TMP_Text bodyText;
    public Button nextButton;
    public GameObject choiceButtonPrefab;
    public Transform choiceContainer;

    [Header("Typing")]
    public float charactersPerSecond = 45f;

    private DialogueData current;
    private int lineIndex;
    private bool typing;
    private Coroutine typingRoutine;

    public bool IsOpen => dialoguePanel != null && dialoguePanel.activeSelf;

    // Fired when a whole conversation ends.
    public event System.Action<DialogueData> OnDialogueFinished;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void StartDialogue(DialogueData data)
    {
        if (data == null || data.lines == null || data.lines.Length == 0) return;

        current = data;
        lineIndex = 0;
        dialoguePanel.SetActive(true);
        nextButton.gameObject.SetActive(true);
        ClearChoices();
        ShowLine();

        // Freeze the player while talking (SimplePlayerWalker reads this).
        if (SimplePlayerWalker.Instance != null)
            SimplePlayerWalker.Instance.Freeze(true);
    }

    private void ShowLine()
    {
        DialogueData.DialogueLine line = current.lines[lineIndex];
        speakerNameText.text = line.speaker;

        if (typingRoutine != null) StopCoroutine(typingRoutine);
        typingRoutine = StartCoroutine(TypeLine(line.text));
    }

    private IEnumerator TypeLine(string text)
    {
        typing = true;
        bodyText.text = "";

        foreach (char c in text)
        {
            bodyText.text += c;
            yield return new WaitForSeconds(1f / charactersPerSecond);
        }

        typing = false;
    }

    public void Advance()
    {
        if (current == null) return;

        // First press while typing reveals the whole line.
        if (typing)
        {
            StopCoroutine(typingRoutine);
            bodyText.text = current.lines[lineIndex].text;
            typing = false;
            return;
        }

        lineIndex++;

        if (lineIndex < current.lines.Length)
        {
            ShowLine();
        }
        else if (current.choices != null && current.choices.Length > 0)
        {
            ShowChoices();
        }
        else
        {
            EndDialogue();
        }
    }

    private void ShowChoices()
    {
        nextButton.gameObject.SetActive(false);

        foreach (DialogueData.DialogueChoice choice in current.choices)
        {
            GameObject buttonObject =
                Instantiate(choiceButtonPrefab, choiceContainer);
            buttonObject.GetComponentInChildren<TMP_Text>().text =
                choice.choiceText;
            DialogueData.DialogueChoice captured = choice;
            buttonObject.GetComponent<Button>().onClick.AddListener(
                () => Choose(captured));
        }
    }

    private void Choose(DialogueData.DialogueChoice choice)
    {
        if (!string.IsNullOrEmpty(choice.flagToSet))
            StoryStateManager.Instance.SetFlag(choice.flagToSet);

        if (!string.IsNullOrEmpty(choice.objectiveOnChoose) &&
            ObjectiveManager.Instance != null)
            ObjectiveManager.Instance.SetObjective(choice.objectiveOnChoose);

        ClearChoices();

        if (choice.nextDialogue != null)
            StartDialogue(choice.nextDialogue);
        else
            EndDialogue();
    }

    private void EndDialogue()
    {
        if (!string.IsNullOrEmpty(current.flagToSetWhenFinished))
            StoryStateManager.Instance.SetFlag(current.flagToSetWhenFinished);

        dialoguePanel.SetActive(false);
        DialogueData finished = current;
        current = null;

        if (SimplePlayerWalker.Instance != null)
            SimplePlayerWalker.Instance.Freeze(false);

        OnDialogueFinished?.Invoke(finished);
    }

    private void ClearChoices()
    {
        foreach (Transform child in choiceContainer)
            Destroy(child.gameObject);
    }

    private void Update()
    {
        if (IsOpen && nextButton.gameObject.activeSelf &&
            (Input.GetKeyDown(KeyCode.E) ||
             Input.GetKeyDown(KeyCode.Space) ||
             Input.GetKeyDown(KeyCode.Return)))
        {
            Advance();
        }
    }
}
