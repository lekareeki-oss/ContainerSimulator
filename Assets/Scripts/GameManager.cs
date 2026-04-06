using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GameManager : MonoBehaviour
{
    [Header("Настройки")]
    public Material defectMaterial;
    public int minDefects = 3;
    public int maxDefects = 5;

    [Header("Ссылки")]
    public Transform containerModel;
    public ChecklistUI checklistUI;
    public PopupManager popupManager;

    private List<PartIdentifier> allParts = new List<PartIdentifier>();
    private List<PartIdentifier> defectiveParts = new List<PartIdentifier>();

    void Start()
    {
        CollectAllParts();
        GenerateRandomDefects();

        if (checklistUI)
        {
            checklistUI.BuildChecklist(GetAllPartNames());
        }
    }

    void CollectAllParts()
    {
        allParts.Clear();

        if (containerModel)
        {
            allParts.AddRange(containerModel.GetComponentsInChildren<PartIdentifier>());
        }
        else
        {
            allParts.AddRange(FindObjectsOfType<PartIdentifier>());
        }

        Debug.Log($"[GameManager] Найдено деталей: {allParts.Count}");

        foreach (var part in allParts)
        {
            if (string.IsNullOrEmpty(part.partName))
            {
                part.partName = part.gameObject.name;
            }
        }
    }

    void GenerateRandomDefects()
    {
        if (allParts.Count == 0)
        {
            Debug.LogError("[GameManager] Нет деталей для генерации дефектов!");
            return;
        }

        int defectsCount = Random.Range(minDefects, maxDefects + 1);
        defectsCount = Mathf.Min(defectsCount, allParts.Count);

        List<PartIdentifier> shuffled = new List<PartIdentifier>(allParts);
        for (int i = 0; i < shuffled.Count; i++)
        {
            PartIdentifier temp = shuffled[i];
            int randomIndex = Random.Range(i, shuffled.Count);
            shuffled[i] = shuffled[randomIndex];
            shuffled[randomIndex] = temp;
        }

        defectiveParts = shuffled.Take(defectsCount).ToList();

        Debug.Log($"[GameManager] Сгенерировано дефектов: {defectiveParts.Count}");

        foreach (var part in defectiveParts)
        {
            part.SetDefective(true, defectMaterial);
            Debug.Log($"[GameManager] Дефект: {part.partName}");
        }
    }

    public List<string> GetDefectivePartNames()
    {
        return defectiveParts.Select(p => p.partName).ToList();
    }

    public List<string> GetAllPartNames()
    {
        return allParts.Select(p => p.partName).ToList();
    }

    public void SubmitInspection()
    {
        List<string> userChecked = checklistUI.GetCheckedParts();
        List<string> actualDefects = GetDefectivePartNames();

        Debug.Log($"[GameManager] Отмечено: {string.Join(", ", userChecked)}");
        Debug.Log($"[GameManager] Реальные: {string.Join(", ", actualDefects)}");

        List<string> missed = new List<string>();
        foreach (string defect in actualDefects)
        {
            if (!userChecked.Contains(defect))
            {
                missed.Add(defect);
            }
        }

        List<string> extra = new List<string>();
        foreach (string checkedPart in userChecked)
        {
            if (!actualDefects.Contains(checkedPart))
            {
                extra.Add(checkedPart);
            }
        }

        if (missed.Count == 0 && extra.Count == 0)
        {
            if (popupManager)
                popupManager.Show("Успех!", "Вы точно определили все дефекты!", RestartGame);
            else
                Debug.Log("Успех! Все дефекты найдены и нет лишних!");
        }
        else
        {
            string message = "";
            if (missed.Count > 0)
                message += $"Вы пропустили: {string.Join(", ", missed)}\n";
            if (extra.Count > 0)
                message += $"Вы указали лишние: {string.Join(", ", extra)}";

            if (popupManager)
                popupManager.Show("Ошибка осмотра", message, RestartGame);
            else
                Debug.Log($"Ошибка: {message}");
        }
    }

    public void RestartGame()
    {
        Debug.Log("[GameManager] Перезапуск игры");

        OrbitCamera cam = FindObjectOfType<OrbitCamera>();
        if (cam)
        {
            cam.ResetCamera();
        }

        foreach (var part in allParts)
        {
            part.SetDefective(false, null);
        }

        if (checklistUI)
        {
            checklistUI.BuildChecklist(GetAllPartNames());
        }

        GenerateRandomDefects();
    }
}