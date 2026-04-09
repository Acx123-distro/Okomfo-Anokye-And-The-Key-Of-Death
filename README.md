# Okomfo-Anokye-And-The-Key-Of-Death
Okomfo Anokye And The Key Of Death

Project Overview
Okomfo Anokye And The Key Of Death is a 2D action-adventure platformer built in Unity. The game follows the journey of a hero navigating through dangerous environments filled with traps, enemies, and mythical challenges to find the "Key of Death."



Core Gameplay Mechanics

Player Systems
- Movement: Responsive horizontal movement and jumping mechanics.
- Combat: Melee-based attack system using area-of-effect detection (`OverlapBox`).
- Health & Survival: A robust health system featuring invincibility frames (iFrames) and visual damage feedback (flashing) to prevent immediate re-damage.

Enemy AI
- Melee Enemy: A standard grunt that patrols designated areas. It features direction-independent detection and will engage the player once in range.
- Bringer of Death (Unimplemented Boss): A complex boss entity that chases the player upon detection. It utilizes a dual-attack system:
    - Melee Attack: Close-range physical strike.
    - Spell Cast: Medium-range magical area effect.
    - Note: The boss features "Fail-Safe" damage logic, automatically calculating hit frames without requiring manual Animation Events.*

Hazard & Trap System
The game features a variety of traps designed to test player reflexes:
- Fire Traps: Delayed activation traps that burn players who stay within their radius.
- Spikeheads: Sentinels that detect the player via raycasting and slam into them from four directions.
- Side-to-Side Traps: Moving hazards that patrol specific paths.
- Arrow Traps: Projectile-based traps triggered by proximity.



Technical Architecture

Key Scripts
- `Player.cs`: Manages player physics, input, and movement states.
- `PlayerAttack.cs`: Handles melee combat logic and enemy damage application.
- `Health.cs`: The centralized system for managing damage, death, and iFrames for both players and enemies.
- `BringerOfDeath.cs`: Advanced AI logic for the boss, including chasing and automated attack cycles.
- `GameManager.cs`: Controls level transitions, key collection tracking, and game restarts.

UI & Feedback
- Health Bar: A dynamic UI element that tracks the player's current health vs. starting health.
- Death Screen: A runtime-generated overlay that appears when the player dies, allowing for quick restarts.
- Victory Screen: Celebratory UI triggered upon finding the final key and completing the level.
- Pause Menu: Allows players to halt gameplay, adjust settings, or return to the main menu.



Development Standards
- Layer-Based Detection: Uses Unity's LayerMask system for optimized collision and detection (Player vs. Enemy vs. Ground).
- Animation Forcing: Utilizes `anim.CrossFade` and state-checking to bypass complex or broken Animator transitions, ensuring fluid character behavior.
- Visual Debugging: Custom `OnDrawGizmos` implementation in all major scripts to allow developers to visualize detection ranges and patrol paths in the Scene view.



 Setup & Configuration
1. Layers: Ensure the `Player` and `Enemy` layers are correctly assigned in the Project Settings.
2. Tags: The `Player` object must be tagged as "Player" for trap and AI detection.
3. Inspector: Most scripts (like `BringerOfDeath` and `MeleeEnemy`) allow for easy adjustment of ranges, speeds, and damage values directly in the Unity Inspector.
