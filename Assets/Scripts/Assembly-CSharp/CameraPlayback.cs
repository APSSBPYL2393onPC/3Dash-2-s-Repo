using UnityEngine;

public class CameraPlayback : MonoBehaviour
{
	public int[,] data;

	public AnimationCurve curveX = new AnimationCurve();

	public AnimationCurve curveY = new AnimationCurve();

	public AnimationCurve curveZ = new AnimationCurve();

	public float currentTime;

	private PathFollower pathFollower;

	private void FixedUpdate()
	{
		if (pathFollower.ready)
		{
			currentTime += Time.fixedDeltaTime;
		}
	}

	private void Update()
	{
		SetAtTime(currentTime);
	}

	public void InitializeCurves()
	{
		data = LevelEditor.cameraData;
		pathFollower = Object.FindObjectOfType<PathFollower>();
		if (data != null)
		{
			for (int i = 0; i < data.GetLength(0); i++)
			{
				curveX.AddKey(data[i, 3], data[i, 0]);
				curveY.AddKey(data[i, 3], data[i, 1]);
				curveZ.AddKey(data[i, 3], data[i, 2]);
			}
		}
	}

	public void SetAtTime(float time)
	{
		float x = curveX.Evaluate(time * 10f) / 10f;
		float y = curveY.Evaluate(time * 10f) / 10f;
		float z = curveZ.Evaluate(time * 10f) / 10f;
		base.transform.localEulerAngles = new Vector3(x, y, z);
	}
}
