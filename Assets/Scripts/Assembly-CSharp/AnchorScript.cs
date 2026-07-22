using UnityEngine;

public class AnchorScript : MonoBehaviour
{
	public int angle;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Snap()
	{
		float x = Mathf.Round(base.transform.position.x * 100f) / 100f;
		float y = Mathf.Round(base.transform.position.y * 100f) / 100f;
		float z = Mathf.Round(base.transform.position.z * 100f) / 100f;
		base.transform.position = new Vector3(x, y, z);
	}
}
