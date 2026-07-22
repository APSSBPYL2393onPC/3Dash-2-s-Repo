using System.Collections.Generic;
using PathCreation;
using UnityEngine;

public class PathSetterEditor : MonoBehaviour
{
	private PathCreator pathCreator;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void UpdatePath()
	{
		pathCreator = Object.FindObjectOfType<PathCreator>();
		if (LevelEditor.pathData.GetLength(0) <= 0)
		{
			return;
		}
		int[,] pathData = LevelEditor.pathData;
		if (pathData != null)
		{
			List<Vector3> list = new List<Vector3>();
			for (int i = 0; i < pathData.GetLength(0); i++)
			{
				list.Add(new Vector3(pathData[i, 0], pathData[i, 1], pathData[i, 2]) / 100f);
			}
			Vector3 vector = list[list.Count - 1];
			Vector3 vector2 = list[list.Count - 2];
			Vector3 vector3 = (vector - vector2).normalized * 2000f;
			list.Add(vector3 + vector);
			pathCreator.bezierPath = new BezierPath(list);
			pathCreator.bezierPath.ControlPointMode = BezierPath.ControlMode.Aligned;
			pathCreator.bezierPath.ControlPointMode = BezierPath.ControlMode.Automatic;
			for (int j = 0; j < pathData.GetLength(0); j++)
			{
				pathCreator.bezierPath.SetAnchorNormalAngle(j, pathData[j, 3]);
			}
		}
	}
}
