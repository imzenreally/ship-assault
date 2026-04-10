# ShipAssault - Game Documentation

## Overview

ShipAssault is a 2D asymmetrical shooter game where two teams compete:
- **Assault Team**: 5 units trying to capture the Bridge and Engine Room
- **Defense Team**: 5 units trying to eliminate all boarders

## Game Modes

### Asymmetrical Combat
- Assault and Defense have different objectives
- Defense wins by killing all assault units
- Assault wins by capturing both zones OR killing all defense units

## Weapons

### M500 Shotgun
- **Damage**: 25
- **Range**: 8 units
- **Fire Rate**: 0.8 seconds
- **Spread**: 20 degrees
- **Ammo**: 8 shots
- **Knockback**: 15
- **Color**: Reddish
- **Description**: Short-range high-damage spread weapon. Excellent for close-quarters combat.

### M9 Pistol
- **Damage**: 10
- **Range**: 15 units
- **Fire Rate**: 0.25 seconds
- **Spread**: 3 degrees
- **Ammo**: 24 shots
- **Knockback**: 2
- **Color**: Yellowish
- **Description**: Balanced weapon with good range and fast fire rate. Good for medium combat.

### Water Cannon
- **Damage**: 5
- **Range**: 12 units
- **Fire Rate**: 0.5 seconds
- **Spread**: 10 degrees
- **Ammo**: 60 shots
- **Knockback**: 25
- **Color**: Blue
- **Description**: Low damage but strong knockback effect. Can push enemies back and disrupt their position.

### M14 Rifle
- **Damage**: 18
- **Range**: 25 units
- **Fire Rate**: 0.15 seconds
- **Spread**: 5 degrees
- **Ammo**: 40 shots
- **Knockback**: 5
- **Color**: Greenish
- **Description**: Long-range precision weapon. Balanced stats make it effective at various ranges.

## Unit Stats

### Assault Unit
- **Health**: 100
- **Speed**: 5.0
- **Color**: Red
- **AI**: Yes
- **Description**: Faster units that need to reach objectives quickly

### Defense Unit
- **Health**: 100
- **Speed**: 4.5
- **Color**: Blue
- **AI**: Yes
- **Description**: Slightly slower but well-positioned defenders

## Game Zones

### Bridge Zone
- Located at positive Y position
- Requires assault unit presence to capture
- Once captured, displays Assault color
- Must be held briefly to complete capture

### Engine Room
- Located at negative Y position
- Requires assault unit presence to capture
- Once captured, displays Assault color
- Must be held briefly to complete capture

## Win Conditions

### Assault Wins When:
1. Both Bridge and Engine Room are captured, OR
2. All Defense units are eliminated

### Defense Wins When:
1. All Assault units are eliminated

## Controls

| Action | Key |
|--------|-----|
| Move | WASD or Arrow Keys |
| Aim | Mouse |
| Fire Weapon | Space |
| Reload | R |
| Pause | Escape |

## Project Structure

```
ship-assault/
├── Assets/
│   ├── Scripts/
│   │   ├── Systems/      # Core systems (Audio, Input, Weapon base)
│   │   │   ├── AudioSystem.cs
│   │   │   ├── InputManager.cs
│   │   │   ├── Team.cs
│   │   │   ├── UnitData.cs
│   │   │   ├── Unit.cs
│   │   │   ├── WeaponData.cs
│   │   │   ├── Weapon.cs
│   │   │   ├── Bullet.cs
│   │   │   ├── WeaponFactory.cs
│   │   │   ├── UnitFactory.cs
│   │   │   ├── BulletFactory.cs
│   │   │   └── Weapons/
│   │   │       ├── Shotgun.cs
│   │   │       ├── Pistol.cs
│   │   │       ├── Rifle.cs
│   │   │       └── WaterCannon.cs
│   │   ├── Game/         # Game logic (Managers, Objectives)
│   │   │   ├── GameManager.cs
│   │   │   ├── ObjectiveManager.cs
│   │   │   ├── ObjectiveZone.cs
│   │   │   ├── UnitSpawner.cs
│   │   │   ├── StartGameManager.cs
│   │   │   └── SceneSetup.cs
│   │   └── UI/           # User interface
│   │       ├── GameHUD.cs
│   │       └── MainMenuUI.cs
│   ├── Scenes/           # Unity scenes
│   ├── Sprites/          # 2D graphics
│   └── Audio/            # Sound effects
├── ProjectSettings/      # Unity settings
├── Scenes/               # Scene files
├── README.md
├── BUILD.md
├── DOCUMENTATION.md
├── WEAPONS.md
└── package.json
```

## Audio System

### Sound Effects
- `shotgun_shoot` - M500 Shotgun firing
- `pistol_shoot` - M9 Pistol firing
- `rifle_shoot` - M14 Rifle firing
- `water_cannon_shoot` - Water Cannon firing
- `hit` - Unit being hit
- `reload` - Weapon reloading
- `capture` - Zone captured
- `win` - Game won
- `lose` - Game lost

## AudioManager

The AudioSystem automatically loads sounds from the `Assets/Audio` folder. Add sound files with matching names for automatic integration.

## Development Notes

### Adding New Weapons
1. Create a new ScriptableObject of type WeaponData
2. Set the weapon name and properties
3. Add the weapon name to the switch statement in GetWeaponConfig()
4. Add sound name to AudioSystem constants

### Adding New Units
1. Create a new GameObject with Unit component
2. Add Shooter component for AI aiming
3. Add SpriteRenderer for visuals
4. Add CircleCollider2D for collision detection

### Adding New Zones
1. Create a new GameObject with ObjectiveZone component
2. Set the zoneName property
3. Position the zone in the scene
4. Assign to ObjectiveManager in the inspector

## Build Requirements

- Unity Hub 2022.3 or later
- Unity Editor for target platform
- Windows or Mac for deployment

## License

MIT License
