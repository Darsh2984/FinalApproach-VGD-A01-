using TMPro;
using UnityEngine;

namespace FinalApproach.Story
{
    public sealed class StoryInteractionUI : MonoBehaviour
    {
        public static StoryInteractionUI Instance { get; private set; }

        [SerializeField] private GameObject promptPanel;
        [SerializeField] private TMP_Text promptText;

        private StoryInteractable currentOwner;

        private void Awake()
        {
            Instance = this;
            Hide();
        }

        public void Show(StoryInteractable owner, string message)
        {
            if (promptPanel == null || promptText == null)
                return;

            currentOwner = owner;
            promptText.text = message;
            promptPanel.SetActive(true);
        }

        public void Hide(StoryInteractable owner = null)
        {
            if (owner != null && currentOwner != owner)
                return;

            currentOwner = null;
            if (promptPanel != null)
                promptPanel.SetActive(false);
        }
    }
}
