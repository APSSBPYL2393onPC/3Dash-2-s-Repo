using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelButtonScript : MonoBehaviour
{
	public int id = -1;

	public string levelName = "Default Level Name";

	public string author = "Default Author";

	public int difficulty;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI authorText;

	public Image difficultyImage;

	private LevelEditor editor;

	private void Start()
	{
		editor = Object.FindObjectOfType<LevelEditor>();
	}

	private void Update()
	{
		nameText.text = levelName;
		authorText.text = "by " + author;
		difficultyImage.sprite = editor.difficultySprites[difficulty];
	}

	public void OnPress()
	{
		Object.FindObjectOfType<OnlineLevelsHub>().LoadLevel(id);
	}
}
