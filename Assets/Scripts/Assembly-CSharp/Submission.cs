using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class Submission : MonoBehaviour
{
	public GameObject beforeClick;

	public GameObject afterClick;

	public TextMeshProUGUI outputText;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI authorText;

	public Image difficultyImage;

	private bool activated;

	private LevelEditor editor;

	private string set_url = "http://delugedrip.com:30924/3Dash/upload";

	public string current_output = "";

	public int current_index = -1;

	private IEnumerator coroutine;

	private void Start()
	{
		editor = Object.FindObjectOfType<LevelEditor>();
		nameText.text = LevelEditor.levelName;
		authorText.text = LevelEditor.levelAuthor;
		difficultyImage.sprite = editor.difficultySprites[LevelEditor.difficulty];
	}

	private void Update()
	{
		beforeClick.SetActive(!activated);
		afterClick.SetActive(activated);
	}

	public void PublishButton()
	{
		if (!activated)
		{
			activated = true;
			Level level = LevelEditor.ExportToLevelObject();
			string json = editor.LevelToJSON(level);
			coroutine = SetRequest(set_url, json);
			StartCoroutine(coroutine);
		}
	}

	private void ManageOutput(string outputText, int responseCode)
	{
		Debug.Log("Output: " + outputText);
		Debug.Log("Response Code: " + responseCode);
		SetOutText("An Unknown Error Occurred.\nResponse Code: " + responseCode);
		switch (responseCode)
		{
		case 400:
			SetOutText(outputText);
			break;
		case 500:
			SetOutText("Server Error...");
			break;
		case 200:
			SetOutText("Level Uploaded with ID " + outputText + "\n(Write this down!)");
			break;
		}
	}

	private void SetOutText(string text)
	{
		outputText.text = text;
	}

	private IEnumerator SetRequest(string uri, string json, bool shouldRetry = true)
	{
		using UnityWebRequest req = WebRequest.Post(uri, json);
		WebRequest.Authenticate(req);
		WebRequest.ApplyVersion(req);
		req.SetRequestHeader("Content-Type", "application/json");
		yield return req.SendWebRequest();
		int responseCode;
		if (req.result == UnityWebRequest.Result.ConnectionError || req.result == UnityWebRequest.Result.DataProcessingError)
		{
			responseCode = 0;
		}
		else if (req.result == UnityWebRequest.Result.ProtocolError)
		{
			if (shouldRetry && req.downloadHandler.text == "Error: invalid token")
			{
				yield return StartCoroutine(WebRequest.AuthenticationRoutine());
				yield return StartCoroutine(SetRequest(uri, json, shouldRetry: false));
				yield break;
			}
			responseCode = (int)req.responseCode;
		}
		else
		{
			Debug.Log("No Unity Errors");
			responseCode = (int)req.responseCode;
		}
		ManageOutput(req.downloadHandler.text, responseCode);
	}
}
