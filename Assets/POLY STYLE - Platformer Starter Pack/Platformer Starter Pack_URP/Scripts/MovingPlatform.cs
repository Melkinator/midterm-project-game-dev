using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Platform Movement")]
    [SerializeField] private Vector3 moveOffset = new Vector3(4f, 0f, 0f);
    [SerializeField] private float moveSpeed = 1.2f;
    [SerializeField] private float timeOffset = 0f;

    private Vector3 startPos;
    private Vector3 lastPos;
    private float startTime;

    void Start()
    {
        startPos = transform.position;
        lastPos = startPos;
        startTime = Time.time;
    }

    void FixedUpdate()
    {
        float phase = (Time.time - startTime + timeOffset) * moveSpeed;
        float t = 0.5f * (1f - Mathf.Cos(phase));
        Vector3 newPos = startPos + moveOffset * t;
        Vector3 delta = newPos - lastPos;
        transform.position = newPos;
        lastPos = newPos;

        if (delta.sqrMagnitude > 0.0000001f)
        {
            Collider col = GetComponentInChildren<Collider>();
            if (col != null)
            {
                Bounds b = col.bounds;
                Vector3 boxCenter = new Vector3(b.center.x, b.max.y + 0.4f, b.center.z);
                Vector3 halfExtents = new Vector3(b.extents.x + 0.15f, 0.4f, b.extents.z + 0.15f);
                Collider[] hits = Physics.OverlapBox(boxCenter, halfExtents);
                foreach (Collider hit in hits)
                {
                    PlayerController pc = hit.GetComponentInParent<PlayerController>();
                    if (pc != null)
                    {
                        Rigidbody prb = pc.GetComponent<Rigidbody>();
                        if (prb != null)
                            prb.MovePosition(prb.position + delta);
                        else
                            pc.transform.position += delta;
                        break;
                    }
                }
            }
        }
    }
}
