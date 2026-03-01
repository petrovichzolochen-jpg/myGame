// Базовый класс для всех условий (ScriptableObject)
// Создаём через меню Create -> Quest -> Condition (базовый, сам по себе не используется)
using UnityEngine;

public abstract class ConditionSO : ScriptableObject
{
    // Тег сущности, за которой следит это условие (например, "Goblin", "NPC_Trader", "Location_Forest")
    // Задаётся в инспекторе у каждого конкретного условия (KillCondition, TalkCondition и т.д.)
    public string targetTag;

    // Необходимое количество для выполнения условия (для KillCondition - сколько убить, для CollectCondition - сколько собрать)
    // Для условий без счётчика (например, просто поговорить) можно оставить 1 или игнорировать
    public int requiredAmount = 1;

    /// <summary>
    /// Проверяет, выполнено ли уже условие, на основе текущего прогресса.
    /// </summary>
    /// <param name="currentProgress">Текущее значение счётчика для этого условия из QuestInstanceData.</param>
    /// <returns>true, если условие выполнено (currentProgress >= requiredAmount).</returns>
    public virtual bool IsCompleted(int currentProgress)
    {
        return currentProgress >= requiredAmount;
    }

    /// <summary>
    /// Возвращает уникальный ключ для хранения прогресса этого условия в словаре.
    /// По умолчанию используем targetTag, но наследники могут переопределить (например, если нужно различать условия с одинаковым тегом, но разным смыслом).
    /// </summary>
    public virtual string GetProgressKey()
    {
        return targetTag;
    }
}