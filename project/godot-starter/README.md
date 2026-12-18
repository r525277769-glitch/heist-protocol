# Godot 4 Starter — Heist Protocol

## Структура

```
godot-starter/
├── scripts/
│   ├── core/
│   │   ├── game_manager.gd
│   │   └── save_system.gd
│   ├── characters/
│   │   ├── character_state.gd
│   │   └── relationship_system.gd
│   ├── heist/
│   │   └── heist_manager.gd
│   └── systems/
│       ├── inventory_system.gd
│       └── reputation_system.gd
├── resources/
│   └── characters/
└── scenes/
```

## Приоритет реализации в Godot

1. RelationshipSystem + CharacterState
2. Простая диалоговая система
3. Safehouse-сцена с возможностью говорить с персонажами
4. HeistManager
5. SaveSystem
