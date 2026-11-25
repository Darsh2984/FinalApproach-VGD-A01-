using System;
using System.Collections;
using UnityEngine;

namespace FinalApproach.Story
{
    /// <summary>
    /// Plays a short Cinemachine-authored establishing shot while gameplay is paused.
    /// The beat is skippable and always records its completion flag, so story gates
    /// cannot become stuck when a player skips a cutscene.
    /// </summary>
    public sealed class StoryCinemachineBeat : MonoBehaviour
    {
        [SerializeField] private Behaviour cinematicCamera;
        [SerializeField] private Behaviour[] gameplayBehavioursToDisable = Array.Empty<Behaviour>();
        [SerializeField, Min(0.1f)] private float duration = 5f;
        [SerializeField] private string completionFlag;
        [SerializeField] private KeyCode skipKey = KeyCode.Escape;
        [SerializeField] private bool playOnStart = true;

        private Coroutine playRoutine;

        private void Awake()
        {
            if (cinematicCamera != null)
                cinematicCamera.enabled = false;
        }

        private void Start()
        {
            if (playOnStart)
                Play();
        }

        private void Update()
        {
            if (playRoutine != null && Input.GetKeyDown(skipKey))
                Finish();
        }

        public void Play()
        {
            if (playRoutine != null || cinematicCamera == null)
                return;

            cinematicCamera.enabled = true;
            SetGameplayEnabled(false);
            playRoutine = StartCoroutine(WaitForFinish());
        }

        private IEnumerator WaitForFinish()
        {
            yield return new WaitForSecondsRealtime(duration);
            Finish();
        }

        private void Finish()
        {
            if (playRoutine != null)
            {
                StopCoroutine(playRoutine);
                playRoutine = null;
            }

            if (cinematicCamera != null)
                cinematicCamera.enabled = false;
            SetGameplayEnabled(true);
            if (!string.IsNullOrWhiteSpace(completionFlag))
                StoryStateManager.Instance?.SetFlag(completionFlag);
        }

        private void SetGameplayEnabled(bool enabled)
        {
            foreach (Behaviour behaviour in gameplayBehavioursToDisable)
            {
                if (behaviour != null)
                    behaviour.enabled = enabled;
            }
        }
    }
}
