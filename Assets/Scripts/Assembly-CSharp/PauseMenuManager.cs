using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuManager : MonoBehaviour
{
	public static bool inPracticeMode;

	public string mainLevelName = "";

	public bool editPausedBtnTextLevel;

	public static bool paused;

	public static bool pathOn;

	public TextMeshProUGUI practiceButtonText;

	public Image practiceButtonImage;

	public Sprite[] pracBtnSprites;

	public TextMeshProUGUI pausedButtonText;

	public Toggle pathToggle;

	public Slider volumeSlider;

	public GameObject pathViewer;

	public GameObject uiObject;

	public GameObject blackoutSquare;

	public GameObject eternalMusicObject;

	public GameObject androidOnly;

	private PathFollower pathFollower;

	public static bool enablePercentage;

	public static bool enableProgressBar;

	public static bool accuratePercentage;

	public GameObject percentageObj;

	public Toggle enablePercentToggle;

	public GameObject progressBarObj;

	public Toggle enableProgressBarToggle;

	public Toggle accuratePercentageToggle;

	public static bool dontJumpOnPause;

	private void Start()
	{
		pathFollower = Object.FindObjectOfType<PathFollower>();
		paused = false;
		dontJumpOnPause = false;
		if (!inPracticeMode) MegahackManager.cheatsWasEnabled = false;
		pathViewer = GameObject.FindGameObjectWithTag("PathViewer");
		pathViewer.SetActive(value: false);
		volumeSlider.value = AudioListener.volume;
		pathToggle.isOn = pathOn;
		accuratePercentageToggle.isOn = accuratePercentage;
		enablePercentToggle.isOn = enablePercentage;
		enableProgressBarToggle.isOn = enableProgressBar;
		if (Application.platform != RuntimePlatform.Android)
		{
			androidOnly.SetActive(value: false);
		}
	}

	private void Update()
	{
		Time.fixedDeltaTime = MegahackManager.tpsBypEnabled ? 1f / MegahackManager.tpsBypass : 1f / 240f;
		percentageObj.GetComponent<RectTransform>().anchorMin = new Vector2(enableProgressBar ? 0.75f : 0.5f, 1f);
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (paused && !MegahackManager.panelOpen)
			{
				QuitToMenu();
			}
			else if (!paused)
			{
				Pause();
			}
		}
		else if (Input.GetKeyDown(KeyCode.Space))
		{
			if (!MegahackManager.panelOpen)
			{
				Resume();
			}
		}
		if (Input.GetKeyUp(KeyCode.Space) && !MegahackManager.panelOpen)
		{
			dontJumpOnPause = false;
		}
		percentageObj.SetActive(enablePercentage);
		progressBarObj.SetActive(enableProgressBar);
		if (inPracticeMode && Input.GetKeyDown(KeyCode.X) && pathFollower.ready)
		{
			DeleteCheckpoint();
		}
		if (paused)
		{
			if (inPracticeMode)
			{
				//practiceButtonText.text = "End Practice";
				practiceButtonImage.sprite = pracBtnSprites[1];
			}
			else
			{
				//practiceButtonText.text = "Practice Mode";
				practiceButtonImage.sprite = pracBtnSprites[0];
			}

			if (editPausedBtnTextLevel)
			{
				pausedButtonText.text = mainLevelName;
			}
			else
			{
				pausedButtonText.text = "Paused";
			}
		}
		pathViewer.SetActive(pathToggle.isOn);
		pathOn = pathToggle.isOn;
		accuratePercentage = accuratePercentageToggle.isOn;
		enablePercentage = enablePercentToggle.isOn;
		enableProgressBar = enableProgressBarToggle.isOn;
		AudioListener.volume = volumeSlider.value;
		if (!blackoutSquare.activeSelf)
		{
			return;
		}
		blackoutSquare.GetComponent<Image>().color = new Color(0f, 0f, 0f, blackoutSquare.GetComponent<Image>().color.a + Time.unscaledDeltaTime);
		if (!(blackoutSquare.GetComponent<Image>().color.a >= 1f))
		{
			return;
		}
		Time.timeScale = MegahackManager.speedHackEnabled ? MegahackManager.speedhack : 1f;
		DestroyAllCheckpoints();
		if (SceneManager.GetActiveScene().name == "Playtester")
		{
			if (!inPracticeMode)
			{
				SceneManager.LoadScene("Submission");
			}
			else
			{
				SceneManager.LoadScene("HUB");
			}
		}
		else if (SceneManager.GetActiveScene().name == "Online Levels Player")
		{
			SceneManager.LoadScene("Online Levels Hub");
		}
		else
		{
			SceneManager.LoadScene("Menu");
		}
		inPracticeMode = false;
	}

	public void Pause()
	{
		paused = true;
		Time.timeScale = 0f;
		uiObject.SetActive(value: true);
		dontJumpOnPause = true;
		PauseAllMusic();
	}

	public void Resume(bool resumeMusic = true)
	{
		paused = false;
		Time.timeScale = MegahackManager.speedHackEnabled ? MegahackManager.speedhack : 1f;
		uiObject.SetActive(value: false);
		StartCoroutine(FixResumeInput());
		if (resumeMusic)
		{
			ResumeAllMusic();
		}
	}

	public void ResumeButton(bool resumeMusic = true)
	{
		paused = false;
		Time.timeScale = MegahackManager.speedHackEnabled ? MegahackManager.speedhack : 1f;
		uiObject.SetActive(value: false);
		if (resumeMusic)
		{
			ResumeAllMusic();
		}
	}

	public void PauseAllMusic()
	{
		AudioSource[] array = Object.FindObjectsOfType<AudioSource>();
		if (array == null)
		{
			return;
		}
		foreach (AudioSource audioSource in array)
		{
			if ((bool)audioSource)
			{
				audioSource.Pause();
			}
		}
	}

	public void StopAllMusic()
	{
		AudioSource[] array = Object.FindObjectsOfType<AudioSource>();
		if (array == null)
		{
			return;
		}
		foreach (AudioSource audioSource in array)
		{
			if ((bool)audioSource)
			{
				audioSource.Stop();
			}
		}
	}

	public void ResumeAllMusic()
	{
		AudioSource[] array = Object.FindObjectsOfType<AudioSource>();
		if (array == null)
		{
			return;
		}
		foreach (AudioSource audioSource in array)
		{
			if ((bool)audioSource)
			{
				audioSource.UnPause();
			}
		}
	}

	public void QuitToMenu()
	{
		DestroyAllCheckpoints();
		uiObject.SetActive(value: true);
		PauseAllMusic();
		dontJumpOnPause = false;
		blackoutSquare.SetActive(value: true);
	}

	public void Restart()
	{
		Time.timeScale = MegahackManager.speedHackEnabled ? MegahackManager.speedhack : 1f;
		SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		ResumeAllMusic();
	}

	public void QuitToHub()
	{
		DestroyAllCheckpoints();
		inPracticeMode = false;
		Time.timeScale = MegahackManager.speedHackEnabled ? MegahackManager.speedhack : 1f;
		SceneManager.LoadScene("HUB");
	}

	public void PracticeButton()
	{
		if (inPracticeMode)
		{
			StopPractice();
		}
		else
		{
			StartPractice();
		}
	}

	private void StartPractice()
	{
		inPracticeMode = true;
		DestroyAllCheckpoints();
		Resume(resumeMusic: false);
		StopAllMusic();
		if (!GameObject.FindGameObjectWithTag("EternalMusic"))
		{
			Object.Instantiate(eternalMusicObject).GetComponent<EternalMusic>().PlayMusic();
		}
	}

	private void StopPractice()
	{
		inPracticeMode = false;
		DestroyAllCheckpoints();
		Resume(resumeMusic: false);
		uiObject.SetActive(value: true);
		SceneManager.LoadScene(SceneManager.GetActiveScene().name);
	}

	public void DeleteCheckpoint()
	{
		if (paused) return;
		
		GameObject recentCheckpoint = GetRecentCheckpoint();
		if (recentCheckpoint != null)
		{
			Object.Destroy(recentCheckpoint);
		}
	}

	public static GameObject GetRecentCheckpoint()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Checkpoint");
		if (array != null && array.Length != 0)
		{
			return array[^1];
		}
		return null;
	}

	public static void DestroyAllCheckpoints()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Checkpoint");
		for (int i = 0; i < array.Length; i++)
		{
			Object.Destroy(array[i]);
		}
	}

	public void PauseButton()
	{
		if (paused)
		{
			Resume();
		}
		else if (!paused)
		{
			Pause();
		}
	}

	IEnumerator FixResumeInput()
	{
		while (Input.GetKey(KeyCode.Space))
		{
			yield return null;
		}

		dontJumpOnPause = false;
	}
}
