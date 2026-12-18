class_name CharacterState
extends Resource

@export var character_id: String = ""
@export var trust: int = 50
@export var stress: int = 0
@export var fatigue: int = 0
@export var bond_level: String = "Colleague"
@export var revealed_traits: Array[String] = []
@export var hidden_traits: Array[String] = []
@export var arc_stage: int = 0
@export var arc_status: String = "not_started"

func change_trust(delta: int) -> void:
	trust = clampi(trust + delta, 0, 100)
