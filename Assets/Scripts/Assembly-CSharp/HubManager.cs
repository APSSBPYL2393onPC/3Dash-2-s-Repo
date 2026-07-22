using UnityEngine;
using UnityEngine.SceneManagement;

public class HubManager : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public void GoToScene(string name)
	{
		SceneManager.LoadScene(name);
	}
}
