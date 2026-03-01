[System.Serializable]
public class DialogData
{
    public string dialogId;
    public string startNode;
    public DialogNodeData[] nodes;
}

[System.Serializable]
public class DialogNodeData
{
    public string nodeId;
    public string speakerKey;
    public string textKey;
    public string portrait;        // имя портрета
    public string largeSprite;      // имя большого спрайта
    public string largeSpritePos;   // позиция (left/center/right)
    public DialogResponseData[] responses;
}

[System.Serializable]
public class DialogResponseData
{
    public string textKey;
    public string nextNode;
    public ConditionData[] conditions;
    public ActionData[] actions;
}

[System.Serializable]
public class ConditionData
{
    public string type;
    public string questId;
    public string itemId;
    // другие поля по мере необходимости
}

[System.Serializable]
public class ActionData
{
    public string type;
    public string questId;
    public string itemId;
    public int amount;
    // и т.д.
}