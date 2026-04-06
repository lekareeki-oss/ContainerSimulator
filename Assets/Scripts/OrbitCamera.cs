using UnityEngine;
using UnityEngine.EventSystems;

public class OrbitCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 2f;
    public float rotateSpeed = 120f;
    public float zoomSpeed = 2f;
    public float minDistance = 0.5f;
    public float maxDistance = 10f;

    // Стартовые углы камеры
    public float startX = 0f;
    public float startY = 20f;
    public float startDistance = 2f;

    private float x;
    private float y;

    // Для зума двумя пальцами
    private float initialDistance;
    private float initialDistanceValue;

    void Start()
    {
        ResetCamera();
    }

    void LateUpdate()
    {
        if (!target) return;

        if (IsPointerOverUI())
            return;

#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButton(1))
        {
            x += Input.GetAxis("Mouse X") * rotateSpeed * 0.02f;
            y -= Input.GetAxis("Mouse Y") * rotateSpeed * 0.02f;
            y = Mathf.Clamp(y, -90f, 90f);
        }

        distance -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);
#else
        if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Moved)
        {
            Touch touch = Input.GetTouch(0);
            x += touch.deltaPosition.x * rotateSpeed * 0.02f;
            y -= touch.deltaPosition.y * rotateSpeed * 0.02f;
            y = Mathf.Clamp(y, -90f, 90f);
        }

        if (Input.touchCount == 2)
        {
            Touch touch1 = Input.GetTouch(0);
            Touch touch2 = Input.GetTouch(1);

            if (touch2.phase == TouchPhase.Began)
            {
                initialDistance = Vector2.Distance(touch1.position, touch2.position);
                initialDistanceValue = distance;
            }
            else if (touch1.phase == TouchPhase.Moved || touch2.phase == TouchPhase.Moved)
            {
                float currentDistance = Vector2.Distance(touch1.position, touch2.position);
                float delta = currentDistance - initialDistance;
                distance = initialDistanceValue - delta * zoomSpeed * 0.01f;
                distance = Mathf.Clamp(distance, minDistance, maxDistance);
            }
        }
#endif

        Quaternion rotation = Quaternion.Euler(y, x, 0);
        Vector3 position = rotation * new Vector3(0f, 0f, -distance) + target.position;

        transform.rotation = rotation;
        transform.position = position;
    }

    public void ResetCamera()
    {
        x = startX;
        y = startY;
        distance = startDistance;

        if (target)
        {
            Quaternion rotation = Quaternion.Euler(y, x, 0);
            Vector3 position = rotation * new Vector3(0f, 0f, -distance) + target.position;
            transform.rotation = rotation;
            transform.position = position;
        }

        Debug.Log($"[OrbitCamera] Камера сброшена на startX={startX}, startY={startY}, distance={startDistance}");
    }

    private bool IsPointerOverUI()
    {
        if (EventSystem.current == null) return false;

        for (int i = 0; i < Input.touchCount; i++)
        {
            if (EventSystem.current.IsPointerOverGameObject(Input.GetTouch(i).fingerId))
                return true;
        }

        if (Input.GetMouseButton(0) && EventSystem.current.IsPointerOverGameObject())
            return true;

        return false;
    }
}