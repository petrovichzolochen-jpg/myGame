using UnityEngine;
using System.Collections.Generic;

// Этот менеджер отвечает за переключение между локациями в пределах одной сцены
public class LocationManager : MonoBehaviour
{
    public static LocationManager Instance { get; private set; }

    [Header("=== ТЕКУЩАЯ ЛОКАЦИЯ ===")]
    public string currentLocation = "Поляна"; // Название текущей локации

    [Header("=== НАСТРОЙКИ ЛОКАЦИЙ ===")]
    [Tooltip("Все доступные локации в этой сцене")]
    public List<LocationData> locations = new List<LocationData>();

    private GameObject currentLargeNpc; // Ссылка на созданный крупный спрайт

     public event System.Action<LocationData> OnLocationChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("LocationManager Instance создан");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Активируем стартовую локацию
        SwitchToLocation(currentLocation);
    }

    public void ShowLargeNpc(GameObject prefab, Vector3 position)
{
    // Создаём объект для крупного NPC
    if (currentLargeNpc != null) Destroy(currentLargeNpc);
    
    if (prefab != null)
    {
        currentLargeNpc = Instantiate(prefab, position, Quaternion.identity);
    }
}

public void HideLargeNpc()
{
     if (currentLargeNpc != null)
    {
        Destroy(currentLargeNpc);
        currentLargeNpc = null;
    }
}

    // Переключиться на локацию по имени
    public void SwitchToLocation(string locationName)
    {
        Debug.Log($"Переключаюсь на локацию: {locationName}");

        // Ищем локацию в списке
        LocationData targetLocation = locations.Find(loc => loc.locationName == locationName);
        
        if (targetLocation == null)
        {
            Debug.LogError($"Локация '{locationName}' не найдена!");
            return;
        }

        // Выключаем все локации
        foreach (var loc in locations)
        {
            loc.SetActive(false);
        }

        // Включаем целевую локацию
        targetLocation.SetActive(true);
        currentLocation = locationName;
        
        Debug.Log($"Локация '{locationName}' активирована");

        // Обновляем UI
    if (UIManager.Instance != null)
    {
        UIManager.Instance.UpdateLocationDisplay(locationName);
        
        // Получаем список соседних локаций
        LocationData currentLoc = GetLocationData(locationName);
        if (currentLoc != null)
        {
            UIManager.Instance.ShowNavLocations(currentLoc.connectedLocations);
        }
    }
      // Вызываем событие, передавая новую локацию
        OnLocationChanged?.Invoke(targetLocation);
    }
    private LocationData GetLocationData(string locationName)
{
    foreach (var loc in locations)
    {
        if (loc.locationName == locationName)
            return loc;
    }
    Debug.LogError($"Локация {locationName} не найдена!");
    return null;
}
public LocationData GetCurrentLocation()
{
    return locations.Find(loc => loc.locationName == currentLocation);
}


    
}