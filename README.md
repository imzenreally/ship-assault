# ShipAssault

A 2D asymmetrical shooter where one team assaults a ship and the other defends it.

## Game Info

- **Assault Team**: 5 units trying to capture the Bridge and Engine Room
- **Defense Team**: 5 units trying to kill all boarders
- **Weapons**: M500 Shotgun, M9 Pistol, Water Cannon, M14 Rifle

## Controls

| Action | Key |
|--------|-----|
| Move | WASD or Arrow Keys |
| Aim | Mouse |
| Fire | Space |
| Reload | R |
| Pause | Escape |

## How to Run

### Prerequisites
- Unity Hub installed
- Unity 2022.3 or later

### Steps
1. Open Unity Hub
2. Click "Add" and select this project folder
3. Wait for Unity to import the project
4. Go to `File > Build Settings`
5. Select your platform (Windows or Mac)
6. Click "Build And Run" or "Build"

### Windows Build
- Target: PC, Mac & Linux Standalone
- Architecture: x86_64
- Output: `ShipAssault.exe`

### Mac Build
- Target: PC, Mac & Linux Standalone
- Architecture: x86_64 or Universal
- Output: `ShipAssault.app`

## Project Structure

```
ship-assault/
├── Assets/
│   ├── Scripts/
│   │   ├── Systems/      # Core systems (Audio, Input, Weapon base)
│   │   ├── Game/         # Game logic (Managers, Objectives)
│   │   └── UI/           # User interface
│   ├── Scenes/           # Unity scenes
│   └── Audio/            # Sound effects
├── ProjectSettings/      # Unity settings
├── Scenes/               # Scene files
├── README.md
├── BUILD.md
├── DOCUMENTATION.md
└── package.json
```

## Development

Built with Unity 2022+ using C#. No external packages required.

## Weapon Types

| Weapon | Range | Damage | Fire Rate | Special |
|--------|-------|--------|-----------|---------|
| M500 Shotgun | Short | High | Slow | Spread shots |
| M9 Pistol | Medium | Low | Fast | Balanced |
| Water Cannon | Medium | Low | Med | Knockback |
| M14 Rifle | Long | Med | Fast | Precise |

## Game Mechanics

### Win Conditions

**Assault Team Wins:**
- Capture both Bridge and Engine Room, OR
- Eliminate all Defense units

**Defense Team Wins:**
- Eliminate all Assault units

### Zone Capture
- Units must stay within the zone radius
- Capture takes 10 seconds of continuous presence
- Captured zones change color to reflect ownership

## License

MIT License
