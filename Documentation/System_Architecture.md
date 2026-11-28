# System Architecture

## Overview

Café La Esquina is built using Unity and C#. The project consists of a main menu, an interactive 3D café environment, player controls, a dialogue system, audio components, and a save and load system.

Dialogue content is stored in JSON files, allowing learning content to be updated separately from the gameplay code.

## Interaction flow

```mermaid
flowchart TD
    A[Launch Game] --> B[Main Menu]
    B --> C[New Game]
    B --> D[Continue or Load Game]
    B --> E[Unit Selection]
    C --> F[Enter Cafe]
    D --> F
    E --> F
    F --> G[Explore Cafe]
    G --> H[Interact with Lupita]
    H --> I[Display Spanish Dialogue]
    I --> J[Select Response]
    J --> K{Conversation Complete?}
    K -->|No| I
    K -->|Yes| L[Complete Activity]
    L --> M[Continue Learning or Save Progress]
```

## Scenes

| Scene | Purpose |
|---|---|
| MainMenu | Provides access to game options, settings, and learning units. |
| Cafe | Contains the interactive café environment and main gameplay. |

## Main Components

| Component | Role |
|---|---|
| MainMenuManager | Handles main menu navigation and game options. |
| GameManager | Manages the current game state. |
| LessonManager | Manages learning units and lesson progression. |
| SaveGameManager | Handles saving and loading player progress. |
| BoZoPlayerMovement | Handles player movement. |
| CafeConversationStarter | Initiates conversations with Lupita. |
| CafeDialogueManager | Manages dialogue and player responses. |
| CafeDialogueUI | Displays dialogue and response options. |
| CafeContent | Loads learning content from JSON files. |
| Camera Components | Provide camera movement and viewing controls. |
| Audio Components | Provide background music, ambient sounds, and character dialogue. |

## Dialogue System

The dialogue system uses JSON files to store learning content, conversation scenarios, response choices, translations, and feedback.

When the player interacts with Lupita, the dialogue system displays the appropriate conversation and allows the player to select responses.

## Progress Management

The game tracks player progression through learning units and lessons. The save and load system allows players to store their progress and resume their learning experience.

## Audio System

The café environment includes background music, ambient café sounds, and character dialogue to create an immersive learning environment.

