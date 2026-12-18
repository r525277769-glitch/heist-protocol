# Технические структуры данных

## Система отношений (Relationships)

### Основные данные персонажа

```json
{
  "id": "sofia_doc",
  "name": "София",
  "codename": "Док",
  "trust": 45,
  "bondLevel": "Colleague",
  "stress": 30,
  "fatigue": 10,
  "hiddenTraits": ["addiction_painkillers", "guilt_past_patient"],
  "revealedTraits": [],
  "personalArc": {
    "id": "white_noise",
    "stage": 1,
    "status": "in_progress",
    "flags": {}
  },
  "relationshipHistory": []
}
```

### Возможные уровни Bond

- Stranger
- Colleague
- Partner
- Close
- Family
- Hostile

### Событие изменения доверия

```json
{
  "timestamp": "2026-12-18T21:00:00Z",
  "characterId": "sofia_doc",
  "delta": +8,
  "reason": "Player noticed addiction and offered help without pressure",
  "missionId": null,
  "dialogueId": "sofia_talk_01"
}
```

---

## Структура ограбления (Heist)

```json
{
  "id": "heist_01_glass_safe",
  "name": "Стеклянный сейф",
  "act": 1,
  "difficulty": 1,
  "approaches": ["stealth", "social", "hybrid"],
  "requiredRoles": ["infiltrator", "hacker", "support"],
  "timeLimit": null,
  "complications": [
    {
      "id": "extra_patrol",
      "chance": 0.25,
      "conditions": []
    }
  ],
  "rewards": {
    "money": 12000,
    "items": ["data_drive_01"],
    "reputation": 5
  },
  "storyFlagsOnSuccess": ["got_first_drive"],
  "storyFlagsOnFail": ["heat_increased"]
}
```

---

## Протагонист

```json
{
  "id": "protagonist",
  "chosenCharacter": "kai_ghost",
  "stats": {
    "stealth": 7,
    "combat": 5,
    "tech": 4,
    "social": 3,
    "leadership": 6
  },
  "traits": ["disciplined", "closed_off"],
  "personalFlags": {}
}
```

---

## Рекомендации по реализации

### Unity
- Использовать ScriptableObjects для персонажей, ограблений и арок
- Runtime-состояние хранить в отдельных Serializable классах + сохранять в JSON/Binary

### Godot
- Resource-классы для статичных данных
- Сохранение через ConfigFile или JSON

---

**Следующий технический шаг:**  
Сделать простую тестовую сцену, где можно менять trust персонажа и видеть реакцию.
