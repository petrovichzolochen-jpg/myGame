using UnityEngine;
using TMPro; // Для TextMeshPro

public class InteractiveObject : MonoBehaviour
{
    [Header("=== ОСНОВНЫЕ НАСТРОЙКИ ===")]
    public InteractiveObjectData objectData;
    public string objectID;

    [Header("=== КОМПОНЕНТЫ ===")]
    public SpriteRenderer targetSprite;
    public Collider2D objectCollider;
    
    [Header("=== ПОДСКАЗКА ===")]
    [Tooltip("Текстовое поле для отображения названия объекта")]
    public TextMeshPro nameText;
    
    [Tooltip("Текстовое поле для отображения действия")]
    public TextMeshPro actionText;
    
    [Tooltip("Смещение подсказки относительно объекта (в мировых координатах)")]
    public Vector3 tooltipOffset = new Vector3(0, 1.5f, 0);
    [Header("=== NPC ===")]
public Sprite npcPortrait; // Портрет для диалога
[Header("=== ВИЗУАЛ ДЛЯ ДИАЛОГА ===")]
public GameObject largeNpcPrefab;    // Префаб крупного NPC (со своим SpriteRenderer, масштабом, слоем)
public Sprite dialoguePortrait;     // Портрет для UI
public Vector3 largeSpritePosition; // Позиция

    //[Header("=== СОБЫТИЯ ===")]
   // public UnityEvent onInteractSuccess;
   // public UnityEvent onInteractFail;

    // Приватные поля
    public bool isVisible { get; private set; } = true;
    public bool isInteractable { get; private set; } = false;
    private Color originalColor;
    private Sprite originalSprite;
    private Vector3 originalTooltipPosition;
    private NpcData npcData;

    private void Awake()
    {
        // Автозаполнение компонентов
        if (targetSprite == null)
            targetSprite = GetComponent<SpriteRenderer>();
            
        if (objectCollider == null)
            objectCollider = GetComponent<Collider2D>();
            
        // Генерация ID
        if (string.IsNullOrEmpty(objectID))
        {
            objectID = $"{gameObject.name}_{System.Guid.NewGuid().ToString().Substring(0, 8)}";
        }
        
        // Сохраняем исходные цвета и спрайты
        if (targetSprite != null)
        {
            originalColor = targetSprite.color;
            originalSprite = targetSprite.sprite;
        }
        
        // Запоминаем исходную позицию подсказки
        if (nameText != null)
        {
            originalTooltipPosition = nameText.transform.localPosition;
        }
        
        // Изначально подсказка скрыта
        HideTooltip();
    }

    private void Start()
    {
        CheckVisibility();
        CheckInteractable();
         npcData = GetComponent<NpcData>();
    }

    public void CheckVisibility()
    {
        // TODO: проверка условий появления
        bool shouldBeVisible = true;
        
        if (shouldBeVisible != isVisible)
        {
            isVisible = shouldBeVisible;
            
            if (targetSprite != null)
                targetSprite.enabled = isVisible;
                
            if (objectCollider != null)
                objectCollider.enabled = isVisible;
        }
    }

    public void CheckInteractable()
    {
        if (!isVisible)
        {
            isInteractable = false;
            return;
        }
        
        // TODO: проверка наличия предметов
        isInteractable = true; // Временно всегда доступно
    }

    public void Highlight()
    {
        if (!isVisible || !isInteractable) return;

        // Визуальная подсветка
        if (targetSprite != null)
        {
            if (objectData != null && objectData.highlightedSprite != null)
                targetSprite.sprite = objectData.highlightedSprite;
            else if (objectData != null)
                targetSprite.color = objectData.highlightColor;
            else
                targetSprite.color = Color.white;
        }

        // Показываем подсказку
        ShowTooltip();
    }

