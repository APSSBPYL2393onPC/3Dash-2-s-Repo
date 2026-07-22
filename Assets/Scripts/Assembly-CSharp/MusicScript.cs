using UnityEngine;

public class MusicScript : MonoBehaviour
{
	private bool activated;

	private void Start()
	{
	}

	private void Update()
	{
		if (!activated && PathFollower.distanceTravelled > 0f)
		{
			base.gameObject.GetComponent<AudioSource>().Play();
			activated = true;
		}
	}
}
