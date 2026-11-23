using TMPro;
using UnityEngine;

namespace FinalApproach.Story
{
    public sealed class StoryInteractionUI : MonoBehaviour
    {
        public static StoryInteractionUI Instance { get; private set; }

        [SerializeField] private GameObject promptPanel;
        [SerializeField] private TMP_Text promptText;

        private void Awake()
        {
            Instance = this;
            Hide();
        }

        public void Show(string message)
        {
            if (promptPanel == null || promptText == null)
                return;

            promptText.text = message;
            promptPanel.SetActive(true);
        }

        public void Hide()
        {
            if (promptPanel != null)
                promptPanel.SetActive(false);
        }
    }
}
