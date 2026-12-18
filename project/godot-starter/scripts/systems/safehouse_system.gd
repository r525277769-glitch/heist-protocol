extends Node

signal safehouse_changed(id: String)
signal character_interaction(character_id: String)

var current_safehouse_id: String = "Safehouse_01"
var available_characters: Array[String] = []

func set_safehouse(id: String) -> void:
	current_safehouse_id = id
	safehouse_changed.emit(id)
	print("[Safehouse] Changed to: ", id)

func set_available_characters(character_ids: Array[String]) -> void:
	available_characters = character_ids.duplicate()

func get_available_characters() -> Array[String]:
	return available_characters.duplicate()

func interact_with_character(character_id: String) -> void:
	if character_id not in available_characters:
		push_warning("[Safehouse] Character not available: " + character_id)
		return
	character_interaction.emit(character_id)
	print("[Safehouse] Interaction started with: ", character_id)
