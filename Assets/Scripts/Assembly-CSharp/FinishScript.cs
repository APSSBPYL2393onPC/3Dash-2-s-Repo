using UnityEngine;

public class FinishScript : MonoBehaviour
{
	public bool activated;

	public GameObject onHit;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerStay(Collider other)
	{
		if (!activated)
		{
			GameObject gameObject = other.gameObject;
			if (gameObject.tag == "Player")
			{
				PlayerScript component = gameObject.GetComponent<PlayerScript>();
				activated = true;
				onHit.SetActive(value: true);
				component.Win();
			}
		}
	}
}
