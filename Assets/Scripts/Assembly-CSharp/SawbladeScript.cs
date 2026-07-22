using UnityEngine;

public class SawbladeScript : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		base.transform.localEulerAngles += new Vector3(0f, 0f, -180f * Time.deltaTime);
	}
}
