using UnityEngine;
using Unity.VisualScripting;


using UnityEditor;
#if UNITY_EDITOR
[CustomEditor(typeof(CircleLine))]
public class CircleLineEditor : Editor {

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        CircleLine sim = (CircleLine)target;

        if (GUILayout.Button("DrawCircle"))
        {
            sim.DrawCircle();
        }
    }

}
#endif

public class CircleLine : MonoBehaviour
{
#if UNITY_EDITOR
    public int steps = 32;
    public int loop = 1;
    public float radius = 1;
    private LineRenderer _lr;

    void Start()
    {
        _lr = transform.GetComponent<LineRenderer>();
    }
    public void DrawCircle()
    {
        if (_lr == null) _lr = transform.GetComponent<LineRenderer>();
        if (steps > 0)
        {
            int totalSteps = steps * loop;
            _lr.positionCount = totalSteps;
            for (int i = 0; i < totalSteps; i++)
            {
                float currentAngle = 2 * Mathf.PI * i / steps;
                float x = Mathf.Cos(currentAngle) * radius;
                float y = Mathf.Sin(currentAngle) * radius;
                Vector3 currentPos = new Vector3(x, y, 0);
                _lr.SetPosition(i, currentPos);
            }
        }
    }
#endif
}
