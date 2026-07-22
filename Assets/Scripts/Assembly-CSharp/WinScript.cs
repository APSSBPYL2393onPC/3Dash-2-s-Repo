using UnityEngine;

public class WinScript : MonoBehaviour
{
	private float timePassed;

	private void Start()
	{
		if ((bool)GameObject.FindGameObjectWithTag("EternalMusic"))
		{
			Object.Destroy(GameObject.FindGameObjectWithTag("EternalMusic"));
		}
	}

	private void Update()
	{
		timePassed += Time.deltaTime;
		if (timePassed > 4f)
		{
			Object.FindObjectOfType<PauseMenuManager>().blackoutSquare.SetActive(value: true);
		}
		GameObject.FindGameObjectWithTag("Music").GetComponent<AudioSource>().volume -= Time.deltaTime / 4f;
	}
}
