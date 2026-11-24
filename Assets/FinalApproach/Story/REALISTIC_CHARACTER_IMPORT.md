# Realistic mother character import

The bundled sitting-person FBX is intentionally retained as a safe placeholder. Replacing it with
a realistic human requires importing a character under a license attached to the project owner's
account; it should not be copied from an unverified download mirror.

Recommended free character:

- Unity Asset Store: **Modern Female Character B**
  https://assetstore.unity.com/packages/3d/characters/humanoids/humans/modern-female-character-b-283633

Recommended animation source:

- Adobe Mixamo: https://www.mixamo.com/
- Download separate FBX animations for seated idle/talking, standing encouragement, and cheering.
- In Unity, set the character and animation FBX Rig type to `Humanoid`, then use the character's
  Avatar for the animation clips.

Suggested story mapping:

- `Story_Home`: seated idle plus a gentle talking animation during dialogue.
- `Story_TrainingPreparation`: standing idle/talking.
- `Story_TrainingStadium`: seated support, then cheering after a legal throw.

After the package is imported, replace the three `SittingPerson01` source paths in
`Editor/StoryProjectSetup.cs` with the imported character prefab path and rebuild through
**Final Approach > Assignment 03 > Build Story Foundation**.
