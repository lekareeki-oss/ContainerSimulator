using UnityEngine;
using UnityEngine.UI;

public class TogglePanel : MonoBehaviour
{
    public GameObject panel;        // панель чеклиста
    public Button toggleButton;     // кнопка бургер
    public float animationSpeed = 5f;

    private RectTransform panelRect;
    private bool isVisible = false;
    private float targetX;
    private float startX;

    void Start()
    {
        panelRect = panel.GetComponent<RectTransform>();

        // Запоминаем позиции: скрыто за левым краем, открыто на месте
        startX = -panelRect.rect.width;
        targetX = startX;

        // Прячем сразу
        panelRect.anchoredPosition = new Vector2(startX, panelRect.anchoredPosition.y);
        panel.SetActive(true);

        if (toggleButton)
        {
            toggleButton.onClick.AddListener(Toggle);
        }
    }

    void Update()
    {
        // Плавное движение
        float newX = Mathf.Lerp(panelRect.anchoredPosition.x, targetX, Time.deltaTime * animationSpeed);
        panelRect.anchoredPosition = new Vector2(newX, panelRect.anchoredPosition.y);
    }

    public void Toggle()
    {
        isVisible = !isVisible;
        targetX = isVisible ? 0 : startX;
        Debug.Log($"[TogglePanel] Чеклист {(isVisible ? "открыт" : "скрыт")}");
    }
}