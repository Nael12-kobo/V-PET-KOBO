using UnityEngine;

public class LookAt : MonoBehaviour
{
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        // Get mouse position in screen space
        Vector3 mousePosition = Input.mousePosition;

        // Convert screen space to world space (assuming z = 0 in 2D)
        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, mainCamera.nearClipPlane));

        // Set the Z to 0 to keep it on the same plane as your model
        worldPosition.z = 0;

        // Move the target to the world mouse position
        transform.position = worldPosition;
    }
}