using UnityEngine;

// Этот менеджер отвечает только за отслеживание нажатий клавиш
// Он НЕ знает про интерактивные объекты, НЕ знает про подсветку
// Его задача - просто сообщить: "клавиша X нажата" или "клавиша Y отпущена"
public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    [Header("=== НАСТРОЙКИ КЛАВИШ ===")]
    [Tooltip("Клавиша для подсветки всех объектов")]
    public KeyCode highlightKey = KeyCode.LeftAlt;
    
    [Tooltip("Клавиша для выхода в меню")]
    public KeyCode menuKey = KeyCode.Escape;
    
    [Tooltip("Клавиша для пропуска диалога/действия")]
    public KeyCode actionKey = KeyCode.Space;

    // События, на которые могут подписываться другие менеджеры
    public System.Action OnHighlightPressed;
    public System.Action OnHighlightReleased;
    public System.Action OnMenuPressed;
    public System.Action OnActionPressed;
    public System.Action OnMouseClick;


private void Awake()
{
    if (Instance == null)
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Debug.Log("InputManager Instance создан");
    }
    else
    {
        Destroy(gameObject);
    }
}
    private void Update()
    {
        // Отслеживаем нажатие клавиши подсветки
        if (Input.GetKeyDown(highlightKey))
        {
            OnHighlightPressed?.Invoke();
        }
        
        // Отслеживаем отпускание клавиши подсветки
        if (Input.GetKeyUp(highlightKey))
        {
            OnHighlightReleased?.Invoke();
        }
        
        // Отслеживаем клавишу меню
        if (Input.GetKeyDown(menuKey))
        {
            OnMenuPressed?.Invoke();
        }
        
        // Отслеживаем клавишу действия (для диалогов)
        if (Input.GetKeyDown(actionKey))
        {
            OnActionPressed?.Invoke();
        }
        
        // Отслеживаем клик мыши
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("!!! КЛИК МЫШИ В InputManager !!!");
            OnMouseClick?.Invoke();
        }

        if (Input.GetKeyDown(highlightKey))
{
    Debug.Log("!!! КЛАВИША НАЖАТА (прямая проверка) !!!");
    OnHighlightPressed?.Invoke();
}
    }

    
}