using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class ChecklistUI : MonoBehaviour
{
    public Transform checklistContent;        // Content из Scroll View
    public GameObject checklistItemPrefab;    // префаб пункта
    
    private List<Toggle> toggles = new List<Toggle>();
    private List<string> partNames = new List<string>();

    public void BuildChecklist(List<string> allPartNames)
    {
        partNames = allPartNames;

        // Очищаем
        foreach (Transform child in checklistContent)
        {
            Destroy(child.gameObject);
        }
        toggles.Clear();

        foreach (string partName in partNames)
        {
            GameObject item = Instantiate(checklistItemPrefab, checklistContent);

            // Ищем Toggle компонент в любом месте (включая дочерние объекты)
            Toggle toggle = item.GetComponentInChildren<Toggle>(true);

            TextMeshProUGUI text = item.GetComponentInChildren<TextMeshProUGUI>();

            if (text) text.text = partName;

            if (toggle)
            {
                toggles.Add(toggle);
                Debug.Log($"[ChecklistUI] Найден Toggle для: {partName}");
            }
            else
            {
                Debug.LogError($"[ChecklistUI] Toggle не найден в префабе для: {partName}");
            }
        }

        Debug.Log($"[ChecklistUI] Создано {toggles.Count} пунктов");
    }


    public List<string> GetCheckedParts()
    {
        List<string> checkedParts = new List<string>();

        Debug.Log($"[ChecklistUI] Получение отмеченных. Всего toggle: {toggles.Count}, partNames: {partNames.Count}");

        for (int i = 0; i < toggles.Count; i++)
        {
            if (toggles[i] == null)
            {
                Debug.LogWarning($"[ChecklistUI] toggle[{i}] = null");
                continue;
            }

            Debug.Log($"[ChecklistUI] toggle[{i}] isOn = {toggles[i].isOn}, partName = {partNames[i]}");

            if (toggles[i].isOn)
            {
                checkedParts.Add(partNames[i]);
            }
        }

        Debug.Log($"[ChecklistUI] Итог отмеченных: {checkedParts.Count}");
        return checkedParts;
    }
}