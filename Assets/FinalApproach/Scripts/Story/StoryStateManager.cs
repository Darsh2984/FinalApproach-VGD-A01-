using System.Collections.Generic;
using UnityEngine;

// ==================================================
// STORY STATE MANAGER
// One persistent record of the story's progress.
// Triggers, NPCs and pickups SET flags here; gates,
// objectives and the stadium ending READ them.
// DontDestroyOnLoad keeps the story alive across scenes.
// ==================================================
public class StoryStateManager : MonoBehaviour
{
    public static StoryStateManager Instance { get; private set; }

    // Boolean story flags: talkedToMom, bagPacked, stayedWithMom...
    private readonly HashSet<string> flags = new HashSet<string>();

    // Integer counters: bagItems, attemptsCompleted...
    private readonly Dictionary<string, int> counters = new Dictionary<string, int>();

    // Fired the moment a flag is set. ObjectiveManager and
    // StadiumStoryHook subscribe to react immediately.
    public event System.Action<string> OnFlagSet;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // The content builder parents this object under a scene root. Unity only
        // allows root GameObjects to survive a scene change, so detach it first.
        transform.SetParent(null, true);
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // Setting the same flag twice does nothing (no replayed beats).
    public void SetFlag(string flag)
    {
        if (string.IsNullOrEmpty(flag)) return;

        if (flags.Add(flag))
        {
            Debug.Log("[Story] Flag set: " + flag);
            OnFlagSet?.Invoke(flag);
        }
    }

    public bool HasFlag(string flag)
    {
        return flags.Contains(flag);
    }

    public int AddToCounter(string key, int amount = 1)
    {
        counters.TryGetValue(key, out int value);
        counters[key] = value + amount;
        OnFlagSet?.Invoke(key);
        return counters[key];
    }

    public int GetCounter(string key)
    {
        counters.TryGetValue(key, out int value);
        return value;
    }

    // Full reset used by Restart so no flags leak into a new run.
    public static void ResetStory()
    {
        if (Instance != null)
        {
            Destroy(Instance.gameObject);
            Instance = null;
        }
    }
}
