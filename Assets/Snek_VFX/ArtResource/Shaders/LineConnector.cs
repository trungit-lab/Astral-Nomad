using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LineConnector : MonoBehaviour
{
    public Transform objectA;
    public Transform objectB;
    public float startWidth = 1;
    public float endWidth = 1;

    private LineRenderer lineRenderer;

    void Start()
    {
        // Lấy LineRenderer từ GameObject hiện tại
        lineRenderer = GetComponent<LineRenderer>();

        // Cấu hình LineRenderer cơ bản
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = startWidth;
        lineRenderer.endWidth = endWidth;
        lineRenderer.useWorldSpace = true;

        if (objectA != null && objectB != null)
        {
            // Cập nhật vị trí 2 điểm của LineRenderer
            lineRenderer.SetPosition(0, objectA.position);
            lineRenderer.SetPosition(1, objectB.position);
        }
    }

    void Update()
    {
        
    }
    public void SetTarget(Transform target)
    {
        objectB = target;
    }
    public void SetOriginPos(Transform origin)
    {
        objectA = origin;
    }
}
