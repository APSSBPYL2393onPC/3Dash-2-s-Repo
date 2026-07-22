using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEditor : MonoBehaviour
{
	public static int currentID = -1;

	public static string currentSave = "-1";

	public static string levelName = "Default Name";

	public static string levelAuthor = "Default Author";

	public static int difficulty = 0;

	public static int songId = 0;

	public static int songStartTime = 0;

	public static int floorId = 0;

	public static int backgroundId = 0;

	public static Color startingColor = Color.HSVToRGB(0.6f, 0.7f, 0.9f);

	public static int[,] levelData = new int[0, 0];

	public static int[,] pathData = new int[0, 0];

	public static int[,] cameraData = new int[0, 0];

	public GameObject[] items;

	public string[] itemNames;

	public Sprite[] difficultySprites;

	public AudioClip[] songs;

	public Material[] floors;

	public Material[] backgrounds;

	public static AudioClip song;

	public Material SkyMat2;

	private void Awake()
	{
		if (currentID != -1 && SceneManager.GetActiveScene().name == "Online Levels Hub")
		{
			Object.FindObjectOfType<OnlineLevelsHub>().LoadGamePage();
		}
		if (SceneManager.GetActiveScene().name == "Save Select")
		{
			ResetMyData();
		}
		if (SceneManager.GetActiveScene().name != "Menu")
		{
			UpdateColors();
			song = songs[songId];
		}
	}

	private void Update()
	{
		if (SceneManager.GetActiveScene().name != "Menu")
		{
			UpdateMaterials();
			song = songs[songId];
		}
	}

	public static List<GameObject>[][] EditorDataToFlatData(int[,] inData)
	{
		List<GameObject>[][] array = new List<GameObject>[9][];
		LevelEditor levelEditor = Object.FindObjectOfType<LevelEditor>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new List<GameObject>[2000];
			for (int j = 0; j < array[i].Length; j++)
			{
				array[i][j] = new List<GameObject>();
			}
		}
		for (int k = 0; k < inData.GetLength(0); k++)
		{
			int num = inData[k, 0];
			int num2 = inData[k, 1];
			int num3 = inData[k, 2];
			int num4 = inData[k, 3];
			int num5 = inData[k, 4];
			GameObject gameObject = Object.Instantiate(levelEditor.items[num], new Vector3(num2, num3, 0f), Quaternion.identity);
			gameObject.transform.forward = Vector3.right;
			gameObject.transform.Rotate(new Vector3(-num5, 0f, 0f));
			array[num4 + 4][num2].Add(gameObject);
			gameObject.AddComponent<FlatItem>();
			gameObject.GetComponent<FlatItem>().index = num;
			gameObject.GetComponent<FlatItem>().x = num2;
			gameObject.GetComponent<FlatItem>().y = num3;
			gameObject.GetComponent<FlatItem>().z = num4;
			gameObject.GetComponent<FlatItem>().angle = num5;
		}
		return array;
	}

	public static int[,] FlatDataToEditorData(List<GameObject>[][] inData, int totalItems)
	{
		int[,] array = new int[totalItems, 5];
		int num = 0;
		for (int i = 0; i < inData[0].Length; i++)
		{
			for (int j = 0; j < inData.Length; j++)
			{
				List<GameObject> list = inData[j][i];
				for (int k = 0; k < list.Count; k++)
				{
					FlatItem component = list[k].GetComponent<FlatItem>();
					array[num, 0] = component.index;
					array[num, 1] = component.x;
					array[num, 2] = component.y;
					array[num, 3] = component.z;
					array[num, 4] = component.angle;
					num++;
				}
			}
		}
		return array;
	}

	public static List<GameObject> EditorDataToPathData(int[,] inData, GameObject anchor)
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < inData.GetLength(0); i++)
		{
			float x = (float)inData[i, 0] / 100f;
			float y = (float)inData[i, 1] / 100f;
			float z = (float)inData[i, 2] / 100f;
			int angle = inData[i, 3];
			GameObject gameObject = Object.Instantiate(anchor, new Vector3(x, y, z), Quaternion.identity);
			gameObject.GetComponent<AnchorScript>().angle = angle;
			list.Add(gameObject);
		}
		return list;
	}

	public static int[,] PathDataToEditorData(List<GameObject> anchors)
	{
		int[,] array = new int[anchors.Count, 4];
		for (int i = 0; i < anchors.Count; i++)
		{
			GameObject gameObject = anchors[i];
			AnchorScript component = gameObject.GetComponent<AnchorScript>();
			array[i, 0] = Mathf.RoundToInt(gameObject.transform.position.x * 100f);
			array[i, 1] = Mathf.RoundToInt(gameObject.transform.position.y * 100f);
			array[i, 2] = Mathf.RoundToInt(gameObject.transform.position.z * 100f);
			array[i, 3] = component.angle;
		}
		return array;
	}

	public static int[,] CameraDataToEditorData(List<float[]> points)
	{
		int[,] array = new int[points.Count, 4];
		for (int i = 0; i < points.Count; i++)
		{
			float[] array2 = points[i];
			array[i, 0] = Mathf.RoundToInt(array2[0] * 10f);
			array[i, 1] = Mathf.RoundToInt(array2[1] * 10f);
			array[i, 2] = Mathf.RoundToInt(array2[2] * 10f);
			array[i, 3] = Mathf.RoundToInt(array2[3] * 10f);
		}
		return array;
	}

	public void GoToScene(string sceneName)
	{
		SceneManager.LoadScene(sceneName);
	}

	public void UpdateMaterials()
	{
		RenderSettings.skybox = backgrounds[backgroundId];
		GameObject gameObject = GameObject.FindGameObjectWithTag("Ground");
		if (gameObject != null)
		{
			gameObject.GetComponent<Renderer>().material = floors[floorId];
		}
	}

	public void UpdateColors()
	{
		UpdateMaterials();
		GameObject.FindGameObjectWithTag("Ground");
		Material obj = floors[floorId];
		Color.RGBToHSV(startingColor, out var H, out var S, out var V);
		Color color = Color.HSVToRGB(H, S, V);
		if (backgroundId != 2)
		{
			SetSkyboxColor(color);
		}
		obj.color = color;
		if (SkyMat2 != null)
		{
			Color.RGBToHSV(color, out H, out S, out V);
			SetStarsColor(Color.HSVToRGB(H, S, V * 0.4f));
		}
	}

	private void SetSkyboxColor(Color color)
	{
		RenderSettings.skybox.SetColor("_Tint", color);
	}

	private Color GetSkyboxColor()
	{
		return RenderSettings.skybox.GetColor("_Tint");
	}

	private void SetStarsColor(Color color)
	{
		SkyMat2.SetColor("_TintColor", color);
	}

	private Color GetStarsColor()
	{
		return SkyMat2.GetColor("_TintColor");
	}

	public static void SaveLevel()
	{
		SaveSelect.SaveFile(ExportToLevelObject(), currentSave);
	}

	public static void LoadLevel(string number)
	{
		ImportFromLevelObject(SaveSelect.LoadFile(number));
	}

	public static void DeleteLevel()
	{
		SaveSelect.DeleteFile(currentSave);
		SceneManager.LoadScene("Menu");
	}

	public void ResetMyData()
	{
		currentID = -1;
		levelName = "Default Name";
		levelAuthor = "Default Author";
		difficulty = 0;
		songId = 0;
		songStartTime = 0;
		floorId = 0;
		backgroundId = 0;
		startingColor = Color.HSVToRGB(0.6f, 0.7f, 0.9f);
		levelData = new int[0, 0];
		pathData = new int[0, 0];
		cameraData = new int[0, 0];
	}

	public string LevelToJSON(Level level)
	{
		LevelData levelData = new LevelData
		{
			songId = level.songId,
			songStartTime = level.songStartTime,
			floorId = level.floorId,
			backgroundId = level.backgroundId,
			startingColor = level.startingColor,
			levelData = level.levelData,
			pathData = level.pathData,
			cameraData = level.cameraData
		};
		return JsonUtility.ToJson(new LevelMessage
		{
			name = level.name,
			author = level.author,
			difficulty = level.difficulty,
			data = JsonUtility.ToJson(levelData)
		});
	}

	public Level JSONToLevel(string json)
	{
		LevelMessage levelMessage = JsonUtility.FromJson<LevelMessage>(json);
		LevelData levelData = JsonUtility.FromJson<LevelData>(levelMessage.data);
		return new Level
		{
			name = levelMessage.name,
			author = levelMessage.author,
			difficulty = levelMessage.difficulty,
			songId = levelData.songId,
			songStartTime = levelData.songStartTime,
			floorId = levelData.floorId,
			backgroundId = levelData.backgroundId,
			startingColor = levelData.startingColor,
			levelData = levelData.levelData,
			pathData = levelData.pathData,
			cameraData = levelData.cameraData
		};
	}

	public static void ImportFromLevelObject(Level level)
	{
		levelName = level.name;
		levelAuthor = level.author;
		difficulty = level.difficulty;
		songId = level.songId;
		songStartTime = level.songStartTime;
		floorId = level.floorId;
		backgroundId = level.backgroundId;
		startingColor = ArrayToColor(level.startingColor);
		levelData = ArrayToGrid(level.levelData, 5);
		pathData = ArrayToGrid(level.pathData, 4);
		cameraData = ArrayToGrid(level.cameraData, 4);
	}

	public static Level ExportToLevelObject()
	{
		return new Level
		{
			name = levelName,
			author = levelAuthor,
			difficulty = difficulty,
			songId = songId,
			songStartTime = songStartTime,
			floorId = floorId,
			backgroundId = backgroundId,
			startingColor = ColorToArray(startingColor),
			levelData = GridToArray(levelData),
			pathData = GridToArray(pathData),
			cameraData = GridToArray(cameraData)
		};
	}

	private static int[] GridToArray(int[,] array)
	{
		int length = array.GetLength(0);
		int length2 = array.GetLength(1);
		int[] array2 = new int[length * length2];
		int num = 0;
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length2; j++)
			{
				array2[num] = array[i, j];
				num++;
			}
		}
		return array2;
	}

	private static int[,] ArrayToGrid(int[] array, int arraySize)
	{
		int num = array.Length / arraySize;
		int[,] array2 = new int[num, arraySize];
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < arraySize; j++)
			{
				array2[i, j] = array[num2];
				num2++;
			}
		}
		return array2;
	}

	private static int[] ColorToArray(Color color)
	{
		return new int[3]
		{
			Mathf.RoundToInt(color.r * 100f),
			Mathf.RoundToInt(color.g * 100f),
			Mathf.RoundToInt(color.b * 100f)
		};
	}

	private static Color ArrayToColor(int[] array)
	{
		return new Color((float)array[0] / 100f, (float)array[1] / 100f, (float)array[2] / 100f);
	}
}
