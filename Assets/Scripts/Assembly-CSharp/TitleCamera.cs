using UnityEngine;

public class TitleCamera : MonoBehaviour
{
	public float rotateSpd = 5f;

	private void Start()
	{
	}

	private void Update()
	{
		base.transform.localEulerAngles += new Vector3(0f, rotateSpd, 0f) * Time.deltaTime;
	}
}
