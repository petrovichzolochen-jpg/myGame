using System.Collections.Generic;

// Класс ответа (вложенный)
[System.Serializable]
public class DialogResponse
{
    public string textKey;      // ключ локализации текста ответа
    public string nextNodeId;    // ID следующего узла (null = конец диалога)
}

// Основной класс узла
[System.Serializable]
public class DialogNode
{
    public string nodeId;
    public string speakerKey;
    public string textKey;
    
    public string portrait;
    public string largeSprite;
    public string largeSpritePos;
    
    public List<DialogResponse> responses; // список ответов
}