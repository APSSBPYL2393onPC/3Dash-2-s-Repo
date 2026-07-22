using PathCreation;
using UnityEngine;

public class Bean : MonoBehaviour
{
	public PathCreator pathCreator;

	private void Start()
	{
		pathCreator.bezierPath.SplitSegment(base.transform.position, 1, 0.5f);
	}

	private void Update()
	{
		if (Input.GetKey(KeyCode.A))
		{
			base.transform.position += new Vector3(1f, 0f, 0f);
			pathCreator.bezierPath.MovePoint(6, base.transform.position);
		}
	}
}
