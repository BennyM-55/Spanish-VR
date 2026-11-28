# Developer Guide

## Project orientation

Café La Esquina is a Unity application built around a café scene, player navigation, NPC interaction, guided dialogue, and environmental audio. This guide focuses on project organization, workflows, and the main C# scripts used throughout the project.

## Important Unity content

* `MainMenu.unity` — main menu and starting scene
* `Scenes/Cafe.unity` — main scene in the supplied archive
* `Scenes/BasicScene.unity` — additional supplied scene
* `Scenes/SampleScene.unity` — additional supplied scene
* Mexican Restaurant package — supplied restaurant environment assets

These are paths within the reviewed archives. Their locations within a complete Unity repository may differ.

## Main scripts

| Script | Purpose |
|---|---|
| `MainMenuManager.cs` | Handles main menu navigation and game options. |
| `GameManager.cs` | Manages the current game state. |
| `LessonManager.cs` | Manages learning units and lesson progression. |
| `SaveGameManager.cs` | Handles saving and loading player progress. |
| `BoZoPlayerMovement.cs` | Handles player movement. |
| `RotateMoveCamera_InputSystem.cs` | Handles camera movement. |
| `CafeConversationStarter.cs` | Starts conversations with Lupita. |
| `CafeDialogueManager.cs` | Manages dialogue progression and player responses. |
| `CafeDialogueUI.cs` | Displays dialogue and response choices. |
| `CafeContent.cs` | Loads dialogue and learning content from JSON files. |

## Editing the environment

1. Open the complete Unity project using Unity 6000.3.24f1.
2. Open the café scene.
3. Use the Scene and Hierarchy views to inspect or position objects.
4. Save the scene and run Play mode to check changes.

## Extending conversations

When adding a new character or learning scenario, follow the existing conversation setup in the complete project, create appropriate Spanish dialogue and response choices, then check that the conversation starts, advances, and ends as intended.

Dialogue and learning content are stored in JSON files, allowing developers to update conversations, translations, response choices, and learning units without directly modifying the C# scripts.

## Maintaining documentation

Update the [Features](Features.md), [User Manual](User_Manual.md), and [Testing](Testing.md) files whenever player-facing behavior changes. Move future functionality into the implemented sections only after it is working.

## 

