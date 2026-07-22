using TMPro;
using UnityEngine;

public class IDViewer : MonoBehaviour
{
	public TextMeshProUGUI myText;

	private void Start()
	{
	}

	private void Update()
	{
		myText.text = "ID: " + LevelEditor.currentID;
	}
}
