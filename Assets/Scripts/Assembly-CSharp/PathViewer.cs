using PathCreation;
using UnityEngine;

public class PathViewer : MonoBehaviour
{
	public LineRenderer lr;

	public float lineLength = 15f;

	private Vector3[] positions = new Vector3[80];

	private PathCreator pathCreator;

	private void Start()
	{
		pathCreator = Object.FindObjectOfType<PathCreator>();
	}

	private void Update()
	{
		int positionCount = lr.positionCount;
		float num = lineLength / (float)positionCount;
		for (int i = 0; i < positionCount; i++)
		{
			float num2 = PathFollower.distanceTravelled - lineLength / 2f;
			num2 += (float)i * num;
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			Vector3 pointAtDistance = pathCreator.path.GetPointAtDistance(num2);
			positions[i] = new Vector3(pointAtDistance.x, -0.45f, pointAtDistance.z);
		}
		lr.SetPositions(positions);
	}
}
