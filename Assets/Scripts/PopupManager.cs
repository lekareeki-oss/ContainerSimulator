using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PopupManager : MonoBehaviour
{
    public GameObject popupPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI messageText;
    public Button restartButton;
    public Button closeButton;

    private System.Action onRestart;
    private bool isPaused = false;

    void Start()
    {
        popupPanel.SetActive(false);

        if (restartButton)
            restartButton.onClick.AddListener(OnRestartClicked);

        if (closeButton)
            closeButton.onClick.AddListener(OnCloseClicked);
    }

    public void Show(string title, string message, System.Action restartCallback)
    {
        onRestart = restartCallback;

        if (titleText) titleText.text = title;
        if (messageText) messageText.text = message;

        popupPanel.SetActive(true);
        SetPaused(true);
        Debug.Log($"[Popup] Показано: {title} - {message}");
    }

    void OnRestartClicked()
    {
        popupPanel.SetActive(false);
        SetPaused(false);
        onRestart?.Invoke();
    }

    void OnCloseClicked()
    {
        popupPanel.SetActive(false);
        SetPaused(false);
    }

    void SetPaused(bool paused)
    {
        isPaused = paused;

        // Ставим игру на паузу
        Time.timeScale = paused ? 0f : 1f;

        // Блокируем/разблокируем камеру (через компонент)
        OrbitCamera cameraScript = FindObjectOfType<OrbitCamera>();
        if (cameraScript)
        {
            cameraScript.enabled = !paused;
            Debug.Log($"[Popup] Камера {(paused ? "заблокирована" : "разблокирована")}");
        }

        // Блокируем двери
        DoorController doors = FindObjectOfType<DoorController>();
        if (doors)
        {
            doors.enabled = !paused;
        }

        // Блокируем чеклист (кнопки)
        ChecklistUI checklist = FindObjectOfType<ChecklistUI>();
        if (checklist)
        {
            // Отключаем все кнопки-чекбоксы в списке
            Toggle[] toggles = checklist.GetComponentsInChildren<Toggle>();
            foreach (Toggle t in toggles)
            {
                t.interactable = !paused;
            }
        }

        // Блокируем кнопку "Завершить осмотр"
        Button submitBtn = GameObject.FindObjectOfType<Button>()?.GetComponent<Button>();
        // Можно найти по имени или сделать публичное поле, но для простоты:
        GameObject btnObj = GameObject.Find("BtnSubmit");
        if (btnObj)
        {
            Button btn = btnObj.GetComponent<Button>();
            if (btn) btn.interactable = !paused;
        }
    }
}