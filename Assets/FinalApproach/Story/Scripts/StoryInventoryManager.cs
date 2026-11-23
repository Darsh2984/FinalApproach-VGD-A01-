using System;
using System.Collections.Generic;
using UnityEngine;

namespace FinalApproach.Story
{
    /// <summary>
    /// Lightweight inventory for narrative objects such as the family photograph,
    /// training note, lucky wristband and tournament medal.
    /// </summary>
    public sealed class StoryInventoryManager : MonoBehaviour
    {
        public static StoryInventoryManager Instance { get; private set; }

        private readonly Dictionary<string, StoryInventoryItemData> items = new(StringComparer.Ordinal);

        public IEnumerable<StoryInventoryItemData> Items => items.Values;
        public event Action<StoryInventoryItemData> OnItemAdded;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public bool HasItem(string itemId)
        {
            return !string.IsNullOrWhiteSpace(itemId) && items.ContainsKey(itemId);
        }

        public bool AddItem(StoryInventoryItemData item)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.itemId))
                return false;

            if (!items.TryAdd(item.itemId, item))
                return false;

            OnItemAdded?.Invoke(item);
            return true;
        }

        public void ResetInventory()
        {
            items.Clear();
        }
    }
}
