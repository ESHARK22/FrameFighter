using NaughtyAttributes;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class DynamicCamera : MonoBehaviour
{
    [BoxGroup("Components")] [Required] [SerializeField]
    private Camera targetCamera;

    [BoxGroup("Components")] [Required] [SerializeField]
    private GameManager gameManager;

    [BoxGroup("Zoom Settings")] [SerializeField]
    private float minZoomLimit = 5f;

    [BoxGroup("Zoom Settings")] [SerializeField]
    private float maxZoomLimit = 10f;

    [BoxGroup("Zoom Settings")] [SerializeField]
    private float zoomMultiplier = 0.6f;

    [BoxGroup("Zoom Settings")] [SerializeField]
    private float cameraLerpSpeed = 5f;

    [BoxGroup("Zoom Settings")] [SerializeField]
    private Vector2 cameraOffset = new Vector2(0f, 1f);

    [BoxGroup("Advantage Weighting")] [SerializeField]
    private float advantageWeight = 2.5f; 
    [BoxGroup("Advantage Weighting")] [SerializeField]
    private float hitstunWeight = 0.1f;

    [BoxGroup("Stage Bounds")] [SerializeField]
    private bool useStageBounds = true;

    [BoxGroup("Stage Bounds")] [SerializeField]
    private Vector2 minCameraBounds = new Vector2(-10f, -2f);

    [BoxGroup("Stage Bounds")] [SerializeField]
    private Vector2 maxCameraBounds = new Vector2(10f, 8f);

    private void LateUpdate()
    {
        var fighters = gameManager.ActiveFighters;
        if (fighters == null || fighters.Count == 0) return;

        var weightedSum = Vector2.zero;
        var totalWeight = 0f;

        var minX = float.PositiveInfinity;
        var maxX = float.NegativeInfinity;
        var minY = float.PositiveInfinity;
        var maxY = float.NegativeInfinity;

        foreach (var fighter in fighters)
        {
            if (fighter is null || !fighter.gameObject.activeInHierarchy) continue;

            Vector2 pos = fighter.transform.position;

            // Bounding box for all players
            if (pos.x < minX) minX = pos.x;
            if (pos.x > maxX) maxX = pos.x;
            if (pos.y < minY) minY = pos.y;
            if (pos.y > maxY) maxY = pos.y;

            var weight = 1f;
            if (fighter.IsInHitstun)
            {
                weight = hitstunWeight;
            }
            else if (fighter == gameManager.AdvantageFighter)
            {
                weight = advantageWeight;
            }

            weightedSum += pos * weight;
            totalWeight += weight;
        }

        if (totalWeight <= 0f) return;

        var targetXY = (weightedSum / totalWeight) + cameraOffset;

        if (useStageBounds)
        {
            targetXY.x = Mathf.Clamp(targetXY.x, minCameraBounds.x, maxCameraBounds.x);
            targetXY.y = Mathf.Clamp(targetXY.y, minCameraBounds.y, maxCameraBounds.y);
        }

        var targetPos = new Vector3(targetXY.x, targetXY.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, targetPos, cameraLerpSpeed * Time.deltaTime);

        var greatestDistance = Mathf.Max(maxX - minX, maxY - minY);
        var targetZoom = Mathf.Clamp(greatestDistance * zoomMultiplier, minZoomLimit, maxZoomLimit);

        targetCamera.orthographicSize = Mathf.Lerp(
            targetCamera.orthographicSize,
            targetZoom,
            cameraLerpSpeed * Time.deltaTime
        );
    }

    private void OnDrawGizmosSelected()
    {
        if (!useStageBounds) return;
        Gizmos.color = Color.yellow;
        Vector3 center = (minCameraBounds + maxCameraBounds) * 0.5f;
        Vector3 size = maxCameraBounds - minCameraBounds;
        Gizmos.DrawWireCube(center, size);
    }
}
