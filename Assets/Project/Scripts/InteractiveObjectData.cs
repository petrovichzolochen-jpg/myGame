using UnityEngine;
using System.Collections.Generic; // Для списков условий (пока не реализовано, но оставим задел)

// Этот атрибут позволяет создавать экземпляры этого класса через меню Unity:
// ПКМ в окне Project -> Create -> Game -> Interactive Object Data

// Типы интерактивных объектов
public enum ObjectType
{
    Default,    // Обычный объект (дверь, сундук, гриб)
    NPC         // Персонаж для диалога
}
[CreateAssetMenu(fileName = "NewInteractiveObject", menuName = "Game/Interactive Object Data")]


public class InteractiveObjectData : ScriptableObject
{
    [Header("=== НАСТРОЙКИ ЛОКАЛИЗАЦИИ ===")]
    [Tooltip("Ключ для названия объекта (например 'mushroom_name'). Будет переведён через LocalizationManager.")]
    public string nameKey;
    
    [Tooltip("Ключ для действия (например 'mushroom_action'). Появится в подсказке или кнопке.")]
    public string actionKey;
    
    [Tooltip("Ключ для описания (необязательно). Можно использовать для более подробных подсказок.")]
    public string descriptionKey;

    [Header("=== ВИЗУАЛЬНЫЕ НАСТРОЙКИ ===")]
    [Tooltip("Цвет подсветки объекта при наведении или активации режима подсветки.")]
    public Color highlightColor = Color.white; // По умолчанию белый (без изменений)
    
    [Tooltip("Обычный спрайт объекта (когда не подсвечен).")]
    public Sprite defaultSprite;
    
    [Tooltip("Спрайт для подсвеченного состояния (если нужна другая текстура, а не просто изменение цвета). Оставьте пустым, если используете только изменение цвета.")]
    public Sprite highlightedSprite;

    [Header("=== НАСТРОЙКИ ВЗАИМОДЕЙСТВИЯ ===")]
    [Tooltip("Если true - предмет будет потрачен при использовании (например, нож сломается).")]
    public bool consumeItemOnUse = false;
    
    [Tooltip("Список предметов, которые ДОЛЖНЫ БЫТЬ у игрока для взаимодействия.")]
    public InventoryItem[] requiredItems;
    
    [Tooltip("Список предметов, которые БУДУТ ПОТРАЧЕНЫ при взаимодействии (если есть).")]
    public InventoryItem[] consumedItems;
    
    [Tooltip("Список предметов, которые ПОЛУЧИТ игрок после взаимодействия.")]
    public InventoryItem[] rewardItems;

    [Header("=== УСЛОВИЯ (пока не реализовано) ===")]
    [Tooltip("Здесь позже будут условия видимости объекта (квесты, время суток и т.д.).")]
    public string[] visibilityConditions; // Заглушка, потом заменим на нормальные условия

    [Header("=== ПЕРЕХОДЫ ===")]
[Tooltip("Название локации для перехода (в пределах текущей сцены)")]
public string targetLocationName;

[Header("=== ДЕЙСТВИЕ ===")]
[Tooltip("Задержка перед выполнением действия (в секундах). Нужна, чтобы игрок увидел подсветку объекта.")]
public float actionDelay = 0.5f;

[Header("=== ТИП ОБЪЕКТА ===")]
public ObjectType objectType = ObjectType.Default;



