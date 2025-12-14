# Overtale (Undertale-inspired Bullet Hell RPG)

Overtale is a student-built portfolio project inspired by Undertale’s bullet-hell combat and turn-based narrative. The goal is to recreate the tension between dodging dense projectile patterns and making meaningful turn-by-turn choices, while keeping scope achievable for a solo developer.

## Vision & Design Pillars
- **Turn-based bullet hell:** Players select actions (fight, act, item, mercy) that trigger enemy attack phases where you dodge patterns.
- **Readable but tense patterns:** Prioritize clear telegraphs and fair dodge windows over raw difficulty spikes.
- **Character-driven encounters:** Simple narrative beats and stateful enemies (stagger, enraged, pacified) to show player choice matters.
- **Portfolio-ready polish:** Small but complete vertical slice with basic UI, SFX, and smooth controls.

## Target MVP Scope
1. **Single encounter loop** with player actions (Fight, Act, Item, Mercy) and a small set of enemy states.
2. **2–3 bullet patterns** (e.g., radial spread, sweeping lasers, homing shots) with telegraphs and tuning knobs.
3. **Basic overworld entry** that leads into the encounter scene (simple room + trigger).
4. **Input, UI, and feedback**: HP bars, turn prompts, hit flashes, brief dialogue lines.
5. **Audio/feel**: Minimal SFX and camera shake for hits/dodges.

## Recommended Tech Stack
- **Engine:** Unity (2021 LTS or newer; pick a version you can keep installed for the project).
- **Language:** C#.
- **Version control:** Git with Git LFS for large binaries (sprites, audio). See `.gitattributes` for LF normalization.

## Suggested Folder Structure (Unity-style)
- `Assets/`
  - `Scripts/` – gameplay scripts, split by domain (Combat, Bullets, UI, StateMachines).
  - `Art/`, `Audio/`, `UI/` – imported assets.
  - `Prefabs/` – player, enemy, bullet prefabs.
  - `Scenes/` – e.g., `Overworld.unity`, `Battle.unity`.
  - `ScriptableObjects/` – bullet pattern configs, enemy stats, dialogue snippets.
- `Packages/` – Unity package manifest.
- `ProjectSettings/` – Unity-generated settings (included in Git).
- `Docs/` – design notes, reference images, and tuning spreadsheets.

## Development Workflow
1. **Branching:** create a feature branch per task (e.g., `feature/bullet-patterns`).
2. **Commits:** small, descriptive messages (present tense). Keep scenes/prefabs saved before committing.
3. **Issue tracking:** maintain a simple TODO/roadmap (see below) or a Kanban board.
4. **Testing:** playtest the battle loop regularly; add editor tests for stat calculations as scope grows.
5. **Assets:** consider Git LFS for textures/audio; avoid committing large temporary files.

## Initial Roadmap (short-term)
- Project setup in Unity (new 2D URP or built-in renderer project).
- Player controller for the battle box (8-way or WASD movement) with invulnerability frames on hit.
- Enemy turn manager and simple state machine (Idle → Attacking → Recovering).
- Bullet pattern system using ScriptableObjects for parameters (speed, count, spread, homing).
- UI: action menu, HP bars, minimal dialogue box, and damage feedback.
- Data tuning and hitbox debugging tools (gizmos, slow-mo toggle).

## Getting Started
1. Install the chosen Unity LTS version.
2. **Create the project in this repo path:** in the Unity Hub, choose **Add project from disk** and point to this folder (or create a new URP 2D project here so files land in the repo).
3. Enable the **Input System** (Edit → Project Settings → Player → Active Input Handling = "Both") and add packages you need (Cinemachine, TextMeshPro).
4. Commit the generated `Packages/` and `ProjectSettings/` folders; keep `Library/` out of Git (handled by `.gitignore`).
5. Start with the MVP encounter loop, then layer in polish.

### Core systems to build first (rough order)
1. **Battle box controller:** 2D movement, acceleration, hitbox vs. hurtbox separation, and brief i-frames after getting hit.
2. **Turn manager:** player action phase → enemy attack phase → resolution; state machine that can be ticked by tests.
3. **Bullet spawner/patterns:** ScriptableObjects for pattern parameters (count, speed, spread, homing) and a component to spawn prefabs on cues.
4. **Damage/heal pipeline:** central health component with events; connect to UI bars and SFX.
5. **UI/menu flow:** Fight/Act/Item/Mercy menu, targeting, and simple dialogue box.
6. **Scene flow:** an overworld scene that loads the battle scene, then returns (or quits) after the encounter.

### Milestones (small, finishable chunks)
- **Milestone 1: Movement & basics** – battle box controller + placeholder sprites + HP bar; manual bullet spawning via debug hotkeys.
- **Milestone 2: Turn loop** – implement the player/enemy turn sequence, with one enemy attack pattern triggered after the player picks an action.
- **Milestone 3: Pattern system** – refactor bullets into ScriptableObjects/prefabs, add 2–3 patterns with telegraphs.
- **Milestone 4: UI polish** – menu, dialogue box, hit flashes, camera shake, and SFX hooks.
- **Milestone 5: Overworld entry** – tiny room + trigger that opens the battle, then returns to overworld after win/lose.

### Debugging & testing checklist
- Gizmos for hitboxes/hurtboxes and bullet spawn positions.
- Time slowdown toggle for pattern tuning.
- Editor tests for stat calculations and turn manager transitions.
- Playmode sanity: ensure i-frames work, bullets despawn off-screen, and pausing the game halts spawners.

### Portfolio deliverables to capture
- 20–30 second clip showing menu choice → enemy attack → successful dodge.
- Screenshot of battle UI and a short note explaining design pillars.
- Brief write-up in `Docs/` about pattern tuning (what changed and why).

## Notes for Portfolio Presentation
- Scope tightly and finish a polished vertical slice.
- Capture short gameplay clips/GIFs of dodging patterns and menu choices.
- Document design goals and tuning learnings in `Docs/` for recruiters.
