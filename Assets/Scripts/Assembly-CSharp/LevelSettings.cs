using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelSettings : MonoBehaviour
{
	public TMP_InputField nameField;

	public TMP_InputField authorField;

	public Image difficultyImage;

	public TextMeshProUGUI songText;

	public TextMeshProUGUI songAuthorText;

	public Image playButtonImage;

	public TMP_InputField songStartField;

	public TextMeshProUGUI floorText;

	public TextMeshProUGUI backgroundText;

	public Slider startColorSlider;

	public GameObject deletionMenu;

	public GameObject deleteButton;

	public string[] songNames;

	public string[] songAuthors;

	public Sprite playSprite;

	public Sprite pauseSprite;

	public AudioSource myAudioSource;

	private LevelEditor editor;

	private bool songStartIsValid;

	private void Start()
	{
		editor = UnityEngine.Object.FindObjectOfType<LevelEditor>();
		PushToFields();
		TMP_InputField tMP_InputField = nameField;
		tMP_InputField.onValidateInput = (TMP_InputField.OnValidateInput)Delegate.Combine(tMP_InputField.onValidateInput, (TMP_InputField.OnValidateInput)((string input, int charIndex, char addedChar) => MyValidate(addedChar)));
		TMP_InputField tMP_InputField2 = authorField;
		tMP_InputField2.onValidateInput = (TMP_InputField.OnValidateInput)Delegate.Combine(tMP_InputField2.onValidateInput, (TMP_InputField.OnValidateInput)((string input, int charIndex, char addedChar) => MyValidate(addedChar)));
	}

	private char MyValidate(char addedChar)
	{
		if (!char.IsLetterOrDigit(addedChar) && addedChar != ' ')
		{
			return '\0';
		}
		return addedChar;
	}

	private void Update()
	{
		myAudioSource.clip = LevelEditor.song;
		songStartIsValid = songStartField.text.Length > 0;
		if (songStartIsValid && myAudioSource.clip != null)
		{
			int.Parse(songStartField.text);
			if ((float)int.Parse(songStartField.text) > myAudioSource.clip.length * 1000f)
			{
				songStartField.text = Mathf.FloorToInt(myAudioSource.clip.length * 1000f).ToString();
			}
			if (int.Parse(songStartField.text) < 0)
			{
				songStartField.text = "0";
			}
		}
		else if (!songStartField.isFocused)
		{
			songStartField.text = "0";
		}
		PushToData();
		UpdateVisuals();
	}

	private void UpdateVisuals()
	{
		difficultyImage.sprite = editor.difficultySprites[LevelEditor.difficulty];
		songText.text = songNames[LevelEditor.songId];
		songAuthorText.text = songAuthors[LevelEditor.songId];
		if (myAudioSource.isPlaying)
		{
			playButtonImage.sprite = pauseSprite;
		}
		else
		{
			playButtonImage.sprite = playSprite;
		}
		floorText.text = LevelEditor.floorId.ToString();
		backgroundText.text = LevelEditor.backgroundId.ToString();
	}

	private void PushToData()
	{
		LevelEditor.levelName = nameField.text;
		LevelEditor.levelAuthor = authorField.text;
		if (songStartIsValid)
		{
			LevelEditor.songStartTime = int.Parse(songStartField.text);
		}
		LevelEditor.startingColor = Color.HSVToRGB(startColorSlider.value, 0.7f, 0.9f);
		editor.UpdateColors();
	}

	private void PushToFields()
	{
		nameField.text = LevelEditor.levelName;
		authorField.text = LevelEditor.levelAuthor;
		songStartField.text = LevelEditor.songStartTime.ToString();
		Color.RGBToHSV(LevelEditor.startingColor, out var H, out var _, out var _);
		startColorSlider.value = H;
	}

	public void difficultyButton(int modifier)
	{
		LevelEditor.difficulty += modifier;
		LevelEditor.difficulty = loop(LevelEditor.difficulty, 0, editor.difficultySprites.Length - 1);
	}

	public void songButton(int modifier)
	{
		LevelEditor.songId += modifier;
		LevelEditor.songId = loop(LevelEditor.songId, 0, songNames.Length - 1);
	}

	public void floorButton(int modifier)
	{
		LevelEditor.floorId += modifier;
		LevelEditor.floorId = loop(LevelEditor.floorId, 0, editor.floors.Length - 1);
	}

	public void backgroundButton(int modifier)
	{
		LevelEditor.backgroundId += modifier;
		LevelEditor.backgroundId = loop(LevelEditor.backgroundId, 0, editor.backgrounds.Length - 1);
	}

	public void DeleteButton()
	{
		deleteButton.SetActive(value: false);
		deletionMenu.SetActive(value: true);
	}

	public void ActuallyDelete()
	{
		LevelEditor.DeleteLevel();
	}

	public void ReturnToDeleteButton()
	{
		deleteButton.SetActive(value: true);
		deletionMenu.SetActive(value: false);
	}

	public void playButton()
	{
		if (myAudioSource.isPlaying)
		{
			myAudioSource.Stop();
			return;
		}
		myAudioSource.time = (float)LevelEditor.songStartTime / 1000f;
		myAudioSource.Play();
	}

	private int loop(int value, int min, int max)
	{
		int num = value;
		if (num < min)
		{
			num += max - min + 1;
		}
		if (num > max)
		{
			num -= max - min + 1;
		}
		return num;
	}
}
