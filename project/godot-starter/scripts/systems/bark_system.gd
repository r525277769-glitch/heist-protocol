extends Node

var barks: Dictionary = {}

func register_barks(character_id: String, situation: String, lines: Array) -> void:
	var key = character_id + ":" + situation
	barks[key] = lines

func get_bark(character_id: String, situation: String) -> String:
	var key = character_id + ":" + situation
	if barks.has(key) and barks[key].size() > 0:
		return barks[key][randi() % barks[key].size()]
	return ""

func play_bark(character_id: String, situation: String) -> void:
	var line = get_bark(character_id, situation)
	if line != "":
		print("[Bark] %s: %s" % [character_id, line])
