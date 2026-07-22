using UnityEngine;
using UnityEngine.EventSystems;

public class PracticeButtonIndividual : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
{
	public PracticeButtonScript pb;

	public string function = "create";

	private bool nullifying;

	private void Start()
	{
	}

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
		if (function == "create")
		{
			pb.MakeCP();
		}
		else
		{
			pb.DeleteCP();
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
