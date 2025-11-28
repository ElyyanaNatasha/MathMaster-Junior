using UnityEngine;

public class RotateOnTouch : MonoBehaviour
{
    private float rotationSpeed = 0.2f;
    private Vector2 lastTouchPosition;
    private bool isDragging = false;

    void Update()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                lastTouchPosition = touch.position;
                isDragging = true;
            }
            else if (touch.phase == TouchPhase.Moved && isDragging)
            {
                Vector2 delta = touch.position - lastTouchPosition;
                float rotationY = -delta.x * rotationSpeed;
                transform.Rotate(0, rotationY, 0);
                lastTouchPosition = touch.position;
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                isDragging = false;
            }
        }
    }
}

