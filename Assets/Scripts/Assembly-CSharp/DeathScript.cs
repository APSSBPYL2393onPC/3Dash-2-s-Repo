using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScript : MonoBehaviour
{
	private float timePassed;

	private void Update()
	{
		timePassed += Time.deltaTime;
		if (timePassed > 1.2f)
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}
	}
}
