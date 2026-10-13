using System.Collections.Generic;
using UnityEngine;

public class LighConnect : MonoBehaviour
{
    [SerializeField] List<LineConnector> lineConnectors;
    [SerializeField] LineConnector lineDefault;
    [SerializeField] Transform targetTransform;
    bool useDefaultLine = true;

    public void Init(bool useDefault, Color lineColor)
    {
        useDefaultLine = useDefault;
        lineDefault.gameObject.SetActive(useDefaultLine);
        LineRenderer lr = lineDefault.GetComponent<LineRenderer>();
        lr.startColor = lineColor;
        lr.endColor = lineColor;

        SetOriginLine(targetTransform);
        SetTargetLine(this.transform);
    }
    void SetTargetLine(Transform target)
    {
        if (useDefaultLine)
        {
            lineDefault.SetTarget(target);
            return;
        }

        foreach (var line in lineConnectors)
        {
            line.SetTarget(target);
        }
    }
    void SetOriginLine(Transform origin)
    {
        if(useDefaultLine)
        {
            lineDefault.SetOriginPos(origin);
            return;
        }
        foreach (var line in lineConnectors)
        {
            line.SetOriginPos(origin);
        }
    }
}
