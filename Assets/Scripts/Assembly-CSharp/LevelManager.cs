using TMPro;
using UnityEngine.UI;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
	public Color levelColor;

	public Material groundMat;

	public Material SkyMat2;

	public float valueMultiplier = 1f;

	public int lastObjectElementIndex = 1;

	public float getLastObjPosX = 8f;

	public WorldGenerator worldGen;

	public double progressPercentage;

	public TextMeshProUGUI percentageText;

	public Slider progressBarSlider;

	private void Awake()
	{
		SetSkyboxColor(levelColor);
		groundMat.color = levelColor;
	}

	private void Update()
	{
		percentageText.text = progressPercentage.ToString("F" + (!PauseMenuManager.accuratePercentage ? 0 : 2)) + "%";
	}

	private void FixedUpdate()
	{
		progressPercentage = (double)Mathf.InverseLerp(0f, getLastObjPosX, PathFollower.distanceTravelled) * 100d;
		progressBarSlider.value = Mathf.InverseLerp(0f, getLastObjPosX, PathFollower.distanceTravelled);

		Color.RGBToHSV(levelColor, out var H, out var S, out var V);
		Color color = Color.HSVToRGB(H, S, V * valueMultiplier);
		if (LevelEditor.backgroundId != 2)
		{
			SetSkyboxColor(Color.Lerp(GetSkyboxColor(), color, 0.05f));
		}
		groundMat.color = Color.Lerp(groundMat.color, color, 0.05f);
		if (SkyMat2 != null)
		{
			Color.RGBToHSV(color, out H, out S, out V);
			SetStarsColor(Color.Lerp(GetStarsColor(), Color.HSVToRGB(H, S, V * 0.4f), 0.05f));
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

	public void LastIndexObjArray()
	{
		int totalRows = worldGen.myarrays.GetLength(0);
		getLastObjPosX = worldGen.myarrays[worldGen.myarrays.GetLength(0) - lastObjectElementIndex, 1]; 
	}
}
