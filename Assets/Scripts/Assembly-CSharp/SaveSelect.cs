using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveSelect : MonoBehaviour
{
	public TextMeshProUGUI[] fileTexts;

	private void Start()
	{
		UpdateButtons();
	}

	public void UpdateButtons()
	{
		for (int i = 0; i < fileTexts.Length; i++)
		{
			if (FileExists((i + 1).ToString()))
			{
				fileTexts[i].text = LoadFile((i + 1).ToString()).name;
			}
			else
			{
				fileTexts[i].text = "New File";
			}
		}
	}

	public void FileButton(string number)
	{
		LevelEditor.currentSave = number;
		if (FileExists(number))
		{
			LevelEditor.LoadLevel(number);
			SceneManager.LoadScene("HUB");
		}
		else
		{
			LevelEditor.SaveLevel();
			SceneManager.LoadScene("Level Settings");
		}
	}

	public bool FileExists(string number)
	{
		return File.Exists(GetPath(number));
	}

	public static string GetPath(string number)
	{
		return Application.persistentDataPath + "/save" + number + ".dat";
	}

	public static void SaveFile(Level level, string number)
	{
		string path = GetPath(number);
		FileStream fileStream = ((!File.Exists(path)) ? File.Create(path) : File.OpenWrite(path));
		new BinaryFormatter().Serialize(fileStream, level);
		fileStream.Close();
	}

	public static Level LoadFile(string number)
	{
		string path = GetPath(number);
		if (File.Exists(path))
		{
			FileStream fileStream = File.OpenRead(path);
			Level result = (Level)new BinaryFormatter().Deserialize(fileStream);
			fileStream.Close();
			return result;
		}
		Debug.LogError("File not found");
		return null;
	}

	public static void DeleteFile(string number)
	{
		File.Delete(GetPath(number));
	}
}
