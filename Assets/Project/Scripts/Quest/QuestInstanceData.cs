// Структура данных для хранения прогресса конкретного экземпляра квеста у игрока
// Будет храниться в профиле игрока (например, в отдельном классе PlayerProfile)
using System;
using System.Collections.Generic;

[Serializable] // Чтобы можно было сохранять в JSON или PlayerPrefs
public class QuestInstanceData
{
    // ID квеста (совпадает с id в QuestSO)
    public string questId;

    // Текущий статус этого квеста
    public QuestStatus status;

    // Прогресс по каждому условию.
    // Ключ: результат вызова GetProgressKey() у ConditionSO (обычно targetTag)
    // Значение: текущее количество (сколько уже убито, собрано и т.д.)
    public Dictionary<string, int> conditionProgress = new Dictionary<string, int>();

    // Конструктор для нового экземпляра квеста
    public QuestInstanceData(string questId)
    {
        this.questId = questId;
        this.status = QuestStatus.Active;
        // Словарь conditionProgress пока пустой, заполнится при первом обновлении через QuestManager
    }
}