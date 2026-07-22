using System.Collections.Generic;
using PathCreation;
using UnityEngine;

public class PathPaster : MonoBehaviour
{
    public List<PathElementPaste> pathElementList = new List<PathElementPaste>();
    public List<Vector3> pathAnchorPositions = new List<Vector3>();
    public List<float> pathAnchorAngles = new List<float>();
    public int elementCount;
    public PathCreator pathCreator;
    public bool exportList;

    void Start()
    {
        if (exportList)
        {
            elementCount = pathCreator.bezierPath.NumAnchorPoints;

            for (int i = 0; i < elementCount; i++)
            {
                float pathAngle = pathCreator.bezierPath.GetAnchorNormalAngle(i);
                Vector3 pathPos = pathCreator.transform.TransformPoint(
                    pathCreator.bezierPath.GetPoint(i * 3)
                );

                pathElementList.Add
                (
                    new PathElementPaste
                    (
                        pathPos,
                        pathAngle
                    )
                );

                pathAnchorPositions.Add(pathPos);
                pathAnchorAngles.Add(pathAngle);
            }
        }
        else
        {
            pathCreator.bezierPath = new BezierPath(pathAnchorPositions, false, PathSpace.xyz);
            
            for (int i = 0; i < pathAnchorAngles.Count; i++)
            {
                pathCreator.bezierPath.SetAnchorNormalAngle(i, pathAnchorAngles[i]);
            }
        }
    }
}

[System.Serializable]
public class PathElementPaste
{
    public Vector3 position;
    public float angle;

    public PathElementPaste(Vector3 pos, float ang)
    {
        position = pos;
        angle = ang;
    }
}
