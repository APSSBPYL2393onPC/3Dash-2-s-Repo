using UnityEngine;

public class CheckpointScript : MonoBehaviour
{
	public float savedX;

	public float savedY;

	public int savedMode;

	public float savedSize;

	public float savedSpd;

	public float savedVsp;

	public float savedGrav;

	public float savedMusicPos;

	public float savedCameraTime;

	public Color savedColor = Color.black;

	public float savedCameraHeight;

	public Vector3 savedCameraPos = Vector3.zero;

	public float savedZsp;

	public int savedGravDirection;

	public float savedZ;

	private void Start()
	{
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void Update()
	{
	}
}
