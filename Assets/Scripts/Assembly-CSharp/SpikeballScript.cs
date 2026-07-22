using UnityEngine;

public class SpikeballScript : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		base.transform.Rotate(new Vector3(3f, 8f, 10f) * Time.deltaTime * 15f);
	}
}
