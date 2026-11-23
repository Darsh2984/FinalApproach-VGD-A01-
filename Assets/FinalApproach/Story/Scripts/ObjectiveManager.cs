using System;
using TMPro;
using UnityEngine;

namespace FinalApproach.Story
{
    /// <summary>
    /// Keeps the HUD objective synchronized with narrative flags.
    /// </summary>
    public sealed class ObjectiveManager : MonoBehaviour
    {
        public static ObjectiveManager Instance { get; private set; }

        [SerializeField] private GameObject objectivePanel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private ObjectiveData startingObjective;

        public ObjectiveData CurrentObjective { get; private set; }

        public event Action<ObjectiveData> OnObjectiveStarted;
        public event Action<ObjectiveData> OnObjectiveCompleted;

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

        private void Start()
        {
            if (startingObjective != null)
                SetObjective(startingObjective);
            else
                RefreshUI();
        }

        private void OnEnable()
        {
            if (StoryStateManager.Instance != null)
                StoryStateManager.Instance.OnFlagSet += HandleFlagSet;
        }

        private void OnDisable()
        {
            if (StoryStateManager.Instance != null)
                StoryStateManager.Instance.OnFlagSet -= HandleFlagSet;
        }

        public void SetObjective(ObjectiveData objective)
        {
            CurrentObjective = objective;
            RefreshUI();

            if (objective != null)
                OnObjectiveStarted?.Invoke(objective);
        }

        public void CompleteCurrentObjective()
        {
            if (CurrentObjective == null)
                return;

            ObjectiveData completedObjective = CurrentObjective;
            ObjectiveData nextObjective = completedObjective.nextObjective;
            CurrentObjective = null;
            OnObjectiveCompleted?.Invoke(completedObjective);
            SetObjective(nextObjective);
        }

        private void HandleFlagSet(string flag)
        {
            if (CurrentObjective != null &&
                !string.IsNullOrWhiteSpace(CurrentObjective.completionFlag) &&
                string.Equals(CurrentObjective.completionFlag, flag, StringComparison.Ordinal))
            {
                CompleteCurrentObjective();
            }
        }

        private void RefreshUI()
        {
            bool hasObjective = CurrentObjective != null;
            if (objectivePanel != null)
                objectivePanel.SetActive(hasObjective);

            if (!hasObjective)
                return;

            if (titleText != null)
                titleText.text = CurrentObjective.title;
            if (descriptionText != null)
                descriptionText.text = CurrentObjective.description;
        }
    }
}
