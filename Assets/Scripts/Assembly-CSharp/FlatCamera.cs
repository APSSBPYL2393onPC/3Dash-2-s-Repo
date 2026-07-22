using UnityEngine;
using UnityEngine.UI;

public class FlatCamera : MonoBehaviour
{
	public float camSpdNormal = 20f;

	public float camSpdFast = 150f;

	public float leftBound;

	public float rightBound = 3000f;

	public float topBound = 30f;

	public float bottomBound = -10f;

	public Camera cam;

	public Slider worldSlider;

	public float leftSide;

	public float rightSide;

	private Vector3 mousePos;

	private Vector3 mousePosPrev;

	private void Start()
	{
	}

	private void Update()
	{
		mousePos = Input.mousePosition;
		if (Input.GetMouseButton(2))
		{
			Vector3 v = cam.ScreenToWorldPoint(mousePosPrev) - cam.ScreenToWorldPoint(mousePos);
			v = Utils.ChangeZ(v, 0f);
			base.transform.position += v;
		}
		mousePosPrev = mousePos;
		float num = camSpdNormal;
		if (Input.GetKey(KeyCode.LeftShift))
		{
			num = camSpdFast;
		}
		if (Input.GetKey(KeyCode.A))
		{
			base.transform.position += Vector3.left * num * Time.deltaTime;
		}
		if (Input.GetKey(KeyCode.D))
		{
			base.transform.position += Vector3.right * num * Time.deltaTime;
		}
		if (Input.GetKey(KeyCode.W))
		{
			base.transform.position += Vector3.up * num * Time.deltaTime;
		}
		if (Input.GetKey(KeyCode.S))
		{
			base.transform.position += Vector3.down * num * Time.deltaTime;
		}
		ClampPosition();
		UpdateSlider();
	}

	public void ClampPosition()
	{
		float x = base.transform.position.x;
		float y = base.transform.position.y;
		float num = 2f * cam.orthographicSize;
		float num2 = num * cam.aspect;
		float x2 = Mathf.Clamp(x, leftBound + num2 / 2f, rightBound - num2 / 2f);
		float y2 = Mathf.Clamp(y, bottomBound + num / 2f, topBound - num / 2f);
		base.transform.position = new Vector3(x2, y2, -10f);
		leftSide = base.transform.position.x - num2 / 2f;
		rightSide = base.transform.position.x + num2 / 2f;
	}

	public void SetWorldX()
	{
		base.transform.position = Utils.ChangeX(base.transform.position, worldSlider.value * rightBound);
	}

	private void UpdateSlider()
	{
		worldSlider.value = base.transform.position.x / rightBound;
	}
}
