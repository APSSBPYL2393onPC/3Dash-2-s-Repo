using UnityEngine;
using UnityEngine.EventSystems;

public class PauseButtonScript : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
{
	private bool nullifying;

	private void LateUpdate()
	{
		if (nullifying)
		{
			NullifyPlayerInput();
		}
	}

	private void NullifyPlayerInput()
	{
		PlayerScript playerScript = Object.FindObjectOfType<PlayerScript>();
		if (playerScript != null)
		{
			playerScript.jumpInput = false;
			playerScript.jumpInputPressed = false;
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		nullifying = true;
		if (eventData.pointerCurrentRaycast.gameObject.name == "Pause Button")
		{
			Object.FindObjectOfType<PauseMenuManager>().PauseButton();
			Object.FindObjectOfType<PlayerScript>().jumpInput = false;
			Object.FindObjectOfType<PlayerScript>().jumpInputPressed = false;
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		nullifying = false;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		nullifying = false;
	}
}
