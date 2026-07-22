using UnityEngine;

public class EffectSphereScript : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		base.transform.localScale -= Vector3.one * Time.deltaTime * 3f;
		if (base.transform.localScale.x <= 0f)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
