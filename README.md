# Project 3 — Tilt Maze (Labyrinthe à bascule)

Unity 6 (6000.3.x) — Group: *NAME 1*, *NAME 2*

A wooden board is tilted to roll a ball through a maze, avoid the holes and reach the finish.
Three levels, a timer and a best time per level.

## How to open the project
1. Unzip the archive.
2. In Unity Hub: **Add > Add project from disk**, then select the unzipped folder
   (the one that contains `Assets`, `Packages` and `ProjectSettings`).
3. The first load can take a few minutes. If Unity asks to restart (Input System), accept.
4. Open `Assets/Scenes/Niveau1.unity` and press **Play**.

If the keys do not respond: *Edit > Project Settings > Player > Other Settings >
Active Input Handling = Both*.

## Controls (keyboard and gamepad trigger the same actions)
| Action | Keyboard | Gamepad |
|---|---|---|
| Tilt the board | Arrow keys, WASD or ZQSD | Left stick or D-pad |
| Pause / resume | Esc or P | Start |
| Pause menu | Mouse or keyboard | Stick + A |

## How to play
- Tilt the board so the ball rolls from the **blue** square (start) to the **green** square (finish).
- Black squares are **holes**: the ball falls and is put back on the last **yellow**
  checkpoint it touched (or the start).
- The timer starts with the level. Finishing a level saves the time if it is a new best
  (one `PlayerPrefs` key per level) and loads the next level after a short delay.
- After level 3 the game goes back to level 1.
- The pause menu (`Time.timeScale = 0`) has **Resume**, **Restart**, **Quit** and shows the best times.

## Project structure
- `BoardTilt` — reads the 2D "Tilt" action, limits the angle to ±15°, rotates the kinematic
  Rigidbody with `MoveRotation` in `FixedUpdate` (angles kept as floats, converted to a quaternion).
- `BallRespawn`, `HoleTrigger`, `Checkpoint` — holes and checkpoints (array of `Transform`).
- `GoalTrigger` — raises the `LevelCompleted` event.
- `GameManager` — single instance (`DontDestroyOnLoad`), timer, best times, level order.
- `LevelLoader` — scene loading using the Build Profile scene list.
- `HUD`, `PauseMenu`, `GameInput`, `UIInputBootstrap` — UI and input.
- `DemoPilot` — optional autopilot used only to record a demo (Auto Play is **disabled**
  in the delivered scenes; press **F2** in play mode to toggle it).
- `Editor/ProjectBuilder` — editor tool that generated the three scenes
  (menu *Tools > Labyrinthe > Générer le projet*; regenerating overwrites the scenes).

## Unity 6 names used
`Rigidbody.linearVelocity`, `PhysicsMaterial`, `FindFirstObjectByType`, Build Profiles scene list.

## Known bugs / limitations
- The ball can occasionally bounce or catch slightly where two floor pieces meet.
- The demo autopilot (`DemoPilot`) is a recording helper, not part of the game itself.
- There is no main menu scene: the game starts directly on level 1.
- *Add here any other bug you observe while testing.*

## Demo video
`Recordings/Movie_001.mp4` (or the file delivered with the project).
