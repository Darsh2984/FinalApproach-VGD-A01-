using System;
using System.Collections.Generic;
using UnityEngine;

namespace FinalApproach.Story
{
    /// <summary>
    /// Stores narrative flags across scene loads. Other systems should query this
    /// component instead of hard-coding chapter progress into individual scenes.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class StoryStateManager : MonoBehaviour
    {
        public static StoryStateManager Instance { get; private set; }

        [Header("Initial State")]
        [Tooltip("Flags applied when a new story session begins.")]
        [SerializeField] private string[] initialFlags = Array.Empty<string>();

        private readonly HashSet<string> flags = new(StringComparer.Ordinal);

        public event Action<string> OnFlagSet;
        public event Action<string> OnFlagCleared;
        public event Action OnStateReset;

        public IReadOnlyCollection<string> Flags => flags;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            ApplyInitialFlags();
        }

        public bool HasFlag(string flag)
        {
            return !string.IsNullOrWhiteSpace(flag) && flags.Contains(flag);
        }

        public bool HasAllFlags(IEnumerable<string> requiredFlags)
        {
            if (requiredFlags == null)
                return true;

            foreach (string flag in requiredFlags)
            {
                if (!string.IsNullOrWhiteSpace(flag) && !HasFlag(flag))
                    return false;
            }

            return true;
        }

        public bool SetFlag(string flag)
        {
            if (string.IsNullOrWhiteSpace(flag))
                return false;

            string normalizedFlag = flag.Trim();
            if (!flags.Add(normalizedFlag))
                return false;

            OnFlagSet?.Invoke(normalizedFlag);
            return true;
        }

        public bool ClearFlag(string flag)
        {
            if (string.IsNullOrWhiteSpace(flag))
                return false;

            string normalizedFlag = flag.Trim();
            if (!flags.Remove(normalizedFlag))
                return false;

            OnFlagCleared?.Invoke(normalizedFlag);
            return true;
        }

        public void ResetStory()
        {
            flags.Clear();
            ApplyInitialFlags();
            OnStateReset?.Invoke();
        }

        private void ApplyInitialFlags()
        {
            foreach (string flag in initialFlags)
            {
                if (!string.IsNullOrWhiteSpace(flag))
                    flags.Add(flag.Trim());
            }
        }
    }
}
