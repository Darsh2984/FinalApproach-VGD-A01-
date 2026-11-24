# Final Approach - Assignment 03 Story Layer

This folder contains the additive narrative implementation for **Final Approach - For Her**.
The original Assignment 01/02 scenes and gameplay scripts remain outside this folder.

## Current playable path

1. `MainMenu`
2. `Story_Home`
3. `Story_TrainingPreparation`
4. `Story_TrainingStadium`

## Runtime architecture

- `StoryStateManager`: persistent story flags
- `DialogueManager` and `DialogueData`: data-driven dialogue and choices
- `ObjectiveManager` and `ObjectiveData`: story-driven HUD objectives
- `NarrativeTrigger`: one-shot, flag-gated story events
- `StoryInventoryManager`: lightweight lore inventory
- `StorySceneTransition`: asynchronous, flag-gated scene changes
- `CutsceneController`: skippable Timeline control
- `CompetitionStoryAdapter`: reads existing throw results without changing throw physics

## Generated assets

Use **Final Approach > Assignment 03 > Build Story Foundation** to rebuild the generated
prefabs, menu, home scene, dialogue assets and objective assets.

Use **Validate Story Foundation** for static scene/reference validation and
**Run Story Play Mode Smoke Test** for the automated Main Menu to Home to Training Preparation
to Training Stadium test.

The home scene uses bundled 1K CC0 Poly Haven furniture. See `External/PolyHaven/README.md`
for provenance. The current sitting-person model remains a temporary mother placeholder until the
realistic licensed character described in `REALISTIC_CHARACTER_IMPORT.md` is imported.

## Manual test checklist

- Begin Story from the Main Menu.
- Advance the opening mother dialogue.
- Complete dishes, laundry and medicine interactions.
- Confirm the objective changes to Return to Mother.
- Speak with Mother and confirm Leave for Training appears.
- Use the front door and confirm `Story_TrainingPreparation` loads.
- Finish the preparation opening dialogue; the stadium entrance then becomes usable. The extra
  conversation with Mother is optional and no longer blocks progression.
- Use the stadium entrance and confirm `Story_TrainingStadium` loads.
- Press I to open and close the story inventory.

## Wayfinding

Required interactions use gold world-space objective cards. Each card names the target and reminds
the player to approach and press `E`. A card appears only when its story step is available and
disappears when completed. Optional conversations are explicitly labelled `OPTIONAL`.
