extends Node

enum Approach { STEALTH, LOUD, HYBRID, SOCIAL }
enum State { PLANNING, IN_PROGRESS, SUCCESS, FAILED, ABORTED }

signal state_changed(new_state: State)

var current_state: State = State.PLANNING
var selected_approach: Approach = Approach.STEALTH

func select_approach(approach: Approach) -> void:
	selected_approach = approach
	print("[Heist] Approach selected: ", approach)

func begin_heist() -> void:
	_set_state(State.IN_PROGRESS)

func complete_heist(success: bool) -> void:
	_set_state(State.SUCCESS if success else State.FAILED)

func abort_heist() -> void:
	_set_state(State.ABORTED)

func _set_state(new_state: State) -> void:
	current_state = new_state
	state_changed.emit(new_state)
	print("[Heist] State: ", new_state)
