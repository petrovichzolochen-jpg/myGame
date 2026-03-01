using UnityEngine;
using System.Collections.Generic;



public class DialogManager : MonoBehaviour
{
    public static DialogManager Instance { get; private set; }
private Dictionary<string, DialogData> loadedDialogs = new Dictionary<string, DialogData>();


    [Header("=== ТЕСТОВЫЕ ДАННЫЕ (временно) ===")]
    public string testDialogId = "npc_greeting";
    
    private DialogNode currentNode;
    private string currentDialogId;

    private QuestManager questManager;

    // Текущие данные диалога и узла
    private DialogData currentDialogData;
    private DialogNodeData currentNodeData;
    private NpcData currentNpcData; 

     private void Start()
    {
        // Находим QuestManager в сцене (или можно назначить через инспектор)
        questManager = FindObjectOfType<QuestManager>();
        if (questManager == null)
            Debug.LogError("QuestManager не найден в сцене!");
    }


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Запустить диалог по ID
    public void StartDialog(string dialogId)
    {
        Debug.Log($"[DialogManager] Запуск диалога: {dialogId}");
        currentDialogId = dialogId;
    
    // Загружаем диалог, если ещё не загружен
    if (!loadedDialogs.ContainsKey(dialogId))
    {
        LoadDialog(dialogId);
    }
    
    if (!loadedDialogs.ContainsKey(dialogId))
    {
        Debug.LogError($"[DialogManager] Не удалось загрузить диалог {dialogId}");
        return;
    }
    
    // Получаем данные диалога
    DialogData dialogData = loadedDialogs[dialogId];
    
    // Находим стартовый узел
    DialogNodeData startNode = FindNode(dialogData.startNode, dialogData);
    
    if (startNode == null)
    {
        Debug.LogError($"[DialogManager] Стартовый узел не найден в диалоге {dialogId}");
        return;
    }
    
    // Преобразуем DialogNodeData в наш внутренний DialogNode
    currentNode = ConvertNodeData(startNode);
    
    // Показываем первый узел
    ShowCurrentNode();
    }

    // Загрузить тестовый диалог (временная заглушка)
    private void LoadTestDialog()
    {
        // Создаём простой диалог с двумя узлами
        var node1 = new DialogNode
        {
            nodeId = "start",
            speakerKey = "npc_name",      // ключ локализации
            textKey = "greeting_text",     // ключ локализации
            responses = new List<DialogResponse>()
        };
        
        node1.responses.Add(new DialogResponse
        {
            textKey = "response_ask_name",
            nextNodeId = "ask_name"
        });
        
        node1.responses.Add(new DialogResponse
        {
            textKey = "response_bye",
            nextNodeId = null // завершить диалог
        });
        
        var node2 = new DialogNode
        {
            nodeId = "ask_name",
            speakerKey = "npc_name",
            textKey = "introduce_text",
            responses = new List<DialogResponse>()
        };
        
        node2.responses.Add(new DialogResponse
        {
            textKey = "response_quest",
            nextNodeId = null // пока просто завершаем
        });
        
        // Временно храним узлы в словаре (потом заменим на загрузку)
        var nodes = new Dictionary<string, DialogNode>();
        nodes["start"] = node1;
        nodes["ask_name"] = node2;
        
        currentNode = nodes["start"];
    }

    // Показать текущий узел через UIManager
   private void ShowCurrentNode()
{
    if (currentNode == null)
    {
        Debug.LogError("[DialogManager] currentNode = null");
        return;
    }

    // Получаем локализованные тексты
    string speaker = LocalizationManager.Instance.GetText(currentNode.speakerKey);
    string message = LocalizationManager.Instance.GetText(currentNode.textKey);
    
    // Преобразуем ответы в массив строк
    List<string> responseTexts = new List<string>();
    foreach (var resp in currentNode.responses)
    {
        responseTexts.Add(LocalizationManager.Instance.GetText(resp.textKey));
    }
    
    // Передаём в UIManager (НОВЫЙ ФОРМАТ)
    if (UIManager.Instance != null)
    {
            NpcData currentNpcData = null;
            GameObject currentNpcObject = null;
            UIManager.Instance.ShowDialog(
            speaker,
            message,
            responseTexts.ToArray(),
            currentNpcData,     // NpcData (должен быть передан при старте диалога)
            currentNpcObject    // GameObject NPC
        );
        
        // Обновляем визуал (эмоции)
        UIManager.Instance.UpdateDialogVisuals(
            currentNode.portrait,
            currentNode.largeSprite,
            currentNode.largeSpritePos
        );
    }
}

    // Вызывается из UIManager, когда игрок выбрал ответ
    public void SelectResponse(int responseIndex)
    {
        if (currentNode == null || responseIndex < 0 || responseIndex >= currentNode.responses.Count)
        {
            Debug.LogError("[DialogManager] Неверный индекс ответа");
            return;
        }

        var response = currentNode.responses[responseIndex];
        
        // TODO: выполнить действия, связанные с ответом
        
        if (string.IsNullOrEmpty(response.nextNodeId))
        {
            // Завершаем диалог
            EndDialog();
        }
        else
        {
            // TODO: загрузить следующий узел
            // Пока просто заглушка
            Debug.Log($"[DialogManager] Переход к узлу: {response.nextNodeId}");
            EndDialog(); // временно
        }
    }

    private void EndDialog()
    {
        Debug.Log("[DialogManager] Диалог завершён");
        currentDialogId = null;
        currentNode = null;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.HideDialog();
        }
    }

    public void LoadDialog(string dialogId)
{
    string path = System.IO.Path.Combine(Application.streamingAssetsPath, "Dialogs", dialogId + ".json");
    
    if (!System.IO.File.Exists(path))
    {
        Debug.LogError($"[DialogManager] Файл диалога не найден: {path}");
        return;
    }
    
    string json = System.IO.File.ReadAllText(path);
    DialogData data = JsonUtility.FromJson<DialogData>(json);
    
    if (data != null)
    {
        loadedDialogs[dialogId] = data;
        Debug.Log($"[DialogManager] Загружен диалог: {dialogId}, узлов: {data.nodes.Length}");
    }
}

private DialogNodeData FindNode(string nodeId, DialogData dialogData)
{
    if (dialogData == null || dialogData.nodes == null) return null;
    
    foreach (var node in dialogData.nodes)
    {
        if (node.nodeId == nodeId)
            return node;
    }
    
    Debug.LogError($"[DialogManager] Узел {nodeId} не найден");
    return null;
}
private DialogNode ConvertNodeData(DialogNodeData data)
{
    DialogNode node = new DialogNode
    {
        nodeId = data.nodeId,
        speakerKey = data.speakerKey,
        textKey = data.textKey,
        responses = new List<DialogResponse>()
    };
    
    foreach (var respData in data.responses)
    {
        DialogResponse resp = new DialogResponse
        {
            textKey = respData.textKey,
            nextNodeId = respData.nextNode
            // TODO: conditions, actions
        };
        node.responses.Add(resp);
    }
    
    return node;
}
 

}