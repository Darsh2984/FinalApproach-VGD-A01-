using System;
using UnityEngine;
using UnityEngine.Playables;

namespace FinalApproach.Story
{
    /// <summary>
    /// Controls a Timeline cutscene, temporarily disables gameplay behaviours, and
    /// guarantees that its completion flag is applied even when the player skips it.
    /// </summary>
    public sealed class CutsceneController : MonoBehaviour
    {
        [SerializeField] private PlayableDirector director;
        [SerializeField] private Behaviour[] gameplayBehavioursToDisable = Array.Empty<Behaviour>();
        [SerializeField] private string completionFlag;
        [SerializeField] private KeyCode skipKey = KeyCode.Escape;
        [SerializeField] private bool playOnStart;

        private bool isPlaying;

        private void OnEnable()
        {
            if (director != null)
                director.stopped += HandleDirectorStopped;
        }

        private void OnDisable()
        {
            if (director != null)
                director.stopped -= HandleDirectorStopped;
        }

        private void Start()
        {
            if (playOnStart)
                Play();
        }

        private void Update()
        {
            if (isPlaying && Input.GetKeyDown(skipKey))
                Skip();
        }

        public void Play()
        {
            if (director == null || isPlaying)
                return;

            isPlaying = true;
            SetGameplayEnabled(false);
            director.time = 0d;
            director.Play();
        }

        public void Skip()
        {
            if (!isPlaying || director == null)
                return;

            director.time = director.duration;
            director.Evaluate();
            director.Stop();
        }

        private void HandleDirectorStopped(PlayableDirector stoppedDirector)
        {
            if (!isPlaying)
                return;

            isPlaying = false;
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
