using UnityEngine;

public class BoomArm : MonoBehaviour
{
	public float spd = 30f;

	public Vector3 myEulerAngles;

	private Vector3 mousePos;

	private Vector3 mousePosPrev;

	private void Start()
	{
		myEulerAngles = base.transform.localEulerAngles;
		Cursor.lockState = CursorLockMode.Locked;
	}

	private void Update()
	{
		_ = Vector3.zero;
		mousePos = Input.mousePosition;
		float num = 0f - Input.GetAxisRaw("Mouse Y");
		float axisRaw = Input.GetAxisRaw("Mouse X");
		float num2 = 0f;
		if (Input.GetKey("z"))
		{
			num2 -= 60f;
		}
		if (Input.GetKey("c"))
		{
			num2 += 60f;
		}
		if (Input.GetKey(KeyCode.LeftShift))
		{
			num2 *= 3f;
		}
		float y = axisRaw * spd;
		float x = num * spd;
		float z = num2 * Time.deltaTime;
		myEulerAngles += new Vector3(x, y, z);
		base.transform.localEulerAngles = myEulerAngles;
		mousePosPrev = mousePos;
	}
}
