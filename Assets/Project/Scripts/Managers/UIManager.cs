using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("=== ВЕРХНЯЯ ПАНЕЛЬ ===")]
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI locationText;

    [Header("=== ПАНЕЛЬ ДЕЙСТВИЙ ===")]
    public GameObject actionPanel;
    public GameObject actionButtonTemplate;  // Шаблон кнопки действия

    [Header("=== НАВИГАЦИЯ ===")]
    public Button navButton;                  // Кнопка "Навигация"
    public GameObject navListPanel;           // Панель со списком локаций
    public GameObject navButtonTemplate;      // Шаблон кнопки локации

    [Header("=== ДИАЛОГ ===")]
public GameObject dialogPanel;
public TextMeshProUGUI speakerText;
public TextMeshProUGUI messageText;
public GameObject responsesPanel;
public GameObject responseButtonTemplate;
public Image npcPortrait; // новое поле

public Image largeNpcImage;

    private float buttonSpacing = 50f; // Расстояние между кнопками
private float currentButtonY = 0f;  // Текущая позиция по Y
private float buttonHeight = 50f; // Высота кнопки (подберите под свой размер)
private float topMargin = 10f;    // Отступ от верхнего края
private float startY; // Стартовая позиция для первой кнопки
    private bool isNavListVisible = false;
    private GameObject currentNpc; // текущий NPC в диалоге

    private NpcData currentNpcData;        // <-- добавить эту строку

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    private void Start()
    {
        // Подписываемся на события
        if (LocationManager.Instance != null)
        {
            UpdateLocationDisplay(LocationManager.Instance.currentLocation);
            LocationManager.Instance.OnLocationChanged += UpdateActionPanel;
             LocationData currentLoc = LocationManager.Instance.GetCurrentLocation();
        if (currentLoc != null)
        {
            UpdateActionPanel(currentLoc);
        }
                // Получаем RectTransform панели действий
    RectTransform panelRect = actionPanel.GetComponent<RectTransform>();
    
    // Вычисляем стартовую позицию:
    // Высота панели / 2 - отступ от верха
    startY = panelRect.rect.height / 0 - buttonSpacing;
    
    Debug.Log($"Высота панели: {panelRect.rect.height}, стартовая позиция: {startY}");
        }

        // Изначально диалог скрыт
        dialogPanel.SetActive(false);
        navListPanel.SetActive(false);
    }

    // Обновить отображение локации
    public void UpdateLocationDisplay(string locationName)
    {
        if (locationText != null)
            locationText.text = locationName;
    }

    // Обновить отображение времени
    public void UpdateTimeDisplay(string timeString)
    {
        if (timeText != null)
            timeText.text = timeString;
    }

    // Переключить видимость списка навигации
    public void ToggleNavList()
    {
        isNavListVisible = !isNavListVisible;
        navListPanel.SetActive(isNavListVisible);
    }

    // Показать список доступных локаций
    public void ShowNavLocations(string[] locations)
    {
        // Очищаем старые кнопки
        foreach (Transform child in navListPanel.transform)
        {
            if (child.gameObject != navButtonTemplate)
                Destroy(child.gameObject);
        }

        // Создаём новые кнопки для каждой локации
        foreach (string loc in locations)
        {
            GameObject button = Instantiate(navButtonTemplate, navListPanel.transform);
            button.GetComponentInChildren<TextMeshProUGUI>().text = loc;
            button.SetActive(true);
            
            // Добавляем обработчик клика
            string capturedLoc = loc; // Важно для замыкания
            button.GetComponent<Button>().onClick.AddListener(() => {
                LocationManager.Instance.SwitchToLocation(capturedLoc);
                ToggleNavList();
            });
        }
    }

    // Показать действия для текущей локации/объекта
    public void ShowActions(string[] actions)
    {
        // Очищаем старые кнопки действий
        foreach (Transform child in actionPanel.transform)
        {
            if (child.gameObject != actionButtonTemplate && child.gameObject != navButton.transform.parent)
                Destroy(child.gameObject);
        }

        // Создаём новые кнопки действий
        foreach (string action in actions)
        {
            GameObject button = Instantiate(actionButtonTemplate, actionPanel.transform);
            button.GetComponentInChildren<TextMeshProUGUI>().text = action;
            button.SetActive(true);
            
            // Добавить обработчик позже
        }
    }
   // Показать диалог
public void ShowDialog(string speaker, string message, string[] responses, 
                       NpcData npcData, GameObject npcGameObject)
{
    currentNpc = npcGameObject;
    currentNpcData = npcData;
    
    dialogPanel.SetActive(true);
    actionPanel.SetActive(false);
    
    speakerText.text = speaker;
    messageText.text = message;
    
    // Показываем стандартные спрайты (neutral)
    if (currentNpcData != null)
    {
        npcPortrait.sprite = currentNpcData.defaultPortrait;
        npcPortrait.gameObject.SetActive(true);
        
        largeNpcImage.sprite = currentNpcData.defaultLargeSprite;
        largeNpcImage.gameObject.SetActive(true);
        
        SetLargeSpritePosition("center"); // или позиция по умолчанию
    }
    
    // Создаём кнопки ответов
    foreach (Transform child in responsesPanel.transform)
    {
        if (child.gameObject != responseButtonTemplate)
            Destroy(child.gameObject);
    }
    
    for (int i = 0; i < responses.Length; i++)
    {
        string responseText = responses[i];
        int index = i;
        
        GameObject button = Instantiate(responseButtonTemplate, responsesPanel.transform);
        button.GetComponentInChildren<TextMeshProUGUI>().text = responseText;
        button.SetActive(true);
        
        button.GetComponent<Button>().onClick.AddListener(() =>
        {
            DialogManager.Instance.SelectResponse(index);
        });
    }
}
public void UpdateDialogVisuals(string portraitEmotion, string largeEmotion, string largePos)
{
    if (currentNpcData == null) return;
    
    if (!string.IsNullOrEmpty(portraitEmotion))
    {
        npcPortrait.sprite = currentNpcData.GetPortrait(portraitEmotion);
    }
    
    if (!string.IsNullOrEmpty(largeEmotion))
    {
        largeNpcImage.sprite = currentNpcData.GetLargeSprite(largeEmotion);
    }
    
    if (!string.IsNullOrEmpty(largePos))
    {
        SetLargeSpritePosition(largePos);
    }
}

