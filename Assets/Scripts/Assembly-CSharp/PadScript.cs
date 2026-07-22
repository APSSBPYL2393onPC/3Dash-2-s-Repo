using UnityEngine;

public class PadScript : MonoBehaviour
{
	public float jumpHeight = 2f;

	public bool gravityChange;

	public bool activated;

	public float cooldown;

	public float myAngle;

	public GameObject onHit;

	private void Start()
	{
	}

	private void Update()
	{
		if (cooldown > 0f)
		{
			cooldown -= Time.deltaTime;
			activated = true;
		}
		else
		{
			activated = false;
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (activated)
		{
			return;
		}
		GameObject gameObject = other.gameObject;
		if (!(gameObject.tag == "Player"))
		{
			return;
		}
		PlayerScript component = gameObject.GetComponent<PlayerScript>();
		activated = true;
		StartCoroutine(component.EnableTrailDelay());
		cooldown = 0.5f;
		onHit.SetActive(value: true);
		if (gravityChange)
		{
			int num = -1;
			if ((myAngle + 36000f) % 360f <= 90f || (myAngle + 36000f) % 360f > 270f)
			{
				num = 1;
			}
			if (Mathf.Sign(component.grav) != (float)num && component.GetCubeShape() != 3)
			{
				component.vsp = component.velocityForHeight(jumpHeight);
				component.grav *= -1f;
				component.cubeGravRotMod = Mathf.Sign(component.grav);
			}
			if (component.GetCubeShape() == 3)
			{
				float num2 = component.velocityForHeight(jumpHeight);
				switch (component.gravDirection)
				{
				case 0:
					component.vsp = num2;
					break;
				case 1:
					component.zsp = 0f - num2;
					break;
				case 2:
					component.vsp = 0f - num2;
					break;
				case 3:
					component.zsp = num2;
					break;
				}
				component.gravDirection = (component.gravDirection + 2) % 4;
			}
			return;
		}
		else
		{
			component.cubeGravRotMod = -Mathf.Sign(component.grav);
		}
		float num3 = component.velocityForHeight(jumpHeight);
		if (component.GetCubeShape() == 3)
		{
			switch (component.gravDirection)
			{
			case 0:
				component.vsp = num3;
				break;
			case 1:
				component.zsp = 0f - num3;
				break;
			case 2:
				component.vsp = 0f - num3;
				break;
			case 3:
				component.zsp = num3;
				break;
			}
		}
		else
		{
			component.vsp = num3;
		}
	}
}
