extends Node

signal trust_changed(character_id: String, new_trust: int, reason: String)

var states: Dictionary = {}

func get_state(character_id: String) -> CharacterState:
	if not states.has(character_id):
		var new_state = CharacterState.new()
		new_state.character_id = character_id
		states[character_id] = new_state
	return states[character_id]

func modify_trust(character_id: String, delta: int, reason: String = "") -> void:
	var state = get_state(character_id)
	state.change_trust(delta)
	trust_changed.emit(character_id, state.trust, reason)
	print("[Relationship] %s trust %+d -> %d (%s)" % [character_id, delta, state.trust, reason])

func get_trust(character_id: String) -> int:
	return get_state(character_id).trust
