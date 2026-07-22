using PathCreation;
using UnityEngine;

public class LevelPathRenderer : MonoBehaviour
{
	public LineRenderer lr;

	private Vector3[] positions = new Vector3[0];

	private PathCreator pathCreator;

	private void Start()
	{
		pathCreator = Object.FindObjectOfType<PathCreator>();
	}

	private void Update()
	{
		positions = pathCreator.path.localPoints;
		lr.positionCount = positions.Length;
		lr.SetPositions(positions);
	}
}
