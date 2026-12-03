# SpanishCafe

SpanishCafe is an interactive 3D Spanish-practice simulation built with Unity to provide students with a place to practice Spanish skills in a simulated real world environment.

Players explore a virtual café/restaurant, select characters, and practice Spanish through guided dialogue and response choices.

## Project status

The current gameplay features are **implemented and working**, as confirmed by the project developer. The supplied Unity scene and restaurant assets were reviewed for documentation; this review is not a separate runtime test. Microphone input, AI-generated conversations, and pronunciation feedback are **future features**. We have also provided a web based version to try the program for an easier way for those who want to access it.

Here is the link to the web based version: https://play.unity.com/en/games/f567f69e-6d5a-44fb-8fd1-7018e8c5f7fe/vrwebbuild11-22-26-2

## Current features

* Interactive 3D café/restaurant environment
* Player movement and camera controls
* Character selection to start conversations
* Guided dialogue with selectable responses
* Background café audio
* Main menu and pause menu
* New Game and Continue Game
* Save and Load game
* Unit selection
* Guided Spanish conversations
* Hints, subtitles, and English translations
* In-game instructions and settings

## Getting started

1. Install Git and Git LFS, then run:

   `git lfs install`

2. Clone the repository:

   `git clone https://github.com/BennyM-55/Spanish-VR.git`

   Do not use "Download ZIP" because the project uses Git LFS for large assets.

3. Install Unity 6000.3.24f1 (Unity 6.3 LTS) through Unity Hub.

4. Add the Spanish-VR project folder to Unity Hub.

5. Allow Unity to finish importing all assets and packages.

6. Open the MainMenu scene and press Play.

The two reviewed archives contain scene files and restaurant assets, **not** a complete standalone Unity project. See the [Installation Guide](Documentation/Installation_Guide.md) for details.

## Platforms

The project provides a desktop experience using keyboard and mouse controls. A WebGL build is also available for browser-based access without downloading the Unity project.

## Documentation

* [Project Overview](Documentation/Project_Overview.md)
* [Software Requirements](Documentation/Software_Requirements.md)
* [System Architecture](Documentation/System_Architecture.md)
* [Features](Documentation/Features.md)
* [Installation Guide](Documentation/Installation_Guide.md)
* [User Manual](Documentation/User_Manual.md)
* [Testing](Documentation/Testing.md)
* [Developer Guide](Documentation/Developer_Guide.md)
* [Future Improvements](Documentation/Future_Improvements.md)

## Technologies

* Unity 6.3 LTS
* C#
* Unity Input System
* JSON-based dialogue content
* Git and Git LFS
* WebGL



