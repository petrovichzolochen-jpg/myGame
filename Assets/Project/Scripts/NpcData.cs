using System.Collections.Generic;
using UnityEngine;

public class NpcData : MonoBehaviour
{
    [Header("=== ВИЗУАЛЬНЫЕ РЕСУРСЫ ===")]
    [Tooltip("Путь к папке с ресурсами NPC (относительно Resources)")]
    public string artFolder = "NPCs/Oldman";

    [Tooltip("Спрайт по умолчанию (если эмоция не найдена)")]
    public Sprite defaultPortrait;
    public Sprite defaultLargeSprite;

    [Tooltip("Позиция крупного спрайта по умолчанию")]
    public Vector3 defaultLargeSpritePos = new Vector3(0, 0, 0);


    // Получить портрет по имени эмоции
    public Sprite GetPortrait(string emotion)
    {
        if (string.IsNullOrEmpty(emotion))
            return defaultPortrait;

        string path = $"{artFolder}/portrait_{emotion}";
        Sprite sprite = Resources.Load<Sprite>(path);
        
        if (sprite == null)
        {
            Debug.LogWarning($"[NpcData] Портрет '{emotion}' не найден по пути: {path}");
            return defaultPortrait;
        }
        
        return sprite;
    }

    // Получить большой спрайт по имени эмоции
    public Sprite GetLargeSprite(string emotion)
    {
        if (string.IsNullOrEmpty(emotion))
            return defaultLargeSprite;

        string path = $"{artFolder}/large_{emotion}";
        Sprite sprite = Resources.Load<Sprite>(path);
        
        if (sprite == null)
        {
            Debug.LogWarning($"[NpcData] Большой спрайт '{emotion}' не найден по пути: {path}");
            return defaultLargeSprite;
        }
        
        return sprite;
    }

   
}