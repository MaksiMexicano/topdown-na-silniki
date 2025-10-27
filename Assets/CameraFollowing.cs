using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;       // gracz
    public float smoothSpeed = 0.125f;
    public float mapWidth = 32f;   // szerokoœæ mapy w unitach
    public float mapHeight = 32f;  // wysokoœæ mapy w unitach

    private float zOffset;
    private float minX, maxX, minY, maxY;

    void Start()
    {
        zOffset = transform.position.z;

        float camHalfHeight = Camera.main.orthographicSize;
        float camHalfWidth = camHalfHeight * Camera.main.aspect;

        minX = camHalfWidth;
        maxX = mapWidth - camHalfWidth;
        minY = camHalfHeight;
        maxY = mapHeight - camHalfHeight;
    }

    void LateUpdate()
    {
        if (player == null) return;

        // docelowa pozycja tylko X i Y
        float targetX = Mathf.Clamp(player.position.x, minX, maxX);
        float targetY = Mathf.Clamp(player.position.y, minY, maxY);

        Vector3 targetPosition = new Vector3(targetX, targetY, zOffset);

        // p³ynne pod¹¿anie kamery
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed);
    }
}
