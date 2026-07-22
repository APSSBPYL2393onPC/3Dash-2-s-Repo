using UnityEngine;
using UnityEngine.SceneManagement;

public class ColorChangerEditor : MonoBehaviour
{
	public Color myColor = Color.black;

	public float myDistance = 10000f;

	public float myY;

	private LevelManagerEditor levelManager;

	public GameObject gfx;

	public SpriteRenderer spriteRenderer;

	private void Start()
	{
		levelManager = Object.FindObjectOfType<LevelManagerEditor>();
		gfx.SetActive(SceneManager.GetActiveScene().name == "2D Editor");
	}

	private void Update()
	{
		if (PathFollower.distanceTravelled > myDistance)
		{
			levelManager.levelColor = myColor;
			Object.Destroy(base.gameObject);
		}
		if (gfx.activeSelf)
		{
			if (base.gameObject.GetComponent<FlatItem>() != null)
			{
				myColor = GetColorAtValues(base.gameObject.GetComponent<FlatItem>().y, base.gameObject.GetComponent<FlatItem>().angle);
			}
			spriteRenderer.color = myColor;
		}
	}

	public Color GetColorAtValues(float y, float rotation)
	{
		return Color.HSVToRGB(rotation / 360f % 1f, 0.7f, Mathf.Min(1f, (y + 10f) / 10f));
	}
}
