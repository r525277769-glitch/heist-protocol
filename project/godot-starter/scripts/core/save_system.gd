extends Node

const SAVE_PATH = "user://heist_protocol_save.json"

func save_game(data: Dictionary) -> void:
	var file = FileAccess.open(SAVE_PATH, FileAccess.WRITE)
	if file == null:
		push_error("[SaveSystem] Failed to open save file for writing")
		return
	file.store_string(JSON.stringify(data, "\t"))
	file.close()
	print("[SaveSystem] Game saved")

func load_game() -> Dictionary:
	if not FileAccess.file_exists(SAVE_PATH):
		print("[SaveSystem] No save file found")
		return {}
	var file = FileAccess.open(SAVE_PATH, FileAccess.READ)
	if file == null:
		push_error("[SaveSystem] Failed to open save file")
		return {}
	var content = file.get_as_text()
	file.close()
	var json = JSON.new()
	var error = json.parse(content)
	if error != OK:
		push_error("[SaveSystem] Parse error")
		return {}
	print("[SaveSystem] Game loaded")
	return json.data

func has_save() -> bool:
	return FileAccess.file_exists(SAVE_PATH)

func delete_save() -> void:
	if FileAccess.file_exists(SAVE_PATH):
		DirAccess.remove_absolute(SAVE_PATH)
		print("[SaveSystem] Save deleted")
