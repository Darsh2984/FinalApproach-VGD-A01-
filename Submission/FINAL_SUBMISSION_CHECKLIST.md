# Final Approach Assignment 03 Submission Checklist

## Build the final story scenes

1. Wait for Unity to finish compiling.
2. Open `Final Approach > Assignment 03 > Build Story Foundation`.
3. Open `Final Approach > Assignment 03 > Validate Story Foundation`.
4. Confirm the Console prints `Assignment 03 story foundation validation passed.` with no red errors.

The builder preserves the original Assignment 01 source scenes and creates story copies under `Assets/FinalApproach/Story/Scenes`.

## Required full playtest

Start from `MainMenu` and complete this route:

1. Home: finish the three chores, speak to Mother, and leave.
2. Preparation: inspect the javelin, speak to Mother, and use the marked stadium entrance.
3. Qualifier: complete a legal throw of at least 8 m, finish the dialogue, then follow the hospital-call marker.
4. Hospital: inspect the medical box, speak to Mother, and choose either option with the mouse or keys 1 and 2.
5. Final: complete a legal throw of at least 10 m and accept the medal.
6. Epilogue: hear the choice-dependent reflection, place the medal beside the photograph, and return to the menu.

Repeat from New Story and select the other hospital choice. Confirm the dream and epilogue dialogue change.

Also verify:

- Escape skips each Cinemachine establishing shot without blocking progress.
- A missed or invalid javelin throw reaches feedback instead of becoming stuck.
- Enter starts the next attempt after feedback.
- Gold markers and E prompts only appear for the current state-gated interaction.
- No NullReferenceException or missing dialogue error appears.

## Record and submit

1. Record one complete verified route using the timestamp plan on page 15 of the GDD.
2. Upload the video and copy its public link.
3. In `Samir_Moustafa_GDD.docx`, replace the cover-page gameplay-video status with the link.
4. Export the updated Word file as `Samir_Moustafa_GDD.pdf`.
5. Push the final Unity project to the GitHub repository shown in the GDD.
6. Open the repository and video links in a private browser window to verify access.
7. Submit the PDF, repository link, and gameplay video link before the deadline.

## Rubric coverage

- 15-page professional, double-spaced GDD
- 400–600 word storyline summary
- At least three character profiles and visual references
- Five narrative level descriptions with environmental storytelling and unique gameplay
- UI concept and context-sensitive story interface
- Story-beat table, branch flow diagram, flags list, and dialogue-data rationale
- At least three playable narrative scenes and three narrative moments per level
- Persistent state manager and state-gated transitions
- Meaningful hospital choice that affects later dream and epilogue dialogue
- Opening and closing narrative
- Existing health/status and competition feedback retained
- Main menu, restart through New Story, return to menu, and exit
- Skippable Cinemachine establishing shots
- More than six documented scripts, including multiple narrative systems
