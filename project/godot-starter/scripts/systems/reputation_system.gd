extends Node

signal reputation_changed(faction: String, new_value: int)

var reputations: Dictionary = {
	"criminal_world": 0,
	"aether": 0,
	"orbis": 0,
	"police_heat": 0
}

func get_reputation(faction: String) -> int:
	return reputations.get(faction, 0)

func modify_reputation(faction: String, delta: int) -> void:
	if not reputations.has(faction):
		reputations[faction] = 0
	reputations[faction] += delta
	reputation_changed.emit(faction, reputations[faction])
	print("[Reputation] %s %+d -> %d" % [faction, delta, reputations[faction]])

func is_high_heat() -> bool:
	return get_reputation("police_heat") >= 70

func is_trusted_by(faction: String, threshold: int = 40) -> bool:
	return get_reputation(faction) >= threshold
