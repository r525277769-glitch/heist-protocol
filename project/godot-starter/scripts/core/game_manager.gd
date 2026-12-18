extends Node

var current_act: String = "Act1"
var current_safehouse: String = "Safehouse_01"
var protagonist_id: String = ""

func set_act(act_id: String) -> void:
	current_act = act_id
	print("[Game] Act changed to: ", act_id)

func change_safehouse(safehouse_id: String) -> void:
	current_safehouse = safehouse_id
	print("[Game] Safehouse changed to: ", safehouse_id)

func set_protagonist(id: String) -> void:
	protagonist_id = id
