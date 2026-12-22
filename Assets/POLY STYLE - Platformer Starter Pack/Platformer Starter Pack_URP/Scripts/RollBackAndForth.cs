using UnityEngine;

public class RollBackAndForth : MonoBehaviour
{
    [Header("Movement (Distance from Start)")]
    [SerializeField] private Vector3 moveOffset = new Vector3(5f, 0f, 0f);
    [SerializeField] private float moveSpeed = 1.5f;

    [Header("Roll Spin (Degrees per Second)")]
    [SerializeField] private Vector3 spinSpeed = new Vector3(360f, 0f, 0f);
    [SerializeField] private bool reverseSpinOnReturn = true;

    [Header("Slope Following (Optional)")]
    [SerializeField] private bool followGround = false;
    [SerializeField] private float surfaceOffset = 0.5f;
    [SerializeField] private float groundCheckHeight = 3f;
    [SerializeField] private float groundCheckDistance = 10f;

    private Vector3 startPos;
    private float startTime;

    void Start()
    {
        startPos = transform.localPosition;
        startTime = Time.time;
    }

    void Update()
    {
        float phase = (Time.time - startTime) * moveSpeed;

        // Starts smoothly at t = 0 (at startPos) and goes 0 -> 1 -> 0
        float t = 0.5f * (1f - Mathf.Cos(phase));
        transform.localPosition = startPos + moveOffset * t;

        if (followGround)
        {
            SnapToGroundSurface();
        }

        // Smoothly match spin direction and deceleration at the turnarounds
        float spinFactor = reverseSpinOnReturn ? Mathf.Sin(phase) : 1f;
        transform.Rotate(spinSpeed * spinFactor * Time.deltaTime, Space.Self);
    }

    private void SnapToGroundSurface()
    {
        Vector3 worldPos = transform.position;
        Vector3 rayOrigin = new Vector3(worldPos.x, worldPos.y + groundCheckHeight, worldPos.z);

        RaycastHit[] hits = Physics.RaycastAll(
            rayOrigin,
            Vector3.down,
            groundCheckHeight + groundCheckDistance,
            ~0,
            QueryTriggerInteraction.Ignore
        );

        float closestDist = float.MaxValue;
        float bestY = worldPos.y;
        bool foundGround = false;

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
                continue;
            if (hit.collider.CompareTag("Player") || hit.collider.CompareTag("Hazard"))
                continue;

            float distToTarget = Mathf.Abs((hit.point.y + surfaceOffset) - worldPos.y);
            if (distToTarget < closestDist)
            {
                closestDist = distToTarget;
                bestY = hit.point.y + surfaceOffset;
                foundGround = true;
            }
        }

        if (foundGround)
        {
            worldPos.y = bestY;
            transform.position = worldPos;
        }
    }
}