    // Этот метод вызывается автоматически при создании нового ассета через меню Create
    private void OnValidate()
    {
        // Выводим отладочную информацию в консоль, чтобы сразу было видно, что объект создан
        Debug.Log($"[InteractiveObjectData] Создан новый объект данных: {name}");
        
        // Проверяем, заполнены ли ключи локализации
        if (string.IsNullOrEmpty(nameKey))
        {
            Debug.LogWarning($"[InteractiveObjectData] У объекта {name} не заполнен nameKey! Будет использован ключ по умолчанию.");
        }
        
        if (string.IsNullOrEmpty(actionKey))
        {
            Debug.LogWarning($"[InteractiveObjectData] У объекта {name} не заполнен actionKey! Будет использован ключ по умолчанию.");
        }
        
        // Проверяем визуальные настройки
        if (defaultSprite == null)
        {
            Debug.LogWarning($"[InteractiveObjectData] У объекта {name} не назначен defaultSprite! Объект может быть не виден.");
        }
        
        // Проверяем requiredItems на null (но не на пустоту, пустой список - допустимо)
        if (requiredItems != null && requiredItems.Length > 0)
        {
            Debug.Log($"[InteractiveObjectData] У объекта {name} есть {requiredItems.Length} обязательных предметов.");
            
            // Проверяем, нет ли null в массиве requiredItems
            for (int i = 0; i < requiredItems.Length; i++)
            {
                if (requiredItems[i] == null)
                {
                    Debug.LogError($"[InteractiveObjectData] У объекта {name} в requiredItems на индексе {i} находится null! Исправьте.");
                }
            }
        }
        
        // Аналогично для consumedItems
        if (consumedItems != null && consumedItems.Length > 0)
        {
            Debug.Log($"[InteractiveObjectData] У объекта {name} есть {consumedItems.Length} расходуемых предметов.");
            for (int i = 0; i < consumedItems.Length; i++)
            {
                if (consumedItems[i] == null)
                {
                    Debug.LogError($"[InteractiveObjectData] У объекта {name} в consumedItems на индексе {i} находится null! Исправьте.");
                }
            }
        }
        
        // И для rewardItems
        if (rewardItems != null && rewardItems.Length > 0)
        {
            Debug.Log($"[InteractiveObjectData] У объекта {name} есть {rewardItems.Length} наград.");
            for (int i = 0; i < rewardItems.Length; i++)
            {
                if (rewardItems[i] == null)
                {
                    Debug.LogError($"[InteractiveObjectData] У объекта {name} в rewardItems на индексе {i} находится null! Исправьте.");
                }
            }
        }
        
        // Если включен consumeItemOnUse, но не указаны consumedItems - это подозрительно
        if (consumeItemOnUse && (consumedItems == null || consumedItems.Length == 0))
        {
            Debug.LogWarning($"[InteractiveObjectData] У объекта {name} включен consumeItemOnUse, но не указаны consumedItems! Возможно, вы забыли их добавить.");
        }
    }

    // Вспомогательный метод для получения локализованного названия (будет вызываться из InteractiveObject)
    public string GetLocalizedName()
    {
        if (LocalizationManager.Instance == null)
        {
            Debug.LogError("[InteractiveObjectData] LocalizationManager не найден! Убедитесь, что он есть на сцене.");
            return $"[{nameKey}]";
        }
        
        string localizedName = LocalizationManager.Instance.GetText(nameKey);
        Debug.Log($"[InteractiveObjectData] Получено локализованное название для ключа '{nameKey}': '{localizedName}'");
        return localizedName;
    }

    // Вспомогательный метод для получения локализованного действия
    public string GetLocalizedAction()
    {
        if (LocalizationManager.Instance == null)
        {
            Debug.LogError("[InteractiveObjectData] LocalizationManager не найден!");
            return $"[{actionKey}]";
        }
        
        string localizedAction = LocalizationManager.Instance.GetText(actionKey);
        Debug.Log($"[InteractiveObjectData] Получено локализованное действие для ключа '{actionKey}': '{localizedAction}'");
        return localizedAction;
    }

    // Вспомогательный метод для получения локализованного описания (если ключ пустой - возвращаем пустую строку)
    public string GetLocalizedDescription()
    {
        if (string.IsNullOrEmpty(descriptionKey))
        {
            return string.Empty;
        }
        
        if (LocalizationManager.Instance == null)
        {
            Debug.LogError("[InteractiveObjectData] LocalizationManager не найден!");
            return $"[{descriptionKey}]";
        }
        
        return LocalizationManager.Instance.GetText(descriptionKey);
    }
}