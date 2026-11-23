using System;
using UnityEngine;

namespace FinalApproach.Story
{
    [Serializable]
    public sealed class DialogueLine
    {
        public string speaker;
        public Sprite portrait;
        [TextArea(2, 6)] public string text;
    }

    [Serializable]
    public sealed class DialogueChoice
    {
        public string label;
        [Tooltip("The choice is hidden until this flag exists. Leave empty to always show it.")]
        public string requiredFlag;
        public string flagToSet;
        public DialogueData nextDialogue;
    }

    /// <summary>
    /// Editable narrative data. Keeping conversation text outside scripts makes it
    /// possible to revise the story without changing or recompiling game logic.
    /// </summary>
    [CreateAssetMenu(fileName = "Dialogue_", menuName = "Final Approach/Story/Dialogue Data")]
    public sealed class DialogueData : ScriptableObject
    {
        public DialogueLine[] lines = Array.Empty<DialogueLine>();
        public DialogueChoice[] choices = Array.Empty<DialogueChoice>();
        public string flagToSetWhenFinished;
    }
}
