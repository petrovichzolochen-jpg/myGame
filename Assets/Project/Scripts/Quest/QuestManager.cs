// Основной менеджер квестов. Следит за событиями, обновляет прогресс.
// Должен быть прикреплён к GameManager или другому постоянному объекту.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events; // Для простых событий (OnKill, OnTalk и т.д.)

public class QuestManager : MonoBehaviour
{
    // Ссылка на профиль игрока (должен быть отдельный класс, здесь для примера упрощённо)
    // В реальном проекте ProfileManager должен хранить список QuestInstanceData
    private List<QuestInstanceData> activeQuests = new List<QuestInstanceData>(); // Временное хранилище

    // Словарь для быстрого доступа к шаблонам квестов по ID
    // Заполняется в Start или через инспектор
    private Dictionary<string, QuestSO> questTemplates = new Dictionary<string, QuestSO>();

    // События, на которые подписываются другие системы (например, Enemy, NPC, LocationTrigger)
    public UnityEvent<string> OnEntityKilled;      // Передаётся тег убитой сущности
    public UnityEvent<string> OnTalkedToNPC;       // Передаётся тег NPC
    public UnityEvent<string> OnLocationEntered;   // Передаётся тег локации

    private void Awake()
    {
        // Инициализация событий, если они ещё не созданы
        if (OnEntityKilled == null)
            OnEntityKilled = new UnityEvent<string>();
        if (OnTalkedToNPC == null)
            OnTalkedToNPC = new UnityEvent<string>();
        if (OnLocationEntered == null)
            OnLocationEntered = new UnityEvent<string>();

        // Подписка на собственные события
        OnEntityKilled.AddListener(HandleEntityKilled);
        OnTalkedToNPC.AddListener(HandleTalkedToNPC);
        OnLocationEntered.AddListener(HandleLocationEntered);
    }

    private void Start()
    {
        // Загружаем все шаблоны квестов из папки Resources/Quests
        // Для этого все QuestSO должны лежать в Resources/Quests (или подпапках)
        QuestSO[] allQuests = Resources.LoadAll<QuestSO>("Quests");
        foreach (QuestSO quest in allQuests)
        {
            if (!questTemplates.ContainsKey(quest.id))
            {
                questTemplates.Add(quest.id, quest);
            }
            else
            {
                Debug.LogError($"Дубликат ID квеста: {quest.id}. Проверьте файлы квестов.");
            }
        }
    }

    // --- Обработчики событий ---

    private void HandleEntityKilled(string tag)
    {
        // При убийстве врага обновляем все активные квесты, у которых есть KillCondition с таким тегом
        UpdateConditionProgress(tag, typeof(KillConditionSO));
    }

    private void HandleTalkedToNPC(string tag)
    {
        // При разговоре с NPC обновляем TalkCondition
        UpdateConditionProgress(tag, typeof(TalkConditionSO));
    }

    private void HandleLocationEntered(string tag)
    {
        // При входе в локацию обновляем LocationCondition
        UpdateConditionProgress(tag, typeof(LocationConditionSO));
    }

    /// <summary>
    /// Обновляет прогресс для всех активных квестов, у которых есть условие указанного типа с совпадающим тегом.
    /// </summary>
    /// <param name="tag">Тег сущности, вызвавшей событие.</param>
    /// <param name="conditionType">Тип условия (KillConditionSO, TalkConditionSO и т.д.).</param>
    private void UpdateConditionProgress(string tag, System.Type conditionType)
    {
        // Проходим по всем активным квестам
        for (int i = 0; i < activeQuests.Count; i++)
        {
            QuestInstanceData instanceData = activeQuests[i];

            // Получаем шаблон квеста по ID
            if (!questTemplates.TryGetValue(instanceData.questId, out QuestSO template))
            {
                Debug.LogError($"Шаблон квеста с ID {instanceData.questId} не найден!");
                continue;
            }

            // Проверяем условия завершения (именно они обновляются через события)
            // Также можно обновлять условия получения? Обычно нет, они проверяются статически перед выдачей квеста.
            // Сейчас обновляем только условия завершения.
            foreach (ConditionSO condition in template.completionConditions)
            {
                // Если условие подходит по типу и тегу
                if (condition.GetType() == conditionType && condition.targetTag == tag)
                {
                    string progressKey = condition.GetProgressKey();

                    // Увеличиваем счётчик прогресса для этого условия
                    if (instanceData.conditionProgress.ContainsKey(progressKey))
                    {
                        instanceData.conditionProgress[progressKey]++;
                    }
                    else
                    {
                        instanceData.conditionProgress[progressKey] = 1;
                    }

                    // Проверяем, не завершился ли квест после этого обновления
                    CheckQuestCompletion(instanceData, template);
                }
            }

            // Аналогично можно обновлять условия провала, если они тоже зависят от событий (например, убийство важного NPC)
            foreach (ConditionSO condition in template.failConditions)
            {
                if (condition.GetType() == conditionType && condition.targetTag == tag)
                {
                    string progressKey = condition.GetProgressKey();

                    if (instanceData.conditionProgress.ContainsKey(progressKey))
                    {
                        instanceData.conditionProgress[progressKey]++;
                    }
                    else
                    {
                        instanceData.conditionProgress[progressKey] = 1;
                    }

                    // Проверяем, не провалился ли квест
                    CheckQuestFail(instanceData, template);
                }
            }
        }
    }

