# 3D Platformer

A 3D obstacle-course platformer made in Unity 6 (URP). Play as a chicken guy, run, jump and dash through four levels, collect coins and reach the finish as fast as you can.

## How to play

- Touch **Start** to begin the timer and **Finish** to stop it.
- Hazards and falls lead to Game Over, where you can retry or return to the menu. Some obstacles knock you back.
- Finishing a level shows your time and coins, and unlocks the next level.

| Action | Input |
| --- | --- |
| Move | `W A S D` or arrow keys |
| Look | Mouse |
| Jump | `Space` |
| Dash | `Left Shift` |
| Pause / resume | `Escape` |

## Levels and audio

| Level | Theme / highlights | Music |
| --- | --- | --- |
| 1 | Rollers and spinners | Relaxing guitar |
| 2 | Lava | Lava Fox |
| 3 | Ice, sliding movement | Christmas |
| 4 | Densest mix of hazards | Boss fight |

Collecting a coin plays a sound. Menus and Game Over are silent.

## Setup

1. Clone: `git clone https://github.com/Melkinator/midterm-project-game-dev.git`
2. Open the folder with Unity **6000.3.8f1**.
3. Open `Assets/POLY STYLE - Platformer Starter Pack/Platformer Starter Pack_URP/Scene/MainMenu.unity` and press **Play**.

To build for Windows x86_64, keep these scenes in Build Settings, in order: `MainMenu`, `Level1`, `Level2`, `Level3`, `Level4`, `GameOver`.

## Download

[Google Drive submission folder](https://drive.google.com/drive/folders/1-6zwa2rdH5C2xfD1VT1F1FbYzT6tZO6Q) (playable build and gameplay video). Extract the whole zip and run the `.exe`. If Windows SmartScreen appears, choose **More info → Run anyway**.

## Project structure

- `Assets/Scripts/`: player, camera, timer and win screen, pause menu, level select, coins and audio.
- `.../Platformer Starter Pack_URP/Scripts/`: menus, death, knockback and moving hazards.
- `Assets/Resources/Audio/`: music and coin sound.
- `Assets/Animations/`: chicken guy Animator controller and jump clip.

## Team

| Member | Contributions |
| --- | --- |
| Nhean Omra | Map layout, level design, Map 2, documentation |
| Ngoun Sovichet | Project setup, player controller, camera, menus, timer, level unlocking, coins |
| Bouy Dara | Hazards, Game Over, knockback, Levels 3 and 4 |
| Chey Naryvety | Chicken guy player and animation, music and sound effects, first coins, project management |

## Credits

- [POLY STYLE - Platformer Starter Pack (URP)](Assets/POLY%20STYLE%20-%20Platformer%20Starter%20Pack/Readme.txt)
- Unity TextMesh Pro
- Audio: idoberg, bombinsound, drowningfizh, chieuk