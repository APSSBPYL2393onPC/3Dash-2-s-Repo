using System.Collections.Generic;
using PathCreation;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraAnimator : MonoBehaviour
{
	public BoomArm boomArm;

	public static List<float[]> recordedPoints;

	private PathCreator pathCreator;

	public GameObject block;

	public GameObject gfx;

	public float playerHeight;

	public GameObject startOverlay;

	public GameObject recordingOverlay;

	public GameObject particles;

	private float time;

	private float checkingTime;

	public static float timeScale = 1f;

	public static float timeStep = 0.5f;

	private PathFollower pathFollower;

	private void Awake()
	{
		Object.FindObjectOfType<LevelManagerEditor>().levelColor = LevelEditor.startingColor;
	}

	private void Start()
	{
		recordedPoints = new List<float[]>();
		pathFollower = Object.FindObjectOfType<PathFollower>();
		pathCreator = Object.FindObjectOfType<PathCreator>();
		Time.timeScale = timeScale;
		if (LevelEditor.pathData.GetLength(0) > 0)
		{
			UpdatePath();
		}
		Object.FindObjectOfType<PathFollower>().UpdatePositionInstant(0f);
	}

	private void Update()
	{
		if (pathFollower.ready)
		{
			time += Time.deltaTime;
			if (time > checkingTime)
			{
				RecordArm();
				checkingTime += timeStep;
			}
		}
		particles.SetActive(value: false);
		startOverlay.SetActive(!pathFollower.ready);
		recordingOverlay.SetActive(pathFollower.ready);
		block.transform.localPosition = new Vector3(0f, playerHeight, 0f);
		gfx.transform.localRotation = Quaternion.identity;
		float num = 0f;
		float num2 = 3f;
		if (Input.GetKey(KeyCode.LeftShift))
		{
			num2 = 10f;
		}
		if (Input.GetKey(KeyCode.W))
		{
			num += 1f;
		}
		if (Input.GetKey(KeyCode.S))
		{
			num -= 1f;
		}
		if (!pathFollower.ready)
		{
			num = 0f;
		}
		playerHeight += num * num2 * Time.deltaTime;
		if ((Input.GetKey(KeyCode.Escape) && pathFollower.ready) || PathFollower.distanceTravelled > 2100f)
		{
			if (pathFollower.ready)
			{
				RecordArm();
			}
			else
			{
				recordedPoints = null;
			}
			Cursor.lockState = CursorLockMode.None;
			Time.timeScale = 1f;
			SceneManager.LoadScene("Camera Animator Hub");
		}
	}

	private void RecordArm()
	{
		float[] array = new float[4];
		Vector3 myEulerAngles = boomArm.myEulerAngles;
		array[0] = myEulerAngles.x;
		array[1] = myEulerAngles.y;
		array[2] = myEulerAngles.z;
		array[3] = time;
		recordedPoints.Add(array);
	}

	private void UpdatePath()
	{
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
