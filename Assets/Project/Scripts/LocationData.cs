using UnityEngine;
using System.Collections.Generic;

// Этот компонент вешается на объект-контейнер локации
public class LocationData : MonoBehaviour
{
    [Header("=== НАСТРОЙКИ ЛОКАЦИИ ===")]
    public string locationName; // Название локации (должно совпадать с тем, что в LocationManager)

    [Header("=== КОМПОНЕНТЫ ЛОКАЦИИ ===")]
    public GameObject background; // Фон локации
    public List<GameObject> interactiveObjects; // Интерактивные объекты в этой локации
    public List<GameObject> dynamicObjects; // Динамические объекты (частицы, эффекты)

    [Header("=== СВЯЗИ ===")]
public string[] connectedLocations; // Названия соседних локаций

    // Включить/выключить локацию
    public void SetActive(bool active)
    {
        Debug.Log($"Локация '{locationName}' устанавливается в состояние: {active}");
        
        if (background != null)
            background.SetActive(active);
            
        foreach (var obj in interactiveObjects)
        {
            if (obj != null)
                obj.SetActive(active);
        }
        
        foreach (var obj in dynamicObjects)
        {
            if (obj != null)
                obj.SetActive(active);
        }
    }

public List<InteractiveObject> GetAvailableActions()
{
    List<InteractiveObject> available = new List<InteractiveObject>();
    
    Debug.Log($"Проверка объектов в локации {locationName}. Всего объектов: {interactiveObjects.Count}");
    
    foreach (var obj in interactiveObjects)
    {
        if (obj == null)
        {
            Debug.Log("Объект null");
            continue;
        }
        
        Debug.Log($"Проверяем объект: {obj.name}");
        
        InteractiveObject io = obj.GetComponent<InteractiveObject>();
        if (io == null)
        {
            Debug.Log($"  Нет компонента InteractiveObject");
            continue;
        }
        
        Debug.Log($"  isVisible: {io.isVisible}, isInteractable: {io.isInteractable}");
        
        if (io != null && io.isVisible && io.isInteractable)
        {
            available.Add(io);
            Debug.Log($"  ДОБАВЛЕН в список действий");
        }
    }
    
    Debug.Log($"Всего добавлено действий: {available.Count}");
    return available;
}
}