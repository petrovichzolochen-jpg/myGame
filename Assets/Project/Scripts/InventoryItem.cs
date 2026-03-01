using UnityEngine;

// Базовый класс для предметов инвентаря
// Пока минимальная версия, только для того, чтобы скрипты не ругались на отсутствие ссылок
[CreateAssetMenu(fileName = "NewItem", menuName = "Game/Inventory Item")]
public class InventoryItem : ScriptableObject
{
    public string itemName = "Предмет";
    public Sprite icon;
    [TextArea] public string description;
    
    // Будет ли предмет тратиться при использовании
    public bool isConsumable = false;
    
    // Максимальное количество в одном слоте (для стакаемых предметов)
    public int maxStack = 99;
}