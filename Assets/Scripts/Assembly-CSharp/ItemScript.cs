using UnityEngine;
using UnityEngine.SceneManagement;

public class ItemScript : MonoBehaviour
{
	public float xPos;

	private GameObject player;

	public static float deletionDistance = 50f;

	public bool dead;

	public bool startSmall = true;

	private void Start()
	{
		if (startSmall)
		{
			base.transform.localScale = new Vector3(0f, 0f, 0f);
		}
		deletionDistance = 50f;
		string text = SceneManager.GetActiveScene().name;
		if (!(text == "Shadow Siege"))
		{
			if (text == "Cosmic Growl")
			{
				deletionDistance = 70f;
			}
		}
		else
		{
			deletionDistance = 75f;
		}
	}

	private void FixedUpdate()
	{
	}

	private void Update()
	{
		if (!dead)
		{
			if (xPos > PathFollower.distanceTravelled - deletionDistance)
			{
				if ((double)base.transform.localScale.x < 0.995)
				{
					base.transform.localScale = Vector3.Lerp(base.transform.localScale, new Vector3(1f, 1f, 1f), 1f - Mathf.Pow(0.8f, Time.deltaTime * 240f));
					if ((double)base.transform.localScale.x >= 0.995)
					{
						base.transform.localScale = Vector3.one;
					}
				}
			}
			else if (!base.gameObject.CompareTag("Finish"))
			{
				dead = true;
			}
		}
		if (dead)
		{
			base.transform.localScale = Vector3.Lerp(base.transform.localScale, new Vector3(0f, 0f, 0f), 1f - Mathf.Pow(0.95f, Time.deltaTime * 240f));
			if ((double)base.transform.localScale.x < 0.01)
			{
				Object.Destroy(base.gameObject);
			}
		}
	}
}
