using UnityEngine;

public class HelpButton : MonoBehaviour
{
	public GameObject helpMenu;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void ButtonPressed()
	{
		helpMenu.SetActive(!helpMenu.activeSelf);
	}
}