    /// <summary>
    /// Проверяет, выполнены ли все условия завершения квеста.
    /// </summary>
    private void CheckQuestCompletion(QuestInstanceData instanceData, QuestSO template)
    {
        if (instanceData.status != QuestStatus.Active) return; // Проверяем только активные

        bool allCompleted = true;
        foreach (ConditionSO condition in template.completionConditions)
        {
            string key = condition.GetProgressKey();
            int currentProgress = instanceData.conditionProgress.ContainsKey(key) ? instanceData.conditionProgress[key] : 0;

            if (!condition.IsCompleted(currentProgress))
            {
                allCompleted = false;
                break;
            }
        }

        if (allCompleted)
        {
            instanceData.status = QuestStatus.Completed;
            Debug.Log($"Квест {template.title} выполнен!");
            // Здесь можно вызвать событие, обновить UI и т.д.
        }
    }

    /// <summary>
    /// Проверяет, выполнены ли условия провала.
    /// </summary>
    private void CheckQuestFail(QuestInstanceData instanceData, QuestSO template)
    {
        if (instanceData.status != QuestStatus.Active) return;

        bool anyFailed = false;
        foreach (ConditionSO condition in template.failConditions)
        {
            string key = condition.GetProgressKey();
            int currentProgress = instanceData.conditionProgress.ContainsKey(key) ? instanceData.conditionProgress[key] : 0;

            if (condition.IsCompleted(currentProgress)) // Условие провала считается выполненным, если достигло requiredAmount
            {
                anyFailed = true;
                break;
            }
        }

        if (anyFailed)
        {
            instanceData.status = QuestStatus.Failed;
            Debug.Log($"Квест {template.title} провален!");
        }
    }

    /// <summary>
    /// Выдаёт квест игроку (переводит в активное состояние).
    /// Вызывается из диалога через действие.
    /// </summary>
    /// <param name="questId">ID квеста, который нужно выдать.</param>
    public void GiveQuest(string questId)
    {
        // Проверяем, есть ли уже такой активный квест
        foreach (QuestInstanceData q in activeQuests)
        {
            if (q.questId == questId && (q.status == QuestStatus.Active || q.status == QuestStatus.Completed))
            {
                Debug.LogWarning($"Квест {questId} уже активен или завершён. Не выдаём повторно.");
                return;
            }
        }

        // Можно добавить проверку условий получения (receiveConditions), но пока опустим для простоты

        QuestInstanceData newQuest = new QuestInstanceData(questId);
        activeQuests.Add(newQuest);
        Debug.Log($"Квест {questId} выдан.");
    }

    /// <summary>
    /// Отмечает квест как завершённый принудительно (например, через действие в диалоге).
    /// </summary>
    public void CompleteQuest(string questId)
    {
        foreach (QuestInstanceData q in activeQuests)
        {
            if (q.questId == questId && q.status == QuestStatus.Active)
            {
                q.status = QuestStatus.Completed;
                Debug.Log($"Квест {questId} принудительно завершён.");
                return;
            }
        }
    }

     // Проверяет, активен ли квест с указанным ID
    public bool IsQuestActive(string questId)
    {
        foreach (QuestInstanceData q in activeQuests)
        {
            if (q.questId == questId && q.status == QuestStatus.Active)
                return true;
        }
        return false;
    }

    // Проверяет, завершён ли квест (успешно)
    public bool IsQuestCompleted(string questId)
    {
        foreach (QuestInstanceData q in activeQuests)
        {
            if (q.questId == questId && q.status == QuestStatus.Completed)
                return true;
        }
        return false;
    }

    // Проверяет, провален ли квест
    public bool IsQuestFailed(string questId)
    {
        foreach (QuestInstanceData q in activeQuests)
        {
            if (q.questId == questId && q.status == QuestStatus.Failed)
                return true;
        }
        return false;
    }

    // Проверяет, есть ли у игрока предмет (заглушка, потом замените на вашу систему инвентаря)
    public bool HasItem(string itemId, int amount = 1)
    {
        // TODO: заменить на реальную проверку инвентаря
        Debug.Log($"Проверка предмета {itemId} в количестве {amount} - заглушка, всегда true");
        return true;
    }

    // Выполняет действие "выдать квест"
    public void PerformGiveQuest(string questId)
    {
        GiveQuest(questId); // уже есть
    }

    // Выполняет действие "завершить квест"
    public void PerformCompleteQuest(string questId)
    {
        CompleteQuest(questId); // уже есть
    }

    // Выполняет действие "выдать предмет" (заглушка)
    public void PerformGiveItem(string itemId, int amount)
    {
        // TODO: добавить предмет в инвентарь
        Debug.Log($"Выдаём предмет {itemId} в количестве {amount} - заглушка");
    }
}