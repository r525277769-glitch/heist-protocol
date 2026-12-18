extends Node

var flags: Dictionary = {}

func set_flag(flag: String) -> void:
	if not flags.has(flag):
		flags[flag] = true
		print("[StoryFlags] Set: ", flag)

func has_flag(flag: String) -> bool:
	return flags.get(flag, false)

func remove_flag(flag: String) -> void:
	if flags.has(flag):
		flags.erase(flag)
		print("[StoryFlags] Removed: ", flag)

func get_all_flags() -> Array:
	return flags.keys()

func load_flags(saved_flags: Array) -> void:
	flags.clear()
	for f in saved_flags:
		flags[f] = true
