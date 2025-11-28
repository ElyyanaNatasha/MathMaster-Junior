using UnityEngine;

public class MoveWhenTracked : MonoBehaviour
{
    public float speed = 1f;
    private bool isTracking = false;
    private bool isMoving = false;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    public void SetTracking(bool state)
    {
        isTracking = state;
    }

    void Update()
    {
        if (isTracking && Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.GetTouch(0).position);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform == this.transform)
                {
                    isMoving = true; // Start movement on touch
                }
            }
        }

        if (isMoving)
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
    }
}
