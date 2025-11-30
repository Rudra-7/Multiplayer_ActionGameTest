**Multiplayer Arena Shooter - Gape Labs Assignment**
Note:
A basic melee attack system was used instead of a shooter or projectile system. This choice was made to focus on fundamental gameplay and networking requirements within the given time constraints. 
Implementing melee combat enabled the delivery of a fully functional prototype on schedule.​​

**Project Overview**
A lightweight multiplayer arena shooter prototype built for the Gape Labs Game Developer assignment, demonstrating core Unity multiplayer fundamentals, asynchronous asset loading, and mobile optimisation techniques.​

**Technical Specifications**
Unity Version
Unity 6.2

**Networking Library Used**
Photon Fusion 2 (with Simple KCC addon for character control)

**Implementation Details**
Addressables
Environment Prefab is the main Addressable asset.

Async-loaded using Unity's Addressables via Unity Cloud Content Delivery (CCD).

Environment assets are built and stored in a drive shareable folder for server-based runtime download.

Asset Bundle
Asset Bundle was created and hosted in a public drive folder.

Downloaded at runtime via UnityWebRequest and instantiated after loading.

**Optimisations Implemented**
Distance-based movement syncing: Players only sync movement when surpassing a set threshold, saving bandwidth.​

Texture optimisation: Platform-specific import settings for Windows, Android, and iOS for efficient resource use.​

Reduced network update frequency: Movement syncs at controlled intervals instead of every frame.

**Error Handling**
All async downloads and network joins are wrapped in try-catch.

In one exception, the error panel UI displays a user-friendly message and a retry button.​

**Setup & How To Run**
Start from the Menu Scene

First instance: Host and join the Game Scene.

Second instance: Join as a client after the host is in-game.

Test with two standalone builds or Editor + build. Mobile touch input is enabled. Please make sure to use the asset and addressable bundles provided.

**Where AI Assisted**
Setting up Unity Cloud Content Delivery (CCD) for Addressables.

Syntax and workflow for Asset Bundle upload, download, and instantiation.

Troubleshooting async loading and fusion multiplayer with addressables.
