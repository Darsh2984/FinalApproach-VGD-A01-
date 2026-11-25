using System.Collections;
using UnityEngine;
using TMPro;

// ==================================================
// STORY BOOTSTRAPPER
// Per-scene glue: guarantees the persistent story systems
// exist (even when pressing Play from a middle scene) and
// owns the shared "note" line that pickups and locked
// doors flash on the HUD. Built and wired by
// StoryContentBuilder; safe to add to any scene by hand.
// ==================================================
public class StoryBootstrapper : MonoBehaviour
{
    public static StoryBootstrapper Instance { get; private set; }

    [Header("UI (wired by StoryContentBuilder)")]
    public TMP_Text noteText;

    [Header("Settings")]
    public float noteSeconds = 3.5f;

    private Coroutine noteRoutine;

    private void Awake()
    {
        Instance = this;

        // The story record must exist in every scene.
        if (StoryStateManager.Instance == null)
        {
            GameObject stateObject = new GameObject("StoryStateManager");
            stateObject.AddComponent<StoryStateManager>();
        }
    }

    // Flash a short line on the HUD ("Mom's note is in your journal").
    public void ShowNote(string message)
    {
        if (noteText == null) return;

        if (noteRoutine != null) StopCoroutine(noteRoutine);
        noteRoutine = StartCoroutine(NoteRoutine(message));
    }

    private IEnumerator NoteRoutine(string message)
    {
        noteText.text = message;
        noteText.gameObject.SetActive(true);
        yield return new WaitForSeconds(noteSeconds);
        noteText.gameObject.SetActive(false);
    }
}
