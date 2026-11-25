using UnityEngine;

// ==================================================
// STORY ITEM PICKUP
// A collectible that carries story: the photo, the spikes,
// the water bottle. Walking over it sets a flag or bumps a
// counter, adds a journal entry, and flashes a short lore
// line. When a counter reaches counterTargetValue it also
// sets counterTargetFlag (3 bag items -> "bagPacked"), which
// is what unlocks the front door.
// Bobs and spins so it reads as interactive (Signs & Feedback).
// ==================================================
public class StoryItemPickup : MonoBehaviour
{
    [Header("Identity")]
    public string itemName = "Item";

    [Header("Story Effect")]
    public string flagToSet;
    public string counterToIncrement;
    public int counterTargetValue;
    public string counterTargetFlag;

    [Header("Lore")]
    [TextArea(2, 5)]
    public string journalEntry;

    [TextArea(1, 3)]
    public string pickupNote;

    [Header("Feel")]
    public float bobHeight = 0.15f;
    public float spinSpeed = 45f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        float bob = Mathf.Sin(Time.time * 2f) * bobHeight;
        transform.position =
            startPosition + Vector3.up * (bobHeight + bob);
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (!string.IsNullOrEmpty(flagToSet))
            StoryStateManager.Instance.SetFlag(flagToSet);

        if (!string.IsNullOrEmpty(counterToIncrement))
        {
            int value = StoryStateManager.Instance
                .AddToCounter(counterToIncrement);

            if (!string.IsNullOrEmpty(counterTargetFlag) &&
                value >= counterTargetValue)
                StoryStateManager.Instance.SetFlag(counterTargetFlag);
        }

        if (!string.IsNullOrEmpty(journalEntry) &&
            JournalUI.Instance != null)
            JournalUI.Instance.AddEntry(itemName, journalEntry);

        if (!string.IsNullOrEmpty(pickupNote) &&
            StoryBootstrapper.Instance != null)
            StoryBootstrapper.Instance.ShowNote(pickupNote);

        Destroy(gameObject);
    }
}
