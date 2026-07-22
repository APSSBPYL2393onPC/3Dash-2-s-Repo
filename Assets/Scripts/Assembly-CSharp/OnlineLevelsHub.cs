using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OnlineLevelsHub : MonoBehaviour
{
	public TMP_InputField idInput;

	public RectTransform recentContent;

	public GameObject levelButton;

	public GameObject beforeClick;

	public GameObject afterClick;

	public GameObject gamePage;

	public TextMeshProUGUI outputText;

	public bool activated;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI authorText;

	public Image difficultyImage;

	public LevelEditor editor;

	private string get_url = "http://delugedrip.com:30924/3Dash/download";

	private string get_recent_url = "http://delugedrip.com:30924/3Dash/recent";

	public string current_output = "";

	public int current_index = -1;

	private IEnumerator coroutine;

	public void Awake()
	{
		LoadRecentLevels();
	}

	private void Update()
	{
		beforeClick.SetActive(!activated);
		afterClick.SetActive(activated);
	}

	public void AddButton(RectTransform rectTransform, int id, string levelName, string author, int difficulty)
	{
		if (id != -1)
		{
			_ = rectTransform.childCount;
			LevelButtonScript component = Object.Instantiate(levelButton, rectTransform).GetComponent<LevelButtonScript>();
			component.id = id;
			component.levelName = levelName;
			component.author = author;
			component.difficulty = difficulty;
		}
	}

	public void BackArrowOnline()
	{
		if (activated)
		{
			editor.ResetMyData();
			activated = false;
			gamePage.SetActive(value: false);
		}
		else
		{
			SceneManager.LoadScene("Menu");
		}
	}

	private void SetOutText(string text)
	{
		outputText.text = text;
	}

	public void LoadLevel(int id)
	{
		if (!activated)
		{
			activated = true;
			SetOutText("Loading Level...");
			LevelEditor.currentID = id;
			coroutine = GetRequest(get_url, id);
			StartCoroutine(coroutine);
		}
	}

	public void GoButtonPressed()
	{
		LoadLevel(int.Parse(idInput.text));
	}

	private void LoadRecentLevels()
	{
		coroutine = GetRecentRequest(get_recent_url);
		StartCoroutine(coroutine);
	}

	private void LoadLevelRequestFinished(string responseText, int responseCode)
	{
		switch (responseCode)
		{
		case 200:
			SetOutText("");
			try
			{
				LevelEditor.ImportFromLevelObject(editor.JSONToLevel(responseText));
				LoadGamePage();
				break;
			}
			catch
			{
				SetOutText("The level you selected\nhas invalid data.");
				break;
			}
		case 500:
			SetOutText("Server error...");
			break;
		case 400:
			SetOutText(responseText);
			break;
		default:
			SetOutText("An unknown error occurred...");
			break;
		}
	}

	public void LoadGamePage()
	{
		activated = true;
		SetOutText("");
		gamePage.SetActive(value: true);
		nameText.text = LevelEditor.levelName;
		authorText.text = LevelEditor.levelAuthor;
		difficultyImage.sprite = editor.difficultySprites[LevelEditor.difficulty];
		editor.UpdateColors();
	}

	public void GoToPlayScene()
	{
		SceneManager.LoadScene("Online Levels Player");
	}

	private void PopulateRecentLevels(string data)
	{
		Debug.Log(data);
		string[] array = data.Split("\n");
		for (int i = 0; i < array.Length; i += 4)
		{
			int id = int.Parse(array[i]);
			string levelName = array[i + 1];
			string author = array[i + 2];
			int difficulty = int.Parse(array[i + 3]);
			AddButton(recentContent, id, levelName, author, difficulty);
		}
	}

	private IEnumerator GetRequest(string uri, int id, bool shouldRetry = true)
	{
		using UnityWebRequest req = UnityWebRequest.Get(uri + "/" + id);
		WebRequest.Authenticate(req);
		WebRequest.ApplyVersion(req);
		yield return req.SendWebRequest();
		if (req.result == UnityWebRequest.Result.ProtocolError && shouldRetry && req.downloadHandler.text == "Error: invalid token")
		{
			yield return StartCoroutine(WebRequest.AuthenticationRoutine());
			yield return StartCoroutine(GetRequest(uri, id, shouldRetry: false));
			yield break;
		}
		current_output = req.downloadHandler.text;
		if (req.result == UnityWebRequest.Result.ConnectionError)
		{
			SetOutText("Connection failed");
		}
		else if (req.result == UnityWebRequest.Result.DataProcessingError)
		{
			SetOutText("An error occurred...");
		}
		else
		{
			LoadLevelRequestFinished(current_output, (int)req.responseCode);
		}
	}

	private IEnumerator GetRecentRequest(string uri, bool shouldRetry = true)
	{
		using UnityWebRequest req = UnityWebRequest.Get(uri);
		WebRequest.Authenticate(req);
		WebRequest.ApplyVersion(req);
		yield return req.SendWebRequest();
		if (req.result == UnityWebRequest.Result.ProtocolError && shouldRetry && req.downloadHandler.text == "Error: invalid token")
		{
			yield return StartCoroutine(WebRequest.AuthenticationRoutine());
			yield return StartCoroutine(GetRecentRequest(uri, shouldRetry: false));
			yield break;
		}
		current_output = req.downloadHandler.text;
		if (req.responseCode == 200)
		{
			PopulateRecentLevels(current_output);
		}
	}
}
