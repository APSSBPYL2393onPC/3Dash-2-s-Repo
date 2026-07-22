using UnityEngine;

public class PathCamera : MonoBehaviour
{
	public float camSense = 1f;

	public float camSpd = 20f;

	public float camSpdFast = 50f;

	private float camSpdCurrent = 20f;

	private float scrollMultiplier = 50f;

	private Vector3 angles = Vector3.zero;

	private Vector3 resetPos;

	private Vector3 mousePos;

	private Vector3 mousePosPrev;

	public GameObject helpMenu;

	private void Start()
	{
		resetPos = base.transform.position;
	}

	private void Update()
	{
		if (helpMenu.activeSelf)
		{
			return;
		}
		Vector3 zero = Vector3.zero;
		mousePos = Input.mousePosition;
		if (Input.GetMouseButton(1))
		{
			float num = mousePos.y - mousePosPrev.y;
			float y = mousePos.x - mousePosPrev.x;
			Vector3 vector = new Vector3(0f - num, y, 0f);
			angles += vector * camSense;
			base.gameObject.transform.localEulerAngles = angles;
			if (Input.GetKey(KeyCode.W))
			{
				zero += base.transform.forward;
			}
			if (Input.GetKey(KeyCode.A))
			{
				zero += -base.transform.right;
			}
			if (Input.GetKey(KeyCode.S))
			{
				zero += -base.transform.forward;
			}
			if (Input.GetKey(KeyCode.D))
			{
				zero += base.transform.right;
			}
			if (Input.GetKey(KeyCode.LeftShift))
			{
				camSpdCurrent = camSpdFast;
			}
			else
			{
				camSpdCurrent = camSpd;
			}
		}
		if (Input.mouseScrollDelta.y > 0f)
		{
			zero += base.transform.forward * scrollMultiplier;
		}
		if (Input.mouseScrollDelta.y < 0f)
		{
			zero += -base.transform.forward * scrollMultiplier;
		}
		base.transform.position += zero * camSpdCurrent * Time.deltaTime;
		mousePosPrev = mousePos;
	}

	public void ResetPosition()
	{
		base.transform.position = resetPos;
		base.transform.rotation = Quaternion.identity;
		angles = Vector3.zero;
	}
}