// Скрыть диалог
public void HideDialog()
{
    dialogPanel.SetActive(false);
    actionPanel.SetActive(true); // Возвращаем кнопки действий
      if (LocationManager.Instance != null)
    {
        LocationManager.Instance.HideLargeNpc();
    }
    // Включаем обратно мелкого NPC
    // Но как найти нужного? Через сохранение текущего объекта
    if (currentNpc != null)
    {
        currentNpc.SetActive(true);
    }
}

   

    public void CreateActionButton(string buttonText, InteractiveObject targetObject)
{
    Debug.Log($"Создаю кнопку для {targetObject.name} с текстом: {buttonText}");
     GameObject button = Instantiate(actionButtonTemplate, actionPanel.transform);
    button.GetComponentInChildren<TextMeshProUGUI>().text = buttonText;
    
    // Устанавливаем позицию
    RectTransform rect = button.GetComponent<RectTransform>();
    rect.anchoredPosition = new Vector2(0, currentButtonY);
    
    button.SetActive(true);
    
    button.GetComponent<Button>().onClick.AddListener(() => {
        StartCoroutine(ExecuteActionWithDelay(targetObject));
    });
    
    // Сдвигаем следующую кнопку вниз
    currentButtonY -= buttonSpacing;
}

private IEnumerator ExecuteActionWithDelay(InteractiveObject obj)
{
    // Подсвечиваем объект
    obj.HighlightForAction();
    
    // Ждём указанную задержку
    yield return new WaitForSeconds(obj.objectData.actionDelay);
    
    // Выполняем действие
    obj.OnClick();
    
    // Снимаем подсветку (или объект снимет сам при Unhighlight)
}

public void UpdateActionPanel(LocationData currentLocation)
{

    Debug.Log($"UpdateActionPanel вызван для локации: {currentLocation.locationName}");
    // Очищаем старые кнопки (кроме шаблона и навигации)
    foreach (Transform child in actionPanel.transform)
    {
        if (child.gameObject != actionButtonTemplate && 
            child.gameObject != navButton.transform.parent.gameObject)
        {
            Destroy(child.gameObject);
        }
        
    }
        // Получаем высоту панели
    RectTransform panelRect = actionPanel.GetComponent<RectTransform>();
    float panelHeight = panelRect.rect.height;
    
    // Стартовая позиция: верх панели - отступ
    float startY = panelHeight / 2 - topMargin;
    // Получаем доступные действия
    List<InteractiveObject> actions = currentLocation.GetAvailableActions();
    
     for (int i = 0; i < actions.Count; i++)
    {
        string actionText = LocalizationManager.Instance.GetText(actions[i].objectData.actionKey);
        GameObject button = Instantiate(actionButtonTemplate, actionPanel.transform);
        button.GetComponentInChildren<TextMeshProUGUI>().text = actionText;
        
        RectTransform rect = button.GetComponent<RectTransform>();
        // Смещаем вниз на i * высоту кнопки
        rect.anchoredPosition = new Vector2(0, startY - i * buttonHeight);
        
        button.SetActive(true);
        
        int index = i; // для замыкания
        button.GetComponent<Button>().onClick.AddListener(() => {
            StartCoroutine(ExecuteActionWithDelay(actions[index]));
        });
    }
    Debug.Log($"Найдено доступных действий: {actions.Count}");
}
private void OnLocationChanged(LocationData newLocation)
{
    UpdateActionPanel(newLocation);
}


private void OnDestroy()
{
    if (LocationManager.Instance != null)
    {
        LocationManager.Instance.OnLocationChanged -= UpdateActionPanel;
    }
}

private void SetLargeSpritePosition(string positionKey)
{
    if (largeNpcImage == null) return;

    RectTransform rect = largeNpcImage.rectTransform;

    switch (positionKey)
    {
        case "left":
            rect.anchorMin = new Vector2(0, 0.5f);
            rect.anchorMax = new Vector2(0, 0.5f);
            rect.pivot = new Vector2(0, 0.5f);
            rect.anchoredPosition = new Vector2(100, 0); // отступ от левого края
            break;

        case "right":
            rect.anchorMin = new Vector2(1, 0.5f);
            rect.anchorMax = new Vector2(1, 0.5f);
            rect.pivot = new Vector2(1, 0.5f);
            rect.anchoredPosition = new Vector2(-100, 0); // отступ от правого края
            break;

        case "center":
        default:
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            break;
    }
}
}