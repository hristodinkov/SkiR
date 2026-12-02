# SkiR – Ski VR Simulation

**SkiR** is a ***virtual reality*** ski simulation built in Unity (URP) for the ***Meta Quest 3*** at USTP Sankt Pölten. You ski down a virtual slope, turn with the controllers and boost by swinging your arms like ski poles. The project is still in early development.

It supports ongoing research on ***attention-aware AR systems for skiing***. Testing on a real mountain is difficult, unsafe and hard to repeat, so SkiR lets researchers control ***traffic, visibility and distractions*** inside the game. They can run the same test again and again under exact, known conditions to study ***attention and reaction time*** in a fast environment.

## Preview

[![SkiR gameplay preview](Pictures/combinedvideo.gif)](https://youtu.be/iRqS5ggw594)

## How the Simulation Works

1. **Player Controller** – A ***Rigidbody***-based ski that turns by rotating and redirecting its velocity, so the ski keeps going where it points. Turning also slows the player a little, a ground check decides when movement is allowed, and a speed cap keeps the player in a controllable range.

2. **Swing Boost (VR)** – The player grips both controllers and swings both hands downward at the same time, like pushing with ski poles. The hand speed is measured relative to the head, so walking or moving the whole body does not trigger a boost.

3. **Lean Boost (VR)** – Leaning the head forward while going downhill adds a small forward acceleration. The neutral head position adapts over time, so slowly drifting forward does not count as a lean.

4. **Ski Grip** – Simulates ski edges. Sideways speed is cancelled up to a maximum force, and the more the skis point away from the travel direction, the more speed is lost, like a hockey stop. It uses the ground normal, so it also works on slopes.

5. **Ski Stabilizer** – Levels the ski in the air, limits how far it can tilt so the player cannot flip over, and pushes the player back up if the ski clips through the ground.

| Turning | Swing Boost | Lean Boost |
|:-------:|:-----------:|:----------:|
| <img src="Pictures/turning.gif" width="270"> | <img src="Pictures/Boosting2.gif" width="270"> | <img src="Pictures/LeanBoost.gif" width="270"> |

## Controls

| PC | VR (Meta Quest 3) |
|----|-------------------|
| <kbd>A</kbd> Turn left<br><kbd>D</kbd> Turn right<br><kbd>Space</kbd> Boost | **Left / right trigger** — turn left / right<br>**Grip both controllers and swing both hands down** — boost<br>**Lean your head forward while going downhill** — extra speed |

## Features

### Movement
* Rigidbody-based skiing with velocity-preserving turns

* Turn braking, so sharp turns cost speed

* Maximum speed limit and ground detection

### VR Boost Controls
* Swing both hands downward to boost

* Lean the head forward to gain speed downhill

* Boost cooldown to prevent spamming

### Ski Physics
* Edge grip that stops sideways sliding

* Skidding that slows the player when the skis point away from the travel direction

## Requirements
* Unity version 6000.3.24f1 or above

* Meta Quest 3 + OpenXR

## Installation
1. Clone the repository

2. Open the project in Unity

3. Connect your headset through Link

4. Open the main scene: `Assets/Scene/MainMenu`

5. Press Play

## Future Improvements

* Adding NPCs as distractions on the slope

* Adding sound distractions

* Adding changing weather and visibility conditions
