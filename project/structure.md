# Рекомендуемая структура проекта

## Вариант A — Unity (рекомендуется)

```
HeistProtocol/
├── Assets/
│   ├── Scripts/
│   │   ├── Core/
│   │   ├── Characters/
│   │   ├── Heist/
│   │   ├── UI/
│   │   ├── Dialogue/
│   │   └── Systems/
│   │       ├── Relationships/
│   │       ├── Economy/
│   │       └── Progression/
│   ├── Prefabs/
│   ├── Scenes/
│   │   ├── MainMenu/
│   │   ├── Safehouse/
│   │   ├── Heist_01/
│   │   └── ...
│   ├── ScriptableObjects/
│   │   ├── Characters/
│   │   ├── Heists/
│   │   └── Items/
│   ├── Art/
│   ├── Audio/
│   └── Resources/
├── Packages/
└── ProjectSettings/
```

## Вариант B — Godot 4

```
heist_protocol/
├── scenes/
│   ├── main_menu/
│   ├── safehouse/
│   └── heists/
├── scripts/
│   ├── characters/
│   ├── systems/
│   ├── heist/
│   └── ui/
├── resources/
│   ├── characters/
│   ├── heists/
│   └── items/
├── assets/
└── project.godot
```

---

## Приоритет разработки (рекомендуемый порядок)

1. Базовая структура сцен + переходы
2. Система персонажей и отношений (данные)
3. Диалоговая система
4. Система планирования ограбления (UI + логика)
5. Первое простое ограбление (прототип геймплея)
6. Прогрессия и экономика
7. Полировка и дополнительные ограбления
