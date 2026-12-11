![Horror Game Banner](Assets/Sprites/mainMenu.jpg)

# 🧟 Grandma Horror Prototype

An intense mobile horror game built in Unity where the player must escape from a haunted house while being hunted by a terrifying Grandma AI. Hide, stay quiet, and find the keys to survive. One wrong move—and you're caught.

---

## 🎮 Overview

This is a fully functional horror game prototype developed in Unity. The game features a dynamic AI system, stealth mechanics, interaction system, and escape logic — all tailored for mobile gameplay.

> 📱 **Platform:** Android (Portrait)  
> 🛠️ **Engine:** Unity  
> 🤖 **AI:** Sound-based patrol and chase logic

---

## 🧩 Features

- 👵 **Grandma AI** — Hears sounds, investigates, and chases the player
- 🔦 **Interaction System** — Pick up keys, unlock doors, hide in closets
- ⏱️ **Escape Timer** — Tracks how long you take to escape
- 📸 **Death Camera** — Dramatic camera fall effect when caught
- 🧠 **Tutorial Flow** — Player-guided onboarding with PlayerPrefs
- 🕹️ **Mobile Controls** — Joystick, crouch, run, and interact buttons
- 🗝️ **Escape Mechanic** — Collect items and unlock the main gate to win

---

## 🕹️ How to Play

1. Move using the joystick.
2. Interact with doors and objects using the interact button.
3. Avoid Grandma — stay silent and out of sight.
4. Unlock the final door and escape before she finds you.
5. If caught, a death scene will trigger. Try again!

---

## 🚀 Getting Started

### Prerequisites

- Unity 2021.3+ or newer
- Android Build Support

### Installation

1. Clone the repo:
   ```bash
   git clone https://github.com/muzammalmehar/Granny-Horror-Unity-game-prototype.git


---

## 🕶️ Stealth tool update

This fork adds a stealth interaction using two collectible tools:

- **Hammer** — a short overhead action and a forward knockdown pose.
- **Cutters** — a distinct quick snipping action and a sideways knockdown pose.
- The separate mobile action button appears only when the player is behind Grandma, within the configured range, not hidden, and not detected by her.
- The tools are collected with the existing interaction control, automatically equipped, and displayed in front of the camera. After collecting both, a second button switches the selected tool.
- Grandma recovers after the selected difficulty's stun timer. The default profile follows the original crossbow stun timings; an Inspector option also provides the original shotgun timing profile.

See [BUILD-ANDROID.md](BUILD-ANDROID.md) for the Android APK workflow and phone installation steps.
