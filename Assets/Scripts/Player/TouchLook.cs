using UnityEngine;
using UnityEngine.EventSystems;

public class TouchLook : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    public float lookSensitivity = 2f;
    public Transform playerBody;
    public Transform cameraHolder;

    private float xRotation = 0f;
    private bool isDragging = false;

    public void OnPointerDown(PointerEventData eventData)
    {
        isDragging = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging) return;

        float mouseX = eventData.delta.x * lookSensitivity * Time.deltaTime;
        float mouseY = eventData.delta.y * lookSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -75f, 75f);

        cameraHolder.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);
    }
}
