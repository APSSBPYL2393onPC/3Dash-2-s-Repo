using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CameraAnimatorHub : MonoBehaviour
{
	public GameObject FIRSTTIME;

	public GameObject SECONDTIME;

	private bool firstTime = true;

	public TextMeshProUGUI timeValue;

	public TextMeshProUGUI keyframeValue;

	public Slider timeSlider;

	public Slider keyframeSlider;

	private void Start()
	{
		UpdateSlidersFromValues();
	}

	private void Update()
	{
		firstTime = CameraAnimator.recordedPoints == null;
		FIRSTTIME.SetActive(firstTime);
		SECONDTIME.SetActive(!firstTime);
		UpdateValuesFromSliders();
	}

	public void QuitNoSave()
	{
		CameraAnimator.recordedPoints = null;
		SceneManager.LoadScene("HUB");
	}

	public void QuitSave()
	{
		LevelEditor.cameraData = LevelEditor.CameraDataToEditorData(CameraAnimator.recordedPoints);
		CameraAnimator.recordedPoints = null;
		SceneManager.LoadScene("HUB");
	}

	public void GoToRecord()
	{
		SceneManager.LoadScene("Camera Animator");
	}

	public void UpdateValuesFromSliders()
	{
		CameraAnimator.timeScale = timeSlider.value;
		CameraAnimator.timeStep = keyframeSlider.value;
		CameraAnimator.timeScale = CameraAnimator.timeScale * 0.9f + 0.1f;
		CameraAnimator.timeStep = CameraAnimator.timeStep * 1.8f + 0.2f;
		CameraAnimator.timeScale = Mathf.Round(CameraAnimator.timeScale * 10f) / 10f;
		CameraAnimator.timeStep = Mathf.Round(CameraAnimator.timeStep * 10f) / 10f;
		timeValue.text = "x" + CameraAnimator.timeScale;
		keyframeValue.text = CameraAnimator.timeStep + "s";
	}

	public void UpdateSlidersFromValues()
	{
		timeSlider.value = (CameraAnimator.timeScale - 0.1f) / 0.9f;
		keyframeSlider.value = (CameraAnimator.timeStep - 0.2f) / 1.8f;
	}
}
