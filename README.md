# Mini Assignment 1: Robot Vacuum

## Overview

Build a small turn-based console game. The player controls a robot vacuum in a flat drawn on a grid. The robot must
clean every patch of dust before its battery runs out. A cat wanders around and leaves new dust behind, and a dog
chases the robot and bites it. A charging station restores the battery.

The game runs through terminal commands. Start a game on a generated flat, move and clean, save the game and continue
it after restarting the application.

The starter supplies a map model, a generator and a text format for maps. Your task is to turn that map preview into
a complete game: command handling, the robot, the pets, turns, and save/load.

This is an **individual** assignment that replaces Assignments 1 and 2 at a smaller scale. It practises the same
competencies as Assignment 1: SOLID, composition, focused interfaces and architectural boundaries.

## Design goal

Keep the game rules separate from the console and from the file system. Adding a new kind of pet must take a new class
and one line where pets are created, without changing the game loop, the turn order or the existing pets. Choose and
justify your design.

**Where requirements are ambiguous or incomplete, you may decide; document the choice and reasoning without
contradicting explicit requirements.**

## Schedule and assessment

- Deadline: **TBD**, the last commit on `main`.
- Use the .NET 10 SDK. See [Supplied starter](#supplied-starter).

**Design quality and understanding take priority over feature completeness.** A smaller working subset with a clear
design that you understand can be rated higher than everything implemented without understanding.

Submit in `main`:

- Working code and `README.md` with build, run and test instructions.
- A manually created architecture description (text, diagram or a photo of a drawing): responsibilities,
  dependencies and the reasons for your decisions.
- Tests for the game rules (see [Tests](#tests)).
- Your full AI histories.

During the individual defense, without AI, you explain a design choice and its trade-offs, trace relevant code, and
implement a focused change, for example a new pet, a new tile or a new command.

## AI rules

The AI rules of Assignment 1 apply unchanged. You design and develop the application yourself and make the
architectural decisions. Use AI for specific questions, feedback, and implementation within your design. **Delegating
the design and implementation to AI, then studying the result, is not permitted.** A prompt such as "make a robot
vacuum game" or "make it SOLID" delegates the design.

**Full AI chats and agent histories are required, graded artifacts:** include requests, responses, corrections and
discarded attempts, in `ai-logs/`. No excerpts or summaries; declare non-use.

## Map

Use the **supplied generator**. A generated flat has three rooms joined by doorways, furniture, one charger, 5–8
patches of dust, one cat and one dog. Every walkable tile is reachable; the dog starts at least four steps away from
the robot. You may change the generator.

Maps also have a text form, one character per tile. Use it for small hand-made maps in tests:

```text
##########
#R..#...*#
#*.c#....#
#..#.....#
#C.*..d..#
##########
```

| Symbol | Tile |
|---|---|
| `#` | Wall or furniture |
| `.` | Floor |
| `*` | Floor with dust |
| `C` | Charging station (floor) |
| `R` | Robot (starts on clean floor) |
| `c` | Cat (starts on clean floor) |
| `d` | Dog (starts on clean floor) |

Display the map with the same symbols, a legend and a status line, and refresh it after every change:

```text
##########
#R..#...*#
#*.c#....#
#..#.....#
#C.*..d..#
##########

R Robot   . Floor   * Dust   # Wall   C Charger   c Cat   d Dog

Turn: 1   Battery: 20/20   AP: 2/2   Dust left: 3
```

Characters hide the tile under them. Coordinates start at `(0, 0)` in the top-left; x increases to the right and y
increases downwards.

## Commands

| Command | Effect | Cost |
|---|---|---|
| `start [seed]` | Start a new game on a generated flat; the same seed gives the same flat | — |
| `move up\|down\|left\|right` | Move one tile | 1 AP, 1 battery |
| `clean` | Remove the dust under the robot | 1 AP, 1 battery |
| `wait` | End the turn | — |
| `save <name>` | Save the game | — |
| `load <name>` | Load a saved game | — |
| `exit` | Quit | — |

You may choose another syntax; document it in `README.md`.

## Robot

- The robot has **2 AP per turn** and a battery of **20/20** at the start.
- Walls, pets and the map edge block movement. The robot may stand on dust, a charger or clean floor.
- A failed action costs nothing: a blocked move, or `clean` on a tile without dust. Report why it failed.
- At 0 AP or after `wait`, the turn ends and the pets act. Unused AP is discarded.
- If the robot ends a turn on a charger (after the pets act), the battery goes up by **5**, to at most 20.

## Pets

After the robot's turn, every pet takes **one step** in a fixed order: the order in which they appear in the map
file, reading left to right and top to bottom. The order is preserved across saves. Pets move horizontally or
vertically, never diagonally. Walls, the robot and other pets block them; pets may walk over dust and chargers.

- **Cat.** Moves to a random free neighbouring tile; if there is none, it stays. When it moves, it leaves dust on the
  tile it left with a probability of **30 %**, unless that tile already has dust or is a charger.
- **Dog.** Moves one tile towards the robot: horizontally if that reduces the distance, otherwise vertically. If that
  tile is blocked, it stays. If the dog is next to the robot after its step (horizontally or vertically, including
  when it was already next to it), it bites: the battery goes down by **3**, to at least 0.

Report every pet action (`Cat moved to (3, 1) and left dust.`, `Dog bit the robot: battery 14/20.`).

The random choices of the cat must be reproducible in tests: the game receives its source of randomness from outside
(for example, a seed or an interface). In your tests, build small maps with `MapText.Parse` instead of generating
them.

## Victory and defeat

- **Victory** as soon as no dust is left, including after the last `clean` that empties the battery.
- **Defeat** as soon as the battery reaches 0 and dust is left, after an action or a bite.
- The game stops immediately, shows `Victory` or `Defeat` with the number of turns, and waits for `start` or `load`.
  A finished game cannot continue; earlier saves remain available.

## Saves

Named saves persist across restarts; the same name overwrites. Save whenever the game waits for a command, including in
the middle of a turn. A save restores the map, dust, robot position, battery, remaining AP, turn number, and every pet
with its type, position and order. After loading, the game continues exactly where it stopped: no AP refill and no pet
actions. A failed load keeps the current game and reports an error. The cat's future random moves do not need to repeat
after loading.

## Tests

Cover at least:

- blocked movement and `clean` on clean floor cost nothing;
- the cat's move and dust with a fixed source of randomness;
- the dog's step towards the robot and its bite;
- charging, victory and defeat;
- save and load restore the same state.

## Supplied starter

Requires the .NET 10 SDK. This starter previews generated maps; gameplay is your assignment.

```sh
dotnet test MiniAssignment1.slnx
dotnet run --project RobotVacuumMapDemo          # a random flat
dotnet run --project RobotVacuumMapDemo -- 42    # the same flat every time
```

- `RobotVacuumMapStarter/Map.cs`: tiles, the robot start, dust and pets. Coordinates start at `(0, 0)` in the
  top-left; x increases to the right and y increases downwards. `Pets` are listed in reading order.
- `RobotVacuumMapStarter/MapGenerator.cs`: `Generate(seed, width, height)` creates a connected flat; the minimum size
  is 12×8 and the default is 20×10.
- `RobotVacuumMapStarter/MapText.cs`: `Parse` reads the text form above and rejects invalid maps (one robot, at least
  one patch of dust, a rectangle, known symbols); `Render` writes a map back.
- `RobotVacuumMapDemo/Program.cs`: generates a flat and prints it.
- `RobotVacuumMapStarter.Tests`: tests of the generator and the text format. Add your own test project or tests next
  to them.

The map contains starting data, not live game state: no battery, AP, turns or saves. You choose how to integrate it
into your game, and you may refactor it.
