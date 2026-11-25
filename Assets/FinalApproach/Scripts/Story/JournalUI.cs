using System.Collections.Generic;
using UnityEngine;
using TMPro;

// ==================================================
// JOURNAL UI (codex)
// A running record of everything the story has shown the
// player: Mom's note, the doctor's words, found items.
// Toggled with Tab. The panel is built by StoryBootstrapper.
// ==================================================
public class JournalUI : MonoBehaviour
{
    public static JournalUI Instance { get; private set; }

    [Header("UI (wired by StoryBootstrapper)")]
    public GameObject journalPanel;
    public TMP_Text entriesText;

    private readonly List<string> entries = new List<string>();

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void AddEntry(string title, string body)
    {
        entries.Add("<b>" + title + "</b>\n" + body);
        Refresh();
        Debug.Log("[Journal] New entry: " + title);
    }

    private void Refresh()
    {
        if (entriesText != null)
            entriesText.text = string.Join("\n\n", entries);
    }

    private void Update()
    {
        if (journalPanel == null) return;

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            bool dialogueOpen = DialogueManager.Instance != null &&
                                DialogueManager.Instance.IsOpen;

            // Never stack the journal over an open conversation.
            if (!journalPanel.activeSelf && dialogueOpen) return;

            bool show = !journalPanel.activeSelf;
            journalPanel.SetActive(show);

            // Closing the journal must not unfreeze the player
            // while a dialogue is still open underneath.
            if (SimplePlayerWalker.Instance != null)
                SimplePlayerWalker.Instance.Freeze(show || dialogueOpen);
        }
    }
}
