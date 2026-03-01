using System.Collections.Generic;
using System.IO; // Для работы с файлами (File.Exists, File.ReadAllText)
using UnityEngine;

// Этот менеджер отвечает за загрузку текста из JSON-файлов и выдачу его по ключу
// Он использует паттерн Singleton, чтобы быть доступным из любого места игры
public class LocalizationManager : MonoBehaviour
{
    // Статическая ссылка на единственный экземпляр менеджера
    public static LocalizationManager Instance { get; private set; }

    // Словарь, где ключ - строка-идентификатор (например "door_enter"),
    // а значение - переведённый текст на текущем языке
    private Dictionary<string, string> localizedText = new Dictionary<string, string>();
    
    // Храним код текущего языка (например "ru_RU"), чтобы при необходимости знать, какой язык загружен
    private string currentLanguage;

    // Awake вызывается при создании объекта (раньше, чем Start)
    void Awake()
    {
        // Проверяем, есть ли уже экземпляр менеджера
        if (Instance == null)
        {
            // Если нет - этот объект становится главным
            Instance = this;
            // Указываем, что этот объект не должен уничтожаться при загрузке новых сцен
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Если экземпляр уже существует - этот объект лишний, уничтожаем его
            Destroy(gameObject);
        }
        // Примечание: мы НЕ загружаем язык в Awake, потому что язык будет выбран позже в настройках игры
    }

    // Метод для загрузки конкретного языка по его коду (например "ru_RU" или "en_US")
    public void LoadLanguage(string languageCode)
    {
        // Формируем путь к файлу локализации
        // Application.streamingAssetsPath - это папка StreamingAssets в корне проекта Unity
        // Она сохраняется при сборке игры и доступна для чтения
        string filePath = Path.Combine(Application.streamingAssetsPath, "Localization", $"{languageCode}.json");
        
        // Пример: если languageCode = "ru_RU", то путь будет:
        // "C:/MyProject/StreamingAssets/Localization/ru_RU.json" (зависит от платформы)

        // Проверяем, существует ли файл по этому пути
        if (File.Exists(filePath))
        {
            // Читаем весь текст из файла в строку
            string jsonContent = File.ReadAllText(filePath);
            
            // JsonUtility не может напрямую прочитать массив в JSON, поэтому мы используем промежуточный класс
            // JSON должен иметь формат: { "entries": [ {"key":"...","value":"..."}, ... ] }
            LocalizationDataWrapper wrapper = JsonUtility.FromJson<LocalizationDataWrapper>(jsonContent);
            
            // Очищаем старые данные перед загрузкой новых
            localizedText.Clear();

            // Проходим по всем записям из JSON
            foreach (var entry in wrapper.entries)
            {
                // Проверяем, нет ли уже такого ключа в словаре (защита от дубликатов)
                if (!localizedText.ContainsKey(entry.key))
                {
                    // Добавляем ключ и его значение в словарь
                    localizedText.Add(entry.key, entry.value);
                }
                else
                {
                    // Если ключ уже есть - выводим предупреждение (помогает найти ошибки в JSON)
                    Debug.LogWarning($"Обнаружен дублирующийся ключ в локализации: {entry.key}");
                }
            }
            
            // Запоминаем, какой язык сейчас загружен
            currentLanguage = languageCode;
            
            // Выводим в консоль информацию об успешной загрузке (удобно для отладки)
            Debug.Log($"Язык {languageCode} загружен. Получено записей: {localizedText.Count}");
        }
        else
        {
            // Если файл не найден - выводим ошибку
            Debug.LogError($"Не удалось найти файл локализации: {filePath}");
        }
    }

    // Метод для получения текста по ключу
    public string GetText(string key)
    {
        // Проверяем, есть ли такой ключ в словаре
        if (localizedText != null && localizedText.ContainsKey(key))
        {
            // Возвращаем найденный текст
            return localizedText[key];
        }
        
        // Если ключ не найден - выводим предупреждение (помогает найти пропущенные ключи)
        Debug.LogWarning($"Ключ локализации '{key}' не найден в загруженном языке {currentLanguage}");
        
        // Возвращаем сам ключ в квадратных скобках, чтобы в игре было видно, что текст не загрузился
        return $"[{key}]";
    }

    // Вспомогательный класс для сериализации JSON в массив объектов
    // Он должен точно соответствовать структуре JSON-файла
    [System.Serializable]
    private class LocalizationDataWrapper
    {
        // Массив записей локализации
        // Имя "entries" должно совпадать с именем поля в JSON
        public LocalizationEntry[] entries;
    }

    // Класс для одной записи локализации (пара ключ-значение)
    [System.Serializable]

    
    private class LocalizationEntry
    {
        public string key;   // Ключ (например "door_enter")
        public string value; // Текст на выбранном языке (например "Войти")
    }
    private void Start()
{
    // Для теста загружаем русский язык при старте
    LoadLanguage("ru_RU");
}
}