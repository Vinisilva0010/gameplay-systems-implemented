# 🚀 Space Defender System - Technical Assessment

A modular, physics-based top-down shooter prototype developed to evaluate gameplay systems architecture, directional logic, and clean code practices.

## 📋 Project Overview
This project implements a scalable combat system focusing on vector mathematics for hit detection rather than relying solely on physics colliders. The architecture prioritizes separation of concerns, ensuring that Input, Physics, and Combat Logic are decoupled.

**Engine:** Unity 6 (6000.0.2f1)
**Language:** C#
**Input:** Unity New Input System

## ⚙️ Key Features Implemented

### 1. Inertial Movement System (Physics-Based)
- **Fluid Navigation:** Implements `Rigidbody2D` with linear velocity interpolation to achieve smooth acceleration and deceleration.
- **Drift Mechanics:** Simulates space inertia, preventing instant stops and adding weight to the player ship.

### 2. Vector-Based Directional Shields
- **Math over Physics:** Instead of using 4 separate colliders for shield detection, the system uses `transform.InverseTransformPoint` to calculate the attack vector relative to the ship's local rotation.
- **Accuracy:** Determines impact quadrants (Front, Back, Left, Right) mathematically, ensuring 100% accuracy regardless of the ship's current rotation or angular velocity.

### 3. Smart Turret AI
- **Restricted Arc Fire:** The enemy station calculates the dot product/angle to the player and only engages within a strict 90° forward-facing cone.
- **Target Tracking:** Smooth damping rotation towards the player target within engagement range.

## 📂 Architecture & File Structure
The project follows a strict folder structure to maintain readability:

- `Scripts/`: Contains all C# logic.
  - `PlayerShip.cs`: Handles physics and input interpretation.
  - `ShieldSystem.cs`: Handles damage logic and visual feedback routines.
  - `EnemyStation.cs`: Handles AI state and weapon restrictions.
  - `Projectile.cs`: Handles object pooling lifecycle (simulated) and collision events.
- `Prefabs/`: Pre-configured GameObjects for modularity.
- `Settings/`: Input Action Assets and Render Pipeline settings.

## 🚀 How to Run
1. Clone this repository.
2. Open the folder via **Unity Hub** (Unity 6 recommended).
3. Open `Scenes/SampleScene`.
4. Press **Play**.

## 🎮 Controls
- **WASD:** Move Ship
- **Gameplay:** Navigate around the enemy station. The station will only fire when you are in front of it. Shield segments will flash red upon impact based on the hit direction.