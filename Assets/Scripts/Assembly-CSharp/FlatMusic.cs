using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FlatMusic : MonoBehaviour
{
	public GameObject timeLine;

	public GameObject marker;

	public GameObject markerButton;

	public AudioSource audioSource;

	private List<GameObject>[][] levelData;

	public Sprite playSprite;

	public Sprite stopSprite;

	public Image playButtonImage;

	public bool playing;

	private float playX;

	private float spd = 10.4f;

	private void Start()
	{
	}

	private void Update()
	{
		markerButton.SetActive(GameObject.FindGameObjectsWithTag("Marker").Length != 0);
		audioSource.clip = LevelEditor.song;
		levelData = Object.FindObjectOfType<FlatEditor>().levelData;
		if (Input.GetKeyDown(KeyCode.P))
		{
			PlayButton();
		}
		if (Input.GetKeyDown(KeyCode.M))
		{
			RemoveMarkers();
		}
		timeLine.SetActive(playing);
		if (playing)
		{
			playButtonImage.sprite = stopSprite;
			playX += spd * Time.deltaTime;
			timeLine.transform.position = new Vector3(playX, 0f, 0f);
			int num = Mathf.FloorToInt(playX);
			if (num >= 1998)
			{
				StopSong();
			}
			for (int i = 0; i < levelData.Length; i++)
			{
				List<GameObject> list = levelData[i][num];
				for (int j = 0; j < list.Count; j++)
				{
					int index = list[j].GetComponent<FlatItem>().index;
					if (index == 27)
					{
						spd = 10.4f;
					}
					if (index == 28)
					{
						spd = 12.9f;
					}
					if (index == 29)
					{
						spd = 15.6f;
					}
				}
			}
			if (timeLine.transform.position.x > Camera.main.gameObject.transform.position.x)
			{
				Camera.main.gameObject.transform.position = Utils.ChangeX(Camera.main.gameObject.transform.position, timeLine.transform.position.x);
			}
			if (Input.GetKeyDown(KeyCode.Space))
			{
				Object.Instantiate(marker, new Vector3(playX, 0f, 0f), Quaternion.identity);
			}
		}
		else
		{
			playButtonImage.sprite = playSprite;
		}
	}

	public void PlayButton()
	{
		if (playing)
		{
			StopSong();
		}
		else
		{
			PlaySong();
		}
	}

	private void PlaySong()
	{
		playing = true;
		spd = 10.4f;
		audioSource.time = 0f;
		audioSource.Stop();
		playX = 0f;
		int num = 0;
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < levelData.Length; i++)
		{
			for (int j = 0; j < levelData[i].Length; j++)
			{
				List<GameObject> list2 = levelData[i][j];
				for (int k = 0; k < list2.Count; k++)
				{
					GameObject gameObject = list2[k];
					FlatItem component = gameObject.GetComponent<FlatItem>();
					if ((float)component.x < Camera.main.gameObject.GetComponent<FlatCamera>().leftSide + 3f && (component.index == 27 || component.index == 28 || component.index == 29))
					{
						list.Add(gameObject);
					}
				}
			}
		}
		float num2 = (float)LevelEditor.songStartTime / 1000f;
		while (playX < Camera.main.gameObject.GetComponent<FlatCamera>().leftSide)
		{
			float num3 = 0.06f;
			num2 += num3;
			playX += num3 * spd;
			num = Mathf.FloorToInt(playX);
			for (int l = 0; l < list.Count; l++)
			{
				FlatItem component2 = list[l].GetComponent<FlatItem>();
				if (num == component2.x)
				{
					switch (component2.index)
					{
					case 27:
						spd = 10.4f;
						break;
					case 28:
						spd = 12.9f;
						break;
					case 29:
						spd = 15.6f;
						break;
					default:
						list.RemoveAt(l);
						l--;
						break;
					}
				}
			}
		}
		if (num2 < audioSource.clip.length)
		{
			audioSource.time = num2;
			audioSource.Play();
		}
		else
		{
			playing = false;
		}
	}

	private void StopSong()
	{
		playing = false;
		audioSource.Stop();
	}

	public void RemoveMarkers()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Marker");
		for (int i = 0; i < array.Length; i++)
		{
			Object.Destroy(array[i]);
		}
	}
}
