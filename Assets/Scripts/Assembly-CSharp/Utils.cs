using UnityEngine;
using UnityEngine.SceneManagement;

public static class Utils
{
	public static Vector3 ChangeX(Vector3 v, float x)
	{
		return new Vector3(x, v.y, v.z);
	}

	public static Vector3 ChangeY(Vector3 v, float y)
	{
		return new Vector3(v.x, y, v.z);
	}

	public static Vector3 ChangeZ(Vector3 v, float z)
	{
		return new Vector3(v.x, v.y, z);
	}

	public static void SaveGame()
	{
		PlayerPrefs.SetInt("Level", SceneManager.GetActiveScene().buildIndex);
		PlayerPrefs.Save();
		Debug.Log("Saved");
	}

	public static void LoadGame()
	{
		SceneManager.LoadScene(PlayerPrefs.GetInt("Level"));
		Debug.Log("Loaded");
	}
}
