using UnityEngine;
using System.Collections.Generic;

public class InteractionManager : MonoBehaviour
{
    [Header("=== НАСТРОЙКИ ЛУЧА ===")]
    public LayerMask interactiveLayers = -1;
    public float raycastDistance = 0f;
    public Camera targetCamera;

    private List<InteractiveObject> allInteractiveObjects = new List<InteractiveObject>();
    private InteractiveObject mouseOverObject;
    private bool isHighlightAllActive;
    private Camera mainCamera;

    private void Awake()
    {
        if (targetCamera == null)
            mainCamera = Camera.main;
        else
            mainCamera = targetCamera;

        FindAllInteractiveObjects();
    }

    private void Start()
{
        // Подписываемся на события InputManager
    if (InputManager.Instance != null)
    {
        InputManager.Instance.OnHighlightPressed += OnGlobalHighlightPressed;
        InputManager.Instance.OnHighlightReleased += OnGlobalHighlightReleased;
        InputManager.Instance.OnMouseClick += HandleClick;
        Debug.Log("InteractionManager подписался в Start");
    } else
    {
        Debug.LogError("InputManager.Instance == null! Не могу подписаться");
    }
}

    private void OnEnable()
    {
    
    }

    private void OnDisable()
    {
        // Отписываемся от событий
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnHighlightPressed -= OnGlobalHighlightPressed;
            InputManager.Instance.OnHighlightReleased -= OnGlobalHighlightReleased;
            InputManager.Instance.OnMouseClick -= HandleClick;
        }
    }

    private void Update()
    {
        // Обрабатываем наведение мыши (происходит каждый кадр независимо от клавиш)
        HandleMouseOver();
    }

    private void OnGlobalHighlightPressed()
    {
        Debug.Log("InteractionManager: получено событие OnHighlightPressed");
    isHighlightAllActive = true;
    foreach (var obj in allInteractiveObjects)
    {
        if (obj != null) obj.Highlight();
    }
    }

    private void OnGlobalHighlightReleased()
    {
        isHighlightAllActive = false;
        foreach (var obj in allInteractiveObjects)
        {
            if (obj != null) obj.Unhighlight();
        }
        
        // Восстанавливаем подсветку от мыши, если она есть
        if (mouseOverObject != null)
        {
            mouseOverObject.Highlight();
        }
    }

    private void HandleMouseOver()
    {
        if (mainCamera == null) return;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        float distance = raycastDistance > 0 ? raycastDistance : Mathf.Infinity;
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, distance, interactiveLayers);

        InteractiveObject hitObject = null;
        if (hit.collider != null)
        {
            hitObject = hit.collider.GetComponentInParent<InteractiveObject>();
        }

        if (mouseOverObject != hitObject)
        {
            if (mouseOverObject != null && !isHighlightAllActive)
            {
                mouseOverObject.Unhighlight();
            }

            if (hitObject != null && !isHighlightAllActive)
            {
                hitObject.Highlight();
            }

            mouseOverObject = hitObject;
        }
    }

    private void HandleClick()
    {
        Debug.Log("HandleClick вызван в InteractionManager");
        if (mainCamera == null)
        {
            Debug.LogError("mainCamera == null");
            return;

        }  
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        float distance = raycastDistance > 0 ? raycastDistance : Mathf.Infinity;
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, distance, interactiveLayers);

        if (hit.collider != null)
        {
            Debug.Log($"Луч попал в: {hit.collider.gameObject.name}");
            InteractiveObject clickedObject = hit.collider.GetComponentInParent<InteractiveObject>();
            if (clickedObject != null)
            {
                 Debug.Log($"Найден InteractiveObject: {clickedObject.gameObject.name}");
                clickedObject.OnClick();
            }
        } else
    {
        Debug.Log("Луч никуда не попал");
    }
    }

    private void FindAllInteractiveObjects()
    {
        allInteractiveObjects.Clear();
        InteractiveObject[] objects = FindObjectsByType<InteractiveObject>(FindObjectsSortMode.None);
        allInteractiveObjects.AddRange(objects);
    }

    
}