# Testing and Validation

## Overview

Café La Esquina is tested through Unity Play Mode and playable builds to evaluate gameplay functionality, navigation, dialogue, user interface, and overall usability.

## Functional Test Cases

|ID|Feature|Reported result|Evidence level|
|---|---|---|---|
| TC-01 | Game Launch | Launch the application. | The main menu appears. |
| TC-02 | New Game | Select New Game. | The player enters the café environment. |
| TC-03 | Player Movement | Move using WASD. | The player moves in the corresponding direction. |
| TC-04 | Camera Controls | Move the mouse. | The camera responds to player input. |
| TC-05 | Character Interaction | Approach Lupita and press E. | A conversation begins. |
| TC-06 | Dialogue | Select an available response. | The conversation progresses. |
| TC-07 | Hints | Request a hint during a conversation. | A hint appears when available. |
| TC-08 | Subtitles | Toggle subtitles during dialogue. | Subtitle visibility changes. |
| TC-09 | Audio | Explore the café and begin a conversation. | Background audio and character dialogue play. |
| TC-10 | Save Game | Save the current game. | Player progress is stored. |
| TC-11 | Load Game | Load a previously saved game. | Saved progress is restored. |
| TC-12 | Unit Selection | Select an available learning unit. | The selected unit is loaded. |
| TC-13 | Settings | Open the Settings menu. | Available settings are displayed. |
| TC-14 | Seating | Approach an available seat and press F. | The player sits down. |
| TC-15 | WebGL Build | Launch the browser-based version. | The game loads and allows interaction. |
| TC-16 | Collision | Navigate around tables, chairs, and other objects. | The player moves without passing through solid objects or becoming stuck. |
| TC-17 | Character Appearance | Observe characters throughout the café. | Characters display their intended appearance and clothing. |

## External Usability Testing

On November 8th, 2026, the project was evaluated by the international collaborative project team from Fatec Matão, Brazil.

Testing Environment:

* Windows PC
* Unity 6000.3.24f1
* Keyboard controls
* Cafe scene
* Main branch

The evaluation identified areas for improvement involving:

* Dialogue interface and interaction clairty
* Background audio voume
* Character appearance and animations
* Object collisions
* Installation instructions
* Project documentation

The development team addressed the reported functionality issues and updated the project documentation following the evaluation.

## Build Validation

The project has been built for desktop and browser-based gameplay.

Build validation includes checkingL

* Correct starting scene
* Main menu navigation
* Asset and character loading
* Player movement and camera controls
* Dialogue interaction
* Mouse cursor visibility
* Scene transitions
* Audio playback

## Known Limitations

* WebGL performance may vary depending on the browser and computer.
* Initial asset loading times may vary.

## Future Testing

Additional testing may include:

* Testing with more students
* Testing across different computers and browsers
* Evaluating Spanish-learning effectiveness
* Additional accessibility testing
* VR headset compatibility testing

