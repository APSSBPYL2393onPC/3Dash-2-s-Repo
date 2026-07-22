using UnityEngine;

public class PracticeButtonScript : MonoBehaviour
{
	public GameObject holder;

	private void LateUpdate()
	{
		holder.SetActive(!PauseMenuManager.paused && PauseMenuManager.inPracticeMode);
	}

	public void NullifyPlayerInput()
	{
		PlayerScript playerScript = Object.FindObjectOfType<PlayerScript>();
		if (playerScript != null)
		{
			playerScript.jumpInput = false;
			playerScript.jumpInputPressed = false;
		}
	}

	public void MakeCP()
	{
		NullifyPlayerInput();
		PlayerScript playerScript = Object.FindObjectOfType<PlayerScript>();
		if (playerScript != null)
		{
			playerScript.MakeCheckpoint();
		}
	}

	public void DeleteCP()
	{
		NullifyPlayerInput();
	}
}
