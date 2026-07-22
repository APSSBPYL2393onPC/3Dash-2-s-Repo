using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuButtonScript : MonoBehaviour
{
	public RectTransform panner;

	public Vector3 pannerTransformGoal;

	public float movementDistance = 3000f;

	public GameObject blackoutSquare;

	public GameObject loadingScreen;

	public Slider loadingSlider;

	public TextMeshProUGUI loadingText;

	private string target = "Default";

	public AudioClip menuButtonSfx;

	public AudioClip levelSelectSfx;

	public Material floorMat;

	public Material skyboxMat;

	public Color menuColor;

	public float hueSpeed = 0.125f;

	float hueMenu = 0.6f;

	public static int targetLevelsSlot;

	public GameObject[] levelSlots;

	public TextMeshProUGUI levelSlotIndex;

	private void Start()
	{
		Time.timeScale = MegahackManager.speedHackEnabled ? MegahackManager.speedhack : 1f;
		Time.fixedDeltaTime = MegahackManager.tpsBypEnabled ? 1f / MegahackManager.tpsBypass : 1f / 240f;
		levelSlotIndex.text = "Slot (" +(targetLevelsSlot + 1) + "/2" + ")";
		levelSlots[0].SetActive(targetLevelsSlot == 0);
		levelSlots[1].SetActive(targetLevelsSlot == 1);
		pannerTransformGoal = panner.anchoredPosition;
		if (Application.platform == RuntimePlatform.Android)
		{
			RenderSettings.fog = false;
			Application.targetFrameRate = 60;
		}
	}

	private void Update()
	{
		Time.timeScale = MegahackManager.speedHackEnabled ? MegahackManager.speedhack : 1f;
		Time.fixedDeltaTime = MegahackManager.tpsBypEnabled ? 1f / MegahackManager.tpsBypass : 1f / 240f;
		
		hueMenu += Time.deltaTime * hueSpeed;

		menuColor = Color.HSVToRGB(hueMenu % 1f, 0.826f, 0.9f);

		floorMat.SetColor("_Color", menuColor);
		skyboxMat.SetColor("_Tint", menuColor);

		if ((bool)GameObject.FindGameObjectWithTag("EternalMusic"))
		{
			Object.Destroy(GameObject.FindGameObjectWithTag("EternalMusic"));
		}
		if ((bool)GameObject.FindGameObjectWithTag("Checkpoint"))
		{
			Object.Destroy(GameObject.FindGameObjectWithTag("Checkpoint"));
		}
		if (blackoutSquare.activeSelf)
		{
			blackoutSquare.GetComponent<Image>().color = new Color(0f, 0f, 0f, blackoutSquare.GetComponent<Image>().color.a + Time.unscaledDeltaTime);
			if (blackoutSquare.GetComponent<Image>().color.a >= 1f)
			{
				StartCoroutine(LoadSceneAsync(target));
			}
		}
	}

	private void FixedUpdate()
	{
		panner.anchoredPosition = Vector3.Lerp(panner.anchoredPosition, pannerTransformGoal, 0.1f);
	}

	public void Play()
	{
		pannerTransformGoal = Utils.ChangeX(pannerTransformGoal, 0f - movementDistance);
		SoundButton();
	}

	public void About()
	{
		pannerTransformGoal = Utils.ChangeX(pannerTransformGoal, movementDistance);
		SoundButton();
	}

	public void Quit()
	{
		MegahackManager.SaveHack();
		Application.Quit();
	}

	public void GoBack()
	{
		pannerTransformGoal = new Vector3(0f, 0f, 0f);
		SoundButton();
	}

	public void GoLeft()
	{
		pannerTransformGoal -= new Vector3(-3000f, 0f, 0f);
		SoundButton();
	}

	public void GoRight()
	{
		pannerTransformGoal -= new Vector3(3000f, 0f, 0f);
		SoundButton();
	}

	public void GoToScene(string SceneName)
	{
		SoundLevelEntry();
		blackoutSquare.SetActive(value: true);
		target = SceneName;
	}

	IEnumerator LoadSceneAsync(string sceneName)
	{
		AsyncOperation asyncene = SceneManager.LoadSceneAsync(sceneName);

		loadingScreen.SetActive(true);

		while (!asyncene.isDone)
		{
			loadingSlider.value = asyncene.progress;
			loadingText.text = $"Loading... ({Mathf.Floor(asyncene.progress * 100f)}%)";
			yield return null;
		}
	}

	public void SlotLevelsChange(int range)
	{
		targetLevelsSlot += range;
		FixIfOverlappedSlots();
		levelSlots[0].SetActive(targetLevelsSlot == 0);
		levelSlots[1].SetActive(targetLevelsSlot == 1);
		levelSlotIndex.text = "Slot (" +(targetLevelsSlot + 1) + "/2" + ")";
	}

	void FixIfOverlappedSlots(int max = 1)
	{
		targetLevelsSlot = Mathf.Clamp(targetLevelsSlot, 0, max);
	}

	public void GoToSceneDirect(string sceneName)
	{
		SceneManager.LoadScene(sceneName);
	}

	private void SoundButton()
	{
		base.gameObject.GetComponent<AudioSource>().PlayOneShot(menuButtonSfx);
	}

	private void SoundLevelEntry()
	{
		base.gameObject.GetComponent<AudioSource>().PlayOneShot(levelSelectSfx);
		GameObject.FindGameObjectWithTag("Music").GetComponent<AudioSource>().enabled = false;
	}
}
