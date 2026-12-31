# Pac-Dessert1436's Winter Solstice Minigame

> **Note on Artwork:** The visual design of the minigame is currently half-done, still rough placeholder work-in-progress: the player sprite, the item sheet, and the colorful tangyuan sheet are drafts and will be polished before release.

## Description

A tiny arcade minigame themed around the **Winter Solstice Festival (冬至)** — the longest night of the year, when families across China gather to share a warm table of dumplings and colorful glutinous rice balls, *tangyuan*. In this game, the tangyuan have rolled off the table and come to life.

You are the hungry kid at the table. Gather dumpling for points while the **colorful tangyuan** drift around chasing you. Survive as long as you can — the round only ends when the clock runs out.

### Initial Commit on Dec 31 2026

- Created core game classes: `Actor`, `GameManager`, `Renderer`, and `AudioPlayer`.
- Implemented **full game logic** including player movement, enemy behavior, and collectible mechanics.
- Added sound effects and background music using NAudio.
- Designed game UI with HUD elements and title screen.
- Included assets such as sprites and audio files for gameplay.
- Established project structure with `.gitignore`, `README.md`, and `LICENSE` files.

## How to Play

This project requires [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

First, clone the repository:
```bash
git clone https://github.com/Pac-Dessert1436/VBPGE-Winter-Solstice-Minigame.git
cd VBPGE-Winter-Solstice-Minigame
```

Then run the game after restoring the project dependencies:
```bash
dotnet restore
dotnet run
```

### Rules

- The round starts with **45 seconds** ticking down.
- **Collect every dumpling** on the table to clear the level: you gain **+10 seconds** and a fresh set of treats is spread out.
- If you **bump into a colorful tangyuan**, both of you are knocked back in opposite directions and the clock loses **5 seconds**. Tangyuan are kept a polite distance apart at all times, so they never clump into a swarm.
- Grab a festival snack for a temporary shield: while it is active, bumping tangyuan splats them for bonus points instead of costing you time.
- The game ends **only when the remaining time reaches zero**.

### Controls

- Hold the left mouse button and move the pointer to steer.
- **Enter / Space / click** — start or restart. **P** — pause. **Escape** — quit.

## Asset Credits

- Background Music: _The Undefeated_ from [Chiptune Music for Arcade Games](https://opengameart.org/content/chiptune-music-for-arcade-games) by **Oblidivm**, licensed under **CC-BY 4.0**
- Sound effects: [512 Sound Effects (8-bit style)](https://opengameart.org/content/512-sound-effects-8-bit-style) by **SubspaceAudio**, licensed under **CC0 1.0 Universal**

## License

BSD 3-Clause License. See [LICENSE](LICENSE) for details.