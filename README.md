# Genshin Clone 1.0: Celestial Study

A noncommercial Unity 6 + C# study project for third-person action-RPG systems and a **celestial bridge title menu**, using original placeholder geometry (not official game assets).

## What's included

- Procedural bridge with 18 sequentially animated stone sections and trim, pillars and a two-leaf portal.
- Cinematic camera approach, door-opening animation, fade to white and asynchronous scene transition.
- Third-person controller: camera-relative movement, sprint, jump, gravity and character-facing rotation.
- Mouse orbit camera, collision-aware zoom, melee damage, prototype pursuit enemy and HUD.
- Input adapter that supports Unity's Input System and legacy input via the corresponding scripting define.
- Editor generator for two immediately playable demo scenes.

## Unity 6 quick start

1. Create a **Unity 6 Universal 3D (URP)** project, or open an existing Unity 6 project and copy this repository's `Assets` directory into it.
2. Open **Tools > Celestial Study > Generate Demo Scenes**. Confirm regeneration. **Warning: this replaces the two named demo scenes if they already exist.**
3. Open `Assets/Scenes/01_BridgeMenu.unity` and press **Play**.
4. Watch the bridge materialize, then click or press Enter. The camera moves, both doors open and `02_World` loads.
5. In the arena: WASD move, Shift sprint, Space jump, mouse orbit, left click attack, Escape release/capture cursor. Use **Back to Bridge** to restart.

The Editor generator adds both scenes to the project's Build Settings. Geometry is generated into the scenes and materials are created under Assets/Materials. Generated scene changes are not committed until you save and commit them in your local Unity project.

## Important limitations

This Git repository is **not yet a full standalone Unity project**: it doesn't contain `ProjectSettings/`, `Packages/manifest.json`, or prebuilt scenes. A Unity 6 URP project is required.
The world is a small flat prototype arena. Enemy movement is simple direct-line pursuit, not NavMesh navigation. The prototype uses OnGUI for debugging, not a production UI. Cinematics use coroutines rather than Timeline. Custom models, textures, audio, shaders, account authentication and save system are not provided.

## Source locations

- `Assets/Scripts/Menu/CelestialBridgeMenu.cs`: start menu animation and transition.
- `Assets/Editor/CelestialDemoSceneBuilder.cs`: editor-only scene generation.
- `Assets/Scripts/Input/GameInput.cs`: shared keyboard/mouse and gamepad adapter.
- `Assets/Characters/Player/Scripts/PlayerMovement.cs`: character controller.
- `Assets/Scripts/CameraFollow.cs`: third-person orbit camera.
- `Assets/Scripts/Health.cs`, `PlayerAttack.cs`, `EnemyController.cs`: combat prototype.
- `Assets/Scripts/Gameplay/DemoWorldHUD.cs`: gameplay test HUD.

## Validation checklist

- Scripts compile with your Unity 6 installation, and Unity Input System package is installed when the active input backend is the new system.
- Editor menu creates two scenes without console errors.
- Segments materialize from front to back, only one input starts the transition.
- The camera travels and both door leaves open.
- Transition loads the world without a missing scene exception.
- Character moves and jumps; collisions don't tunnel through the floor.
- Enemy health decreases once per attack even with multiple colliders; death event is not repeated.
- Back to Bridge loads the menu again.

No Unity Editor runtime validation has been performed by ChatGPT. Test in your editor before considering the demo complete.

## Copyright

This independent learning prototype is inspired by the *experience* of fantasy game start menus. Do not redistribute proprietary Genshin Impact assets or represent this study as official.
