using PathCreation;
using UnityEngine;

public class PathFollower : MonoBehaviour
{
	public PathCreator pathCreator;

	public EndOfPathInstruction endOfPathInstruction;

	public float speed = 5f;

	public static float distanceTravelled;

	public GameObject gfx;

	public bool isMoving;

	public bool ready;

	public bool waitForClick;

	private void Awake()
	{
		if (pathCreator != null)
		{
			pathCreator.pathUpdated += OnPathChanged;
		}
	}

	private void FixedUpdate()
	{
		if (!ready)
		{
			return;
		}
		if (!isMoving)
		{
			GameObject obj = GameObject.FindGameObjectWithTag("EternalMusic");
			AudioSource component = GameObject.FindGameObjectWithTag("Music").GetComponent<AudioSource>();
			isMoving = true;
			Object.FindObjectOfType<Animator>().Play("Cam Animation 1", 0, 0f);
			if ((bool)obj)
			{
				GameObject recentCheckpoint = PlayerScript.GetRecentCheckpoint();
				if (recentCheckpoint != null)
				{
					Animator animator = Object.FindObjectOfType<Animator>();
					if ((bool)animator)
					{
						animator.Play("Cam Animation 1", 0, recentCheckpoint.GetComponent<CheckpointScript>().savedCameraTime);
					}
				}
			}
			else if (component.enabled)
			{
				component.Play();
			}
		}
		distanceTravelled += speed * Time.fixedDeltaTime;
		base.transform.position = pathCreator.path.GetPointAtDistance(distanceTravelled, endOfPathInstruction);
		gfx.transform.rotation = pathCreator.path.GetRotationAtDistance(distanceTravelled, endOfPathInstruction);
		gfx.transform.localEulerAngles = Utils.ChangeZ(gfx.transform.localEulerAngles, gfx.transform.localEulerAngles.z + 90f);
	}

	private void Update()
	{
		if (!waitForClick)
		{
			ready = true;
		}
		else if (Input.GetMouseButtonUp(0))
		{
			ready = true;
		}
	}

	private void OnPathChanged()
	{
		distanceTravelled = pathCreator.path.GetClosestDistanceAlongPath(base.transform.position);
	}

	public void UpdatePositionInstant(float dist)
	{
		base.transform.position = pathCreator.path.GetPointAtDistance(dist, endOfPathInstruction);
		gfx.transform.rotation = pathCreator.path.GetRotationAtDistance(dist, endOfPathInstruction);
		gfx.transform.localEulerAngles = Utils.ChangeZ(gfx.transform.localEulerAngles, gfx.transform.localEulerAngles.z + 90f);
	}
}
