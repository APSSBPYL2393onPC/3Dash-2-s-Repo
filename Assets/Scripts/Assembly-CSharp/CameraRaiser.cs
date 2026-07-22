using UnityEngine;

public class CameraRaiser : MonoBehaviour
{
	public Transform block;

	public float cameraHeight = 6f;

	public float myHeight;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
		float num = block.localPosition.y + 1f;
		float num2 = num - myHeight;
		float num3 = myHeight;
		if (num2 > cameraHeight)
		{
			num3 += num2 - cameraHeight;
		}
		if (num2 < 0f)
		{
			num3 = num;
		}
		myHeight = Mathf.Lerp(myHeight, num3, 0.03f);
		base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, block.transform.up * myHeight, 0.03f);
	}
}
