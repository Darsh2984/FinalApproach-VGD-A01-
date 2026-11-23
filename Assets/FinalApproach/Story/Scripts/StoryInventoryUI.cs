using System.Text;
using TMPro;
using UnityEngine;

namespace FinalApproach.Story
{
    /// <summary>
    /// Compact narrative inventory view. It intentionally presents descriptions as
    /// lore rather than introducing a combat or equipment inventory system.
    /// </summary>
    public sealed class StoryInventoryUI : MonoBehaviour
    {
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private TMP_Text contentsText;
        [SerializeField] private KeyCode toggleKey = KeyCode.I;

        private void Start()
        {
            if (inventoryPanel != null)
                inventoryPanel.SetActive(false);
        }

        private void OnEnable()
        {
            if (StoryInventoryManager.Instance != null)
                StoryInventoryManager.Instance.OnItemAdded += HandleInventoryChanged;
        }

        private void OnDisable()
        {
            if (StoryInventoryManager.Instance != null)
                StoryInventoryManager.Instance.OnItemAdded -= HandleInventoryChanged;
        }

        private void Update()
        {
            if (Input.GetKeyDown(toggleKey))
                ToggleInventory();
        }

        public void ToggleInventory()
        {
            if (inventoryPanel == null)
                return;

            bool shouldOpen = !inventoryPanel.activeSelf;
            inventoryPanel.SetActive(shouldOpen);
            if (shouldOpen)
                RefreshContents();
        }

        private void HandleInventoryChanged(StoryInventoryItemData item)
        {
            if (inventoryPanel != null && inventoryPanel.activeSelf)
                RefreshContents();
        }

        private void RefreshContents()
        {
            if (contentsText == null)
                return;

            StoryInventoryManager inventory = StoryInventoryManager.Instance;
            if (inventory == null)
            {
                contentsText.text = "No story inventory is available.";
                return;
            }

            StringBuilder builder = new();
            foreach (StoryInventoryItemData item in inventory.Items)
            {
                if (builder.Length > 0)
                    builder.AppendLine().AppendLine();

                builder.Append("<b>").Append(item.displayName).AppendLine("</b>");
                builder.Append(item.description);
            }

            contentsText.text = builder.Length == 0
                ? "Important story items will appear here."
                : builder.ToString();
        }
    }
}