    public void Unhighlight()
    {
        // Убираем визуальную подсветку
        if (targetSprite != null)
        {
            targetSprite.sprite = originalSprite;
            targetSprite.color = originalColor;
        }

        // Прячем подсказку
        HideTooltip();
    }

    private void ShowTooltip()
    {
        if (objectData == null) return;

        // Получаем локализованные тексты
        string localizedName = LocalizationManager.Instance?.GetText(objectData.nameKey) ?? $"[{objectData.nameKey}]";
        string localizedAction = LocalizationManager.Instance?.GetText(objectData.actionKey) ?? $"[{objectData.actionKey}]";

        // Обновляем текстовые поля
        if (nameText != null)
        {
            nameText.text = localizedName;
            nameText.gameObject.SetActive(true);
        }
        
        if (actionText != null)
        {
            actionText.text = localizedAction;
            actionText.gameObject.SetActive(true);
        }

        // Позиционируем подсказку над объектом
        PositionTooltip();
    }

    private void HideTooltip()
    {
        if (nameText != null)
            nameText.gameObject.SetActive(false);
            
        if (actionText != null)
            actionText.gameObject.SetActive(false);
    }

    private void PositionTooltip()
    {
        if (nameText == null && actionText == null) return;

        // Рассчитываем позицию над объектом
        Vector3 worldPosition = transform.position + tooltipOffset;
        
        // Если у текста есть RectTransform (для UI в мировом пространстве)
        if (nameText != null && nameText.transform is RectTransform rectTransform)
        {
            rectTransform.position = worldPosition;
        }
    }

    public void OnClick()
    {
         if (!isVisible || !isInteractable) return;

    if (objectData.objectType == ObjectType.NPC)
    {
        // Запустить диалог
        StartDialog();
    }
    else
    {



        Debug.Log($"OnClick вызван для {gameObject.name}");
        if (!isVisible)
        {
            Debug.Log("Объект невидим");
            return;
        } 
        
        if (!isInteractable)
        {
             Debug.Log("Объект недоступен для взаимодействия");
           // onInteractFail?.Invoke();
            return;
        }

        
        Debug.Log("Взаимодействие успешно");

          // Проверяем, есть ли целевая локация
    if (!string.IsNullOrEmpty(objectData.targetLocationName))
    {
        Debug.Log($"Переход на локацию: {objectData.targetLocationName}");
        
        if (LocationManager.Instance != null)
        {
            LocationManager.Instance.SwitchToLocation(objectData.targetLocationName);
        }
        else
        {
            Debug.LogError("LocationManager.Instance не найден!");
        }
    }
    else
    {
        Debug.Log("У объекта не указана целевая локация");
    }

        // TODO: логика взаимодействия (трата предметов, получение наград)
        
      //  onInteractSuccess?.Invoke();
    }
    }

    public void HighlightForAction()
{
    if (!isVisible || !isInteractable) return;
    
    // Визуальная подсветка (без вызова ShowTooltip)
    if (targetSprite != null)
    {
        if (objectData != null && objectData.highlightedSprite != null)
            targetSprite.sprite = objectData.highlightedSprite;
        else if (objectData != null)
            targetSprite.color = objectData.highlightColor;
        else
            targetSprite.color = Color.white;
    }
    
    // НЕ вызываем ShowTooltip() — подсказка не нужна
}
private void StartDialog()
{
    // Получить данные диалога (пока заглушка)
    string[] responses = new string[] { "Привет", "Пока" };
    
    if (UIManager.Instance != null)
    {
        UIManager.Instance.ShowDialog(
    LocalizationManager.Instance.GetText(objectData.nameKey),
    "Тестовый диалог", // позже уйдёт
    responses,
    npcData,           // только NpcData
    this.gameObject
);
    }
     // Скрываем мелкого NPC (этого самого)
    gameObject.SetActive(false);
}

    private void OnDestroy()
    {
        // Убираем подсказку при уничтожении объекта
        HideTooltip();
    }
}