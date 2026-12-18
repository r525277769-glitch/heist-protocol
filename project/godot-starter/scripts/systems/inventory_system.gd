extends Node

signal money_changed(new_amount: int)
signal item_added(item_id: String)
signal item_removed(item_id: String)

var money: int = 0
var items: Dictionary = {}

func add_money(amount: int) -> void:
	money += amount
	money_changed.emit(money)

func spend_money(amount: int) -> bool:
	if money < amount:
		return false
	money -= amount
	money_changed.emit(money)
	return true

func add_item(item_id: String, item_name: String, item_type: String, quantity: int = 1) -> void:
	if items.has(item_id):
		items[item_id]["quantity"] += quantity
	else:
		items[item_id] = {
			"id": item_id,
			"name": item_name,
			"type": item_type,
			"quantity": quantity
		}
		item_added.emit(item_id)

func has_item(item_id: String) -> bool:
	return items.has(item_id) and items[item_id]["quantity"] > 0
