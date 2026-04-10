# ShipAssault - Build Instructions

## Prerequisites

- Unity Hub 2022.3 or later
- Unity Editor installed for Windows or Mac

## Building for Windows

1. Open Unity Hub
2. Open the ShipAssault project
3. Go to `File > Build Settings`
4. Select `PC, Mac & Linux Standalone` as target platform
5. Click `Switch Platform`
6. Set Architecture to `x86_64`
7. Click `Build` and choose a location for the executable

## Building for Mac

1. Open Unity Hub
2. Open the ShipAssault project
3. Go to `File > Build Settings`
4. Select `PC, Mac & Linux Standalone` as target platform
5. Click `Switch Platform`
6. Set Architecture to `x86_64` or `Universal`
7. Check `Include Dev Console` if needed
8. Click `Build` and choose a location

## Running

- **Windows**: Run `ShipAssault.exe`
- **Mac**: Double-click the `ShipAssault` application

## Game Controls

| Action | Key |
|--------|-----|
| Move | WASD or Arrow Keys |
| Aim | Mouse |
| Fire | Space |
| Reload | R |
| Pause | Escape |

## Weapon Types

| Weapon | Range | Damage | Fire Rate | Special |
|--------|-------|--------|-----------|---------|
| M500 Shotgun | Short | High | Slow | Spread shots |
| M9 Pistol | Medium | Low | Fast | Balanced |
| Water Cannon | Medium | Low | Med | Knockback |
| M14 Rifle | Long | Med | Fast | Precise |

## Project Structure

```
Assets/
├── Scripts/        # C# game scripts
├── Scenes/         # Unity scenes
├── Sprites/        # 2D graphics
├── Audio/          # Sound effects
└── Resources/      # Project resources

Scenes/
├── Menu.unity      # Loadout selection
└── Game.unity      # Main game

ProjectSettings/    # Unity project settings
```
