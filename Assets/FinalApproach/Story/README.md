# Final Approach - Assignment 03 Story Layer

This folder contains the additive narrative implementation for **Final Approach - For Her**.
The original Assignment 01/02 scenes and gameplay scripts remain outside this folder.

## Current playable path

1. `MainMenu`
2. `Story_Home`
3. Existing `AthletePreparation` scene after Chapter 1 completion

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
**Run Story Play Mode Smoke Test** for the automated Main Menu to Story Home test.

## Manual test checklist

- Begin Story from the Main Menu.
- Advance the opening mother dialogue.
- Complete dishes, laundry and medicine interactions.
- Confirm the objective changes to Return to Mother.
- Speak with Mother and confirm Leave for Training appears.
- Use the front door and confirm `AthletePreparation` loads.
- Press I to open and close the story inventory.
