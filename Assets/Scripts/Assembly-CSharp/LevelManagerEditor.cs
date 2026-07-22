using UnityEngine;

public class LevelManagerEditor : MonoBehaviour
{
	public Color levelColor;

	public Material groundMat;

	public Material SkyMat2;

	public float valueMultiplier = 1f;

	private void Awake()
	{
		LevelEditor levelEditor = Object.FindObjectOfType<LevelEditor>();
		groundMat = levelEditor.floors[LevelEditor.floorId];
		SetSkyboxColor(levelColor);
		groundMat.color = levelColor;
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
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
}
