# Battleship (C#)

A console-based Battleship game written in C# as coursework at Kauno kolegija.

> **Note:** In-game console messages and generated log files are currently in Lithuanian.

## Game Rules

### Board
- Size ranges from **8×8** to **20×20**.
- Each cell is identified by a column letter and a row number (e.g., `A1`, `B5`).

### Default Ships
- 1 ship — 4 cells long
- 2 ships — 3 cells long
- 3 ships — 2 cells long
- 4 ships — 1 cell long

### Ship Placement Rules
- Ships cannot extend beyond the board boundaries.
- Ships cannot overlap with other ships.
- At least one empty cell must separate ships (including diagonally).

### Gameplay
- Players take turns making moves.
- Hitting an enemy ship grants an additional turn.
- The game ends when all of one player's ships are sunk.

### Special Bombs
- Each player starts with **2 Radars** and **2 Explosive Waves**.
- **Radar:** Reveals a random-sized portion of enemy territory.
- **Explosive Wave:** Destroys the surrounding 8 cells (a 3×3 area) around the hit coordinate.

### Symbols
- Hit: `X`
- Miss: `O`
- Ship: `#`

## Game Flow
1. Configure game rules (board size, number of ships, number of special bombs).
2. Player 1 places their ships.
3. Player 2 places their ships.
4. Players take turns making moves.
5. Full game progress is recorded in a log file.

## How to Run
Compile and run the project using Visual Studio or the command line:

```bash
dotnet build
dotnet run