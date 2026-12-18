# Unity Starter — Heist Protocol

## Рекомендуемая структура папок

```
Assets/
├── Scripts/
│   ├── Core/
│   │   ├── GameManager.cs
│   │   ├── SaveSystem.cs
│   │   └── EventBus.cs
│   ├── Characters/
│   │   ├── CharacterData.cs
│   │   ├── CharacterState.cs
│   │   └── RelationshipSystem.cs
│   ├── Heist/
│   │   ├── HeistData.cs
│   │   ├── HeistManager.cs
│   │   └── ApproachType.cs
│   ├── Dialogue/
│   │   ├── DialogueSystem.cs
│   │   └── DialogueNode.cs
│   └── UI/
├── ScriptableObjects/
│   ├── Characters/
│   └── Heists/
├── Scenes/
│   ├── Boot.unity
│   ├── MainMenu.unity
│   ├── Safehouse.unity
│   └── Heist_01.unity
└── Prefabs/
```

## Первые классы для реализации

1. `CharacterData` (ScriptableObject) — статичные данные
2. `CharacterState` — runtime состояние (trust, stress и т.д.)
3. `RelationshipSystem` — изменение доверия и реакции
4. `HeistData` + `HeistManager`
5. Простой `DialogueSystem`

## Приоритет

Сначала поднять Safehouse + возможность говорить с персонажами и видеть изменение Trust.  
Потом уже первое ограбление.
