using UnityEngine;

namespace FinalApproach.Story
{
    [CreateAssetMenu(fileName = "StoryItem_", menuName = "Final Approach/Story/Inventory Item")]
    public sealed class StoryInventoryItemData : ScriptableObject
    {
        public string itemId;
        public string displayName;
        [TextArea(2, 6)] public string description;
        public Sprite icon;
    }
}
