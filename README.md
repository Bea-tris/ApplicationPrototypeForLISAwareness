# Appplication Prototype for Italian Sign Language (LIS) Awareness

## Overview
This repository contains the vertical prototype developed as part of a thesis project exploring the use of video games to raise awareness of Italian Sign Language (LIS) among young hearing adults. 

The project aims to introduce players to basic LIS signs and aspects of Deaf culture through an interactive experience based on exploration and discovery. Particular attention is given to the expression of time and temporality in LIS, which is integrated in the game's design. 

The prototype was developed following Human-Centred Design (HCD) approach, considering both the needs of the intended users and the linguistic and cultural characteristics of LIS. 

## Repository Contents
The repository includes: 
- **Unity Project**: the complete Unity project, including source code, assets and project settings. 
- **Demo**: A video demonstration of the prototype, that can be found [here](https://drive.google.com/file/d/17UehTAAaHE8gySqsWWKxnK4IAR5Nl833/view?usp=sharing). 
- **README**: This document with information about the project and its contents. 

## Gameplay Features 
The prototype includes the following gameplay mechanics: 
- **Exploration**: Players can explore the virtual environment and interact with non-player characters (NPCs). 
- **Sign Discovery**: Through conversations with NPCs, players are introduced to LIS signs presented through video clips.
- **Tablet**: Players can access an in-game tablet to review discovered signs and their corresponding translations.
- **Sign Association**: Players are challenged to associate signs with their meanings.
- **Hypothesis Recording**: Players can write down their hypotheses about the meaning of signs, encouraging observation and active engagement.

## Technologies Used
- **Unity**: Game engine used to develop the prototype.
- **C#**: Programming language used to implement gameplay mechanics and interactions. 
- **Unity Input System**: Used to handle player input through a gamepad. 
- **TextMeshPro**: Used for in-game text and UI elements. 
- **Unity Video Player**: Used to display LIS sign videos during gameplay. 
- **Unity UI**: Used to handle buttons, panels and interactive UI. 

## Controls 
The prototype uses an Xbox-style gamepad layout as the reference for its controller inputs. Button names in the table below follow the Xbox convention; equivalent buttons may have different labels on other controllers.
|**Input**|**Action**|
|---------|----------|
|Left stick | Move the player|
|Right stick | Rotate the camera| 
|A Button (South)|Select interaction| 
|B Button (East)| Exit| 
|Y Button (North)|Open/close the tablet| 
|Left/Right Shoulder Buttons | Navigate tablet pages| 
|Left/Right Triggers | Navigate between available signs in the hologram| 

A keyboard is also used for entering text when recording hypotheses. 

## Getting Started 
### Prerequisites
- [Unity Hub](https://docs.unity.com/en-us/hub/install-hub)
- Unity editor 6000.6.7f1
- A gamepad with an Xbox-style button layout (recommended)
### Installation 
1. Clone or download this repository
2. Open Unity Hub
3. Select **Add** and choose the downloaded project folder `PrototipoTesi`. 
4. Open the project using Unity Editor **6000.6.7f1**. 
5. Once the project has finished importing, open the scene. 
6. Press Play in the Unity Editor to run the prototype. 

**Note:** This project uses third-party assets from the Unity Asset Store. These assets are not included in this repository and must be downloaded and imported separately before opening the main scene. See the [Credits and Acknowledgements](#credits-and-acknowledgements) section for the list of required assets.

## Project Structure
The Unity project's Assets folder is organised into the following directories: 
- **Imported Assets**: Contains external assets imported into the project. 
- **Resources**: Stores assets loaded or accessed at runtime, including sign data, images, render informatoin, video and audio files.
- **Scenes**: Contains the single Unity scene used for the prototype. 
- **Scripts**: Contains the C# scripts responsible for gameplay mechanics, interactions and UI behaviour. 
- **Settings**: Contains project-related settings and configuration assets. 
- **TextMeshPro**: Contains resources required for text rendering in the user interface. 

### Scripts 

The `Scripts` folder contains the C# scripts of the prototype. They are orgranised conceptually into the following groups: 

#### Player Controls
- `PlayerMovementController`: Handles player movement. 
- `CameraController`: Manages camera rotation and focusing on interaction targets. 

#### Tablet Interactions 
- `TabletController`: Manages the in-game tablet, including page navigatoin and association error messages. 
- `HologramController`: Controls the holographic sign presentation and navigation.
- `HypothesisController`: Handles the input, display and retrival of player hypotheses. 
- `SignSlotController`: Handles sign matching and interactions with individual tablet slots. 
- `SlotVideoController`: Manages video playback for individual sign slot. 

#### NPC Interactions 
- `NPCInteractionController`: Handles player interactions with NPCs, including conversation initiation, camera focusing and player control. 
- `NPCConversationController`: Manages NPC sign sequence and unlocks new signs. 

#### Sign Data and Management
- `SignData`: Defines the data associated with each LIS sign. 
- `SignManager`: Loads and manages the collection of signs. 

#### Other
- `IntroductionController`: Manages the introductory sequence and location title transition. 
- `NotificationController`: Displays notifications when new signs are unlocked. 

## Prototype Limitations
This project represents a vertical prototype developed to explore and highlight selected aspects of the proposed game experience. It focuses on the core interaction mechanics, including exploration, NPC conversations, LIS sign discovery, and sign association.

As a prototype, it does not reflect the final aesthetic or visual identity envisioned for the complete application. Some objects and interactions are placeholders intended to represent elements that may be further developed or replaced in a future version.

Furthermore, LIS signs are presented through video recordings rather than animated 3D representations. This approach was adopted for the prototype to highlight sign presentation and interaction without implementing the final animation system.

The prototype has a limited amount of content and functionality and is not intended to represent a complete application.

## Credits and Acknowledgements 
The following assets used in this prototype were obtained from the Unity Asset Store: 
- [GamePad and Keyboard Input Sprites for TextMesh Pro – Alan Robinson](https://assetstore.unity.com/packages/2d/gui/icons/gamepad-and-keyboard-input-sprites-for-textmesh-pro-310114)

- [Human Basic Motions FREE - Kevin Iglesias](https://assetstore.unity.com/packages/3d/animations/human-basic-motions-free-154271)

- [Human Character Dummy - Kevin Iglesias](https://assetstore.unity.com/packages/3d/characters/humanoids/humans/human-character-dummy-178395)

- [Modular Low Poly Letters and Icons - Little Dof Creations](https://assetstore.unity.com/packages/3d/props/modular-low-poly-letters-and-icons-296956)

- [Sci-Fi Styled Modular Pack - Karboosx](https://assetstore.unity.com/packages/3d/environments/sci-fi/sci-fi-styled-modular-pack-82913)

All third-party assets are subject to the respective creators' licenses and terms of use.

This prototype was developed as part of a thesis project.