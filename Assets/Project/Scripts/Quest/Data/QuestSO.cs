// Класс-шаблон квеста (ScriptableObject)
// Содержит все условия и основную информацию о квесте.
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Quest/Quest", fileName = "NewQuest")]
public class QuestSO : ScriptableObject
{
    // Уникальный строковый идентификатор квеста (например, "quest_village_01")
    // Задаётся вручную в инспекторе, должен быть уникальным среди всех квестов.
    public string id;

    // Название квеста для отображения в журнале
    public string title;

    // Описание квеста для отображения в журнале
    public string description;

    // Условия, которые должны быть выполнены, чтобы квест можно было получить (взять у NPC)
    // Если список пуст - квест доступен всегда (при соответствующем диалоговом действии)
    public List<ConditionSO> receiveConditions;

    // Условия, которые ведут к успешному завершению квеста
    public List<ConditionSO> completionConditions;

    // Условия, которые ведут к провалу квеста
    public List<ConditionSO> failConditions;
}