using UnityEngine;

public class ColorChanger : MonoBehaviour
{
	public Color myColor = Color.black;

	public float myDistance = 10000f;

	private LevelManager levelManager;

	private void Start()
	{
		levelManager = (LevelManager)Object.FindObjectOfType(typeof(LevelManager), includeInactive: true);
	}

	private void Update()
	{
		if (PathFollower.distanceTravelled > myDistance)
		{
			levelManager.levelColor = myColor;
			Object.Destroy(base.gameObject);
		}
	}
}
