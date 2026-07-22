using UnityEngine;
using System.Collections;

public class OrbScript : MonoBehaviour
{
	public float jumpHeight = 2f;

	public bool changeGrav;

	public bool reverseVelocity;

	public bool slam;

	public bool activated;

	public float cooldown;

	public GameObject ring1;

	public GameObject ring2;

	public GameObject onHit;

	public ParticleSystem myParticles;

	private void Update()
	{
		ring1.transform.Rotate(new Vector3(11f, 12f, 7f) * Time.deltaTime * 25f);
		ring2.transform.Rotate(new Vector3(6f, 4f, 9f) * Time.deltaTime * 25f);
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
		bool flag = false;
		flag = component.jumpInput && component.canHitOrb;
		if (component is PlayerScriptEditor)
		{
			flag = flag || ((PlayerScriptEditor)component).jumpInputWasPressed;
		}
		if (!flag)
		{
			return;
		}
		activated = true;
		cooldown = 0.5f;
		onHit.SetActive(value: true);
		myParticles.Play();
		component.canHitOrb = false;
		component.canHedron = false;
		StartCoroutine(component.EnableTrailDelay());
		if (changeGrav)
		{
			component.cubeGravRotMod = !reverseVelocity ? Mathf.Sign(component.grav) : -Mathf.Sign(component.grav);
		}
		else
		{
			component.cubeGravRotMod = -Mathf.Sign(component.grav);
		}
		if (component is PlayerScriptEditor)
		{
			((PlayerScriptEditor)component).jumpInputWasPressed = false;
		}
		if (changeGrav)
		{
			if (component.GetCubeShape() == 3)
			{
				component.gravDirection = (component.gravDirection + 2) % 4;
			}
			else
			{
				component.grav *= -1f;
			}
		}
		if (reverseVelocity)
		{
			if (component is PlayerScriptEditor)
			{
				float num = component.velocityForHeight(jumpHeight);
				if (component.GetCubeShape() == 3)
				{
					switch (component.gravDirection)
					{
					case 0:
						component.vsp = 0f - num;
						break;
					case 1:
						component.zsp = num;
						break;
					case 2:
						component.vsp = num;
						break;
					case 3:
						component.zsp = 0f - num;
						break;
					}
				}
				else
				{
					component.vsp = 0f - num;
				}
			}
			else
			{
				component.vsp *= -1f;
			}
		}
		else if (component is PlayerScriptEditor)
		{
			float num2 = component.velocityForHeight(jumpHeight);
			if (component.GetCubeShape() == 3)
			{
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
			}
			else
			{
				component.vsp = num2;
			}
		}
		else
		{
			component.vsp = component.velocityForHeight(jumpHeight);
		}
		if (!slam)
		{
			return;
		}
		if (component is PlayerScriptEditor)
		{
			float num3 = -16f * (0f - Mathf.Sign(component.grav));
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
		else
		{
			component.vsp = -16f * (0f - Mathf.Sign(component.grav));
		}
	}
}
