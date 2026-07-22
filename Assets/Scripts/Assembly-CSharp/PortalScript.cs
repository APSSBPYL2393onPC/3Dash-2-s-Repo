using UnityEngine;

public class PortalScript : MonoBehaviour
{
	public enum PortalFunction
	{
		Shape = 0,
		Size = 1,
		Speed = 2,
		Gravity = 3
	}

	public PortalFunction portalFunction;

	public int shape;

	public float size = 1f;

	public float speed = 10.4f;

	public float gravitySign = 1f;

	public bool activated;

	public GameObject onHit;

	public GameObject createOnHit;

	public Material SpdPortalFxMat;

	public float myDist;

	private void Start()
	{
	}

	private void Update()
	{
		if (activated)
		{
			if (SpdPortalFxMat.color.a <= 0f)
			{
				onHit.SetActive(value: false);
			}
			if (onHit.activeSelf && SpdPortalFxMat.color.a > 0f)
			{
				SpdPortalFxMat.SetColor("_Color", new Color(1f, 1f, 1f, SpdPortalFxMat.color.a - 1f * Time.deltaTime));
			}
		}
		else
		{
			if (portalFunction != PortalFunction.Speed)
			{
				return;
			}
			GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
			if (!(gameObject != null))
			{
				return;
			}
			PathFollower component = gameObject.transform.parent.transform.parent.GetComponent<PathFollower>();
			if (myDist < PathFollower.distanceTravelled)
			{
				activated = true;
				component.speed = speed;
				SpdPortalFxMat.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
				GameObject[] array = GameObject.FindGameObjectsWithTag("WhiteFX");
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(value: false);
				}
				onHit.SetActive(value: true);
			}
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (activated)
		{
			return;
		}
		GameObject gameObject = other.gameObject;
		if (!(gameObject.tag == "Player") || portalFunction == PortalFunction.Speed)
		{
			return;
		}
		PlayerScript component = gameObject.GetComponent<PlayerScript>();
		activated = true;
		onHit.SetActive(value: true);
		if (createOnHit != null)
		{
			Object.Instantiate(createOnHit, base.transform.position, Quaternion.identity);
		}
		if (portalFunction == PortalFunction.Shape)
		{
			component.SetCubeShape(shape);
		}
		else if (portalFunction == PortalFunction.Size)
		{
			gameObject.transform.localScale = new Vector3(size, size, size);
		}
		else if (portalFunction == PortalFunction.Gravity)
		{
			if (component.GetCubeShape() == 3)
			{
				if (Mathf.Sign(gravitySign) > 0f)
				{
					if (component.gravDirection != 2)
					{
						component.gravDirection = 2;
						component.vsp *= 0.5f;
					}
				}
				else if (component.gravDirection != 0)
				{
					component.gravDirection = 0;
					component.vsp *= 0.5f;
				}
			}
			else if (Mathf.Sign(component.grav) != Mathf.Sign(gravitySign))
			{
				component.grav *= -1f;
				component.vsp *= 0.5f;

				if (component.onGround) component.cubeGravRotMod = -Mathf.Sign(component.grav);
			}
			StartCoroutine(component.EnableTrailDelay());
		}
	}
}
