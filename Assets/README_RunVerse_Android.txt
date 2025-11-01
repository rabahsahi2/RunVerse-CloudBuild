
RunVerse Android-ready Unity Project (Input System A - EnhancedTouch)
Unity version: 2023.x recommended
Target: Android APK (Galaxy S25 compatible)
Orientation: Landscape
Scripting Backend: IL2CPP, ARM64

Important: This build uses the Unity New Input System with EnhancedTouch.
Before running, install the Input System package and enable it:
- Window -> Package Manager -> Install "Input System"
- Edit -> Project Settings -> Player -> Other Settings -> Active Input Handling -> "Input System Package (New)" or "Both"
- Restart the Editor if prompted.

Project contents (Assets/):
- Scripts/ : All game scripts (PlayerControllerNewInput.cs + core systems)
- Scenes/ : RunnerScene.unity (placeholder) and World1Scene.unity (placeholder)
- Prefabs/ : Placeholder folders for GroundTile, Coin, Obstacles
- README: This file

How to build APK:
1. Open Unity Hub -> Add Project -> select the unzipped folder (RunVerse_Android_Ready)
2. Open project in Unity 2023
3. Install Input System package (see above) and enable Enhanced Touch support
4. File -> Build Settings -> Android -> Switch Platform
5. Player Settings -> Company Name: RunVerse, Product Name: RunVerse, Package Name: com.runverse.game
6. Other Settings -> Scripting Backend: IL2CPP, Target Architectures: ARM64
7. Connect your Galaxy S25 with USB Debugging ON (or use Build -> Build to create APK)
8. Click "Build And Run" to install APK directly on device, or "Build" to create an APK you can copy to the phone.

Touch controls:
- The player script uses EnhancedTouch callbacks (Touch.onFingerDown / onFingerUp)
- Swipe left/right to change lanes, swipe up to jump
- Keyboard fallbacks exist for quick testing in Editor
- If you see touch not responding, ensure EnhancedTouchSupport is enabled in script (script does this on enable) and Input System is active

Notes:
- The Scenes are placeholders; please create RunnerScene and World1Scene in the Scenes folder and save them.
- Prefabs are placeholders; create simple Cube/Capsule primitives and save prefabs for GroundTile, Coin, Obstacle (name them accordingly so pooler recognizes them).
- For best results, adjust spawn distances and difficulty manager values in inspector.
