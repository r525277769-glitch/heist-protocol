using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class InventoryItem
{
    public string itemId;
    public string itemName;
    public int quantity;
    public string itemType; // "gear", "consumable", "key", "info"
}

public class InventorySystem : MonoBehaviour
{
    public static InventorySystem Instance { get; private set; }

    private Dictionary<string, InventoryItem> items = new Dictionary<string, InventoryItem>();
    public int Money { get; private set; } = 0;

    public event Action<int> OnMoneyChanged;
    public event Action<InventoryItem> OnItemAdded;
    public event Action<string> OnItemRemoved;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddMoney(int amount)
    {
        Money += amount;
        OnMoneyChanged?.Invoke(Money);
    }

    public bool SpendMoney(int amount)
    {
        if (Money < amount) return false;
        Money -= amount;
        OnMoneyChanged?.Invoke(Money);
        return true;
    }

    public void AddItem(string itemId, string itemName, string itemType, int quantity = 1)
    {
        if (items.ContainsKey(itemId))
        {
            items[itemId].quantity += quantity;
        }
        else
        {
            var item = new InventoryItem
            {
                itemId = itemId,
                itemName = itemName,
                itemType = itemType,
                quantity = quantity
            };
            items[itemId] = item;
            OnItemAdded?.Invoke(item);
        }
    }

    public bool HasItem(string itemId)
    {
        return items.ContainsKey(itemId) && items[itemId].quantity > 0;
    }

    public bool RemoveItem(string itemId, int quantity = 1)
    {
        if (!items.ContainsKey(itemId) || items[itemId].quantity < quantity)
            return false;

        items[itemId].quantity -= quantity;
        if (items[itemId].quantity <= 0)
        {
            items.Remove(itemId);
            OnItemRemoved?.Invoke(itemId);
        }
        return true;
    }

    public List<InventoryItem> GetAllItems()
    {
        return new List<InventoryItem>(items.Values);
    }
}
