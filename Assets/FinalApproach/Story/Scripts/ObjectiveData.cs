using UnityEngine;

namespace FinalApproach.Story
{
    [CreateAssetMenu(fileName = "Objective_", menuName = "Final Approach/Story/Objective Data")]
    public sealed class ObjectiveData : ScriptableObject
    {
        public string objectiveId;
        public string title;
        [TextArea(2, 5)] public string description;
        [Tooltip("When this flag is set, the objective completes automatically.")]
        public string completionFlag;
        public ObjectiveData nextObjective;
    }
}
