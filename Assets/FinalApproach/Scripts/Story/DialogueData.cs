using UnityEngine;

// ==================================================
// DIALOGUE DATA
// One asset = one conversation. Story > Build Story Content
// creates all of them; edit lines in the Inspector without
// touching code. This is the ScriptableObject approach from
// the assignment's student guide.
// ==================================================
[CreateAssetMenu(fileName = "NewDialogue", menuName = "Story/Dialogue Data")]
public class DialogueData : ScriptableObject
{
    [System.Serializable]
    public class DialogueLine
    {
        public string speaker;

        [TextArea(2, 5)]
        public string text;
    }

    [System.Serializable]
    public class DialogueChoice
    {
        public string choiceText;
        public DialogueData nextDialogue;
        public string flagToSet;

        [TextArea(1, 2)]
        public string objectiveOnChoose;
    }

    [Header("Conversation")]
    public DialogueLine[] lines;

    [Header("After The Last Line")]
    public DialogueChoice[] choices;
    public string flagToSetWhenFinished;
}
