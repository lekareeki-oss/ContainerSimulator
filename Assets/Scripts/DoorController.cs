using UnityEngine;
using System.Collections;

public class DoorController : MonoBehaviour
{
    public Transform doorLeft;
    public Transform doorRight;
    public float openAngle = 180f;
    public float speed = 2f;

    private bool isOpen = true;  // по умолчанию открыты (как в модели)
    private Quaternion leftClosedRot;
    private Quaternion rightClosedRot;
    private Quaternion leftOpenRot;
    private Quaternion rightOpenRot;

    void Start()
    {
        Debug.Log("[DoorController] Инициализация дверей");

        if (doorLeft)
        {
            // Запоминаем текущую ротацию как открытое состояние
            leftOpenRot = doorLeft.localRotation;
            // Вычисляем закрытое — поворачиваем обратно
            leftClosedRot = leftOpenRot * Quaternion.Euler(0, openAngle, 0);
            Debug.Log($"[DoorController] Левая дверь: открыто {leftOpenRot.eulerAngles}, закрыто {leftClosedRot.eulerAngles}");
        }
        else
        {
            Debug.LogWarning("[DoorController] Левая дверь не назначена!");
        }

        if (doorRight)
        {
            rightOpenRot = doorRight.localRotation;
            rightClosedRot = rightOpenRot * Quaternion.Euler(0, -openAngle, 0);
            Debug.Log($"[DoorController] Правая дверь: открыто {rightOpenRot.eulerAngles}, закрыто {rightClosedRot.eulerAngles}");
        }
        else
        {
            Debug.LogWarning("[DoorController] Правая дверь не назначена!");
        }
    }

    public void ToggleDoors()
    {
        isOpen = !isOpen;
        Debug.Log($"[DoorController] Переключение дверей: {(isOpen ? "ОТКРЫТЬ" : "ЗАКРЫТЬ")}");
        StopAllCoroutines();
        StartCoroutine(AnimateDoors());
    }

    private IEnumerator AnimateDoors()
    {
        Debug.Log("[DoorController] Начало анимации");
        float t = 0;
        Quaternion leftTarget = isOpen ? leftOpenRot : leftClosedRot;
        Quaternion rightTarget = isOpen ? rightOpenRot : rightClosedRot;

        while (t < 1)
        {
            t += Time.deltaTime * speed;
            if (doorLeft) doorLeft.localRotation = Quaternion.Slerp(doorLeft.localRotation, leftTarget, t);
            if (doorRight) doorRight.localRotation = Quaternion.Slerp(doorRight.localRotation, rightTarget, t);
            yield return null;
        }

        if (doorLeft) doorLeft.localRotation = leftTarget;
        if (doorRight) doorRight.localRotation = rightTarget;
        Debug.Log("[DoorController] Анимация завершена");
    }
}