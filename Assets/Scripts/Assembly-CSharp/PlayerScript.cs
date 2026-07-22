using System.Collections;
using System.IO;
using PathCreation;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
	public Rigidbody rb;

	public Transform groundCheck;

	public Transform ceilingCheck;

	public GameObject playerRoot;

	public float grav = -105.591f;

	public LayerMask groundLayer;

	public GameObject gfx;

	public PathFollower pathFollower;

	public bool noDeath;

	public bool noCollision;

	public bool jumpInput;

	public bool jumpInputPressed;

	public GameObject[] shapes;

	public GameObject DeathFX;

	public GameObject WinFX;

	public GameObject cam;

	public GameObject particles;

	public GameObject runParticles;

	public GameObject shipParticles;

	public BoxCollider CubeCollider;

	public TrailRenderer waveTrail;

	public TrailRenderer rocketTrail;

	public TrailRenderer hedronTrail;

	public TrailRenderer ufoTrail;

	public TrailRenderer cubeTrail;

	public bool canHitOrb;

	public bool canHedron = true;

	public bool isCube;

	public bool isRocket;

	public bool isWave;

	public bool isHedron;

	public bool isUfo;

	public bool isSmall;

	public bool dead;

	public float vsp;

	public bool onGround;

	public float speed;

	public float terminalVelocity = 27.04f;

	public float terminalVelocityShip = 14.56f;

	public float terminalVelocityShipMini = 17f;

	public float terminalVelocityUfo = 10.7f;

	public float terminalVelocityUfoMini = 14f;

	public float gravityMultiplier;

	public float zsp;

	public float cubeGravRotMod = 1f;

	public Vector3[] gravDirections = new Vector3[4]
	{
		new Vector3(0f, 1f, 0f),
		new Vector3(0f, 0f, 1f),
		new Vector3(0f, -1f, 0f),
		new Vector3(0f, 0f, -1f)
	};

	public int gravDirection;

	public GameObject checkpoint;

	private void Awake()
	{
		pathFollower = base.transform.parent.transform.parent.GetComponent<PathFollower>();
		PathFollower.distanceTravelled = 0f;
		pathFollower.UpdatePositionInstant(0f);
		if (PauseMenuManager.inPracticeMode)
		{
			GameObject recentCheckpoint = GetRecentCheckpoint();
			if ((bool)recentCheckpoint)
			{
				CheckpointScript component = recentCheckpoint.GetComponent<CheckpointScript>();
				PathFollower.distanceTravelled = component.savedX;
				pathFollower.UpdatePositionInstant(component.savedX);
				base.transform.localPosition = new Vector3(0f, component.savedY, 0f);
				SetCubeShape(component.savedMode);
				base.transform.localScale = Vector3.one * component.savedSize;
				pathFollower.speed = component.savedSpd;
				vsp = component.savedVsp;
				grav = component.savedGrav;
				Object.FindObjectOfType<LevelManager>().levelColor = component.savedColor;
				RenderSettings.skybox.SetColor("_Tint", component.savedColor);
				Object.FindObjectOfType<LevelManager>().groundMat.color = component.savedColor;
				Animator animator = Object.FindObjectOfType<Animator>();
				if ((bool)animator)
				{
					animator.Play("Cam Animation 1", 0, component.savedCameraTime);
					animator.Update(0.001f);
				}
				Object.FindObjectOfType<CameraRaiser>().gameObject.transform.localPosition = component.savedCameraPos;
				Object.FindObjectOfType<CameraRaiser>().myHeight = component.savedCameraHeight;
				zsp = component.savedZsp;
				gravDirection = component.savedGravDirection;
				base.transform.localPosition = Utils.ChangeX(base.transform.localPosition, component.savedZ);
				WorldGenerator worldGenerator = Object.FindObjectOfType<WorldGenerator>();
				if (worldGenerator.myarrays == null)
				{
					worldGenerator.myarrays = worldGenerator.LoadSaveFile();
				}
				while (PathFollower.distanceTravelled - ItemScript.deletionDistance > (float)worldGenerator.myarrays[worldGenerator.arrayIndex, 1])
				{
					worldGenerator.arrayIndex++;
				}
				if (component.savedMode == 2)
				{
					CubeCollider.enabled = false;
				}
			}
		}
		else
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("EternalMusic");
			if ((bool)gameObject)
			{
				Object.Destroy(gameObject);
			}
		}
	}

	public void ManagePracticeMode()
	{
		if (PauseMenuManager.inPracticeMode && Input.GetKeyDown(KeyCode.Z) && pathFollower.ready && !PauseMenuManager.paused)
		{
			MakeCheckpoint();
		}
	}

	public virtual void MakeCheckpoint()
	{
		CheckpointScript component = Object.Instantiate(checkpoint, base.transform.position, base.transform.rotation).GetComponent<CheckpointScript>();
		LevelManager levelManager = Object.FindObjectOfType<LevelManager>();
		component.savedX = PathFollower.distanceTravelled;
		component.savedY = base.transform.localPosition.y;
		component.savedMode = GetCubeShape();
		component.savedSize = base.transform.localScale.y;
		component.savedSpd = pathFollower.speed;
		component.savedVsp = vsp;
		component.savedGrav = grav;
		component.savedMusicPos = GameObject.FindGameObjectWithTag("Music").GetComponent<AudioSource>().time;
		component.savedCameraTime = cam.transform.parent.gameObject.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).normalizedTime;
		component.savedColor = levelManager.levelColor;
		component.savedCameraPos = Object.FindObjectOfType<CameraRaiser>().gameObject.transform.localPosition;
		component.savedCameraHeight = Object.FindObjectOfType<CameraRaiser>().myHeight;
		component.savedZsp = zsp;
		component.savedGravDirection = gravDirection;
		component.savedZ = base.transform.localPosition.x;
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

	private void FixedUpdate()
	{
		rb.velocity = Vector3.zero;
		rb.velocity += base.transform.TransformDirection(new Vector3(0f, vsp, 0f));
		UpdateNoclipColliders();
		if (!pathFollower.isMoving)
		{
			return;
		}
		UpdateNoclipColliders();
		speed = base.transform.parent.transform.parent.GetComponent<PathFollower>().speed;
		isCube = shapes[0].activeSelf;
		isRocket = shapes[1].activeSelf;
		isWave = shapes[2].activeSelf;
		isHedron = shapes[3].activeSelf;
		isUfo = shapes[4].activeSelf;
		isSmall = base.transform.localScale.x == 0.5f;
		CubeCollider.enabled = !isWave;
		noDeath = MegahackManager.noclipEnabled;
		if (noCollision)
		{
			CubeCollider.enabled = false;
		}
		if (isCube)
		{
			vsp += grav * Time.fixedDeltaTime;
		}
		if (isRocket)
		{
			vsp += grav * Time.fixedDeltaTime * gravityMultiplier;
			UpdateRocketRotation();
		}
		_ = isWave;
		if (isHedron)
		{
			Vector3 vector = gravDirections[gravDirection];
			vsp += vector.y * grav * Time.fixedDeltaTime;
			zsp += vector.z * grav * Time.fixedDeltaTime;
		}
		if (isUfo)
		{
			vsp += grav * Time.fixedDeltaTime * gravityMultiplier;
		}
		if (isCube)
		{
			if (Mathf.Sign(grav) == -1f)
			{
				onGround = Physics.CheckBox(groundCheck.position, new Vector3(0.5f, 0.01f, 0.5f) * base.transform.localScale.y, base.transform.rotation, groundLayer);
			}
			else
			{
				// && !MegahackManager.noclipEnabled
				onGround = Physics.CheckBox(ceilingCheck.position, new Vector3(0.5f, 0.01f, 0.5f) * base.transform.localScale.y, base.transform.rotation, groundLayer);
			}

			//RaycastHit groundCast;

			//onGround = Physics.BoxCast(transform.position, new Vector3(0.02f, 0.01f, 0.02f), -transform.up * -Mathf.Sign(grav), out groundCast, transform.rotation, CubeCollider.bounds.extents.y, groundLayer) && MegahackManager.noclipEnabled;
//!MegahackManager.noclipEnabled
			if (onGround)
			{
				if (grav < 0f)
				{
					if (vsp <= 0f)
					{
						vsp = 0f;
					}
					else
					{
						onGround = false;
					}
				}
				else if (vsp >= 0f)
				{
					vsp = 0f;
				}
				else
				{
					onGround = false;
				}
			}
			//if (onGround && MegahackManager.noclipEnabled && ((vsp <= 0f && grav < 0f) || (vsp >= 0f && grav > 0f)))
			//{
				//Vector3 localExtents = transform.TransformDirection(CubeCollider.bounds.extents);
				//Vector3 localPoint = transform.TransformDirection(groundCast.point);

				//vsp = 0f;

				//transform.position = Utils.ChangeY(transform.position, localPoint.y + localExtents.y);
			//}
			if (jumpInput && onGround)
			{
				vsp = velocityForHeight(2.133f);
			}
			if (grav < 0f && vsp < 0f - terminalVelocity)
			{
				vsp = 0f - terminalVelocity;
			}
			if (grav > 0f && vsp > terminalVelocity)
			{
				vsp = terminalVelocity;
			}
			UpdateCubeRotation();
			ParticleSystem.EmissionModule emission = runParticles.GetComponent<ParticleSystem>().emission;
			if (onGround)
			{
				cubeGravRotMod = -Mathf.Sign(grav);
				cubeTrail.emitting = false;
				emission.rateOverTime = 30f;
			}
			else
			{
				emission.rateOverTime = 0f;
			}
		}
		else if (isRocket)
		{
			gravityMultiplier = 0.475f;
			if (isSmall)
			{
				gravityMultiplier *= 1.1f;
			}
			float num = 1f;
			if (jumpInput)
			{
				gravityMultiplier *= -1f;
			}
			else
			{
				num = 0.81f;
				gravityMultiplier *= 0.72f;
			}
			if (Mathf.Sign(vsp) > 0f)
			{
				if (Physics.CheckBox(ceilingCheck.position, new Vector3(0.5f, 0.01f, 0.5f) * base.transform.localScale.y, base.transform.rotation, groundLayer))
				{
					vsp = 0f;
				}
			}
			else if (Mathf.Sign(vsp) < 0f && Physics.CheckBox(groundCheck.position, new Vector3(0.5f, 0.01f, 0.5f) * base.transform.localScale.y, base.transform.rotation, groundLayer))
			{
				vsp = 0f;
			}
			float num2 = terminalVelocityShip;
			if (isSmall)
			{
				num2 = terminalVelocityShipMini;
			}
			num2 *= num;
			if (vsp < 0f - num2)
			{
				vsp = 0f - num2;
			}
			if (vsp > num2)
			{
				vsp = num2;
			}
			ParticleSystem.EmissionModule emission2 = runParticles.GetComponent<ParticleSystem>().emission;
			emission2.rateOverTime = 0f;
			shipParticles.SetActive(value: true);
		}
		else if (isWave)
		{
			if (Physics.CheckBox(base.transform.position, new Vector3(0.25f, 0.250001f, 0.25f) / 2f * base.transform.localScale.y, base.transform.rotation, groundLayer) && Mathf.Abs(vsp) > 0f)
			{
				vsp = 0f;
			}
			UpdateRocketRotation();
			float num3 = speed * Mathf.Sign(grav);
			if (isSmall)
			{
				num3 *= 2f;
			}
			if (jumpInput)
			{
				num3 *= -1f;
			}
			vsp = num3;
			ParticleSystem.EmissionModule emission3 = runParticles.GetComponent<ParticleSystem>().emission;
			emission3.rateOverTime = 0f;
		}
		else if (isUfo)
		{
			gravityMultiplier = 0.42f;
			if (isSmall)
			{
				gravityMultiplier *= 1.1f;
			}
			if (Mathf.Sign(grav) == -1f)
			{
				onGround = Physics.CheckBox(groundCheck.position, new Vector3(0.5f, 0.01f, 0.5f) * base.transform.localScale.y, base.transform.rotation, groundLayer);
			}
			else
			{
				onGround = Physics.CheckBox(ceilingCheck.position, new Vector3(0.5f, 0.01f, 0.5f) * base.transform.localScale.y, base.transform.rotation, groundLayer);
			}
			if (onGround)
			{
				if (grav < 0f)
				{
					if (vsp <= 0f)
					{
						vsp = 0f;
					}
					else
					{
						onGround = false;
					}
				}
				else if (vsp >= 0f)
				{
					vsp = 0f;
				}
				else
				{
					onGround = false;
				}
			}
			if (Mathf.Sign(vsp) > 0f)
			{
				if (Physics.CheckBox(ceilingCheck.position, new Vector3(0.5f, 0.1f, 0.5f) * base.transform.localScale.y, base.transform.rotation, groundLayer))
				{
					vsp = 0f;
				}
			}
			else if (Mathf.Sign(vsp) < 0f && Physics.CheckBox(groundCheck.position, new Vector3(0.5f, 0.1f, 0.5f) * base.transform.localScale.y, base.transform.rotation, groundLayer))
			{
				vsp = 0f;
			}
			if (jumpInputPressed)
			{
				vsp = velocityForHeight(1.45f, gravityMultiplier);
			}
			float num4 = terminalVelocityUfo;
			if (isSmall)
			{
				num4 = terminalVelocityUfoMini;
			}
			if (vsp < 0f - num4)
			{
				vsp = 0f - num4;
			}
			if (vsp > num4)
			{
				vsp = num4;
			}
			ParticleSystem.EmissionModule emission4 = runParticles.GetComponent<ParticleSystem>().emission;
			emission4.rateOverTime = 0f;
			UpdateUfoRotation();
		}
		if (isHedron)
		{
			Vector3 vector2 = gravDirections[gravDirection];
			if (vector2.y == 0f)
			{
				vsp = 0f;
			}
			if (vector2.z == 0f)
			{
				zsp = 0f;
			}
			Vector3 vector3 = new Vector3(0f, 0f, 0f);
			vector3 = base.transform.TransformVector(vector2) * -0.5f;
			if (Physics.CheckBox(base.transform.position + vector3, new Vector3(0.1f, 0.1f, 0.1f) * base.transform.localScale.y, base.transform.rotation, groundLayer))
			{
				vsp = 0f;
				zsp = 0f;
				onGround = true;
				if (!jumpInput)
				{
					canHedron = true;
				}
				if (jumpInput && canHedron)
				{
					gravDirection++;
					if (gravDirection > 3)
					{
						gravDirection = 0;
					}
					canHedron = false;
				}
			}
			else
			{
				onGround = false;
				if (!jumpInput)
				{
					canHedron = true;
				}
			}
			UpdateHedronRotation();
			ParticleSystem.EmissionModule emission5 = runParticles.GetComponent<ParticleSystem>().emission;
			emission5.rateOverTime = 0f;
			rb.velocity += base.transform.TransformDirection(new Vector3(0f, 0f, zsp));
			if (Mathf.Abs(base.transform.localPosition.x) > 15f)
			{
				Die();
			}
		}
		else
		{
			zsp = 0f;
			gravDirection = 0;
			if (Mathf.Sign(grav) == 1f)
			{
				gravDirection = 2;
			}
			base.transform.localPosition = Utils.ChangeX(base.transform.localPosition, Mathf.Round(base.transform.localPosition.z));
		}
		base.transform.localPosition = Utils.ChangeZ(base.transform.localPosition, 0f);
		// rb.velocity += base.transform.TransformDirection(new Vector3(0f, vsp, 0f));
		if (!jumpInput)
		{
			canHitOrb = true;
		}
		if (onGround)
		{
			canHitOrb = false;
		}
		if (base.transform.localPosition.y > 35f)
		{
			Die();
		}
		if (base.transform.localPosition.y < -15f)
		{
			Die();
		}
		jumpInputPressed = false;
		if (pathFollower.ready)
		{
			rocketTrail.emitting = isRocket;
			waveTrail.emitting = isWave;
			hedronTrail.emitting = isHedron;
			ufoTrail.emitting = isUfo;
			if (isWave)
			{
				waveTrail.time = Mathf.Lerp(waveTrail.time, 2f, 0.05f);
			}
			else
			{
				waveTrail.time = Mathf.Lerp(waveTrail.time, 0f, 0.05f);
			}
			if (isRocket)
			{
				rocketTrail.time = Mathf.Lerp(rocketTrail.time, 0.5f, 0.05f);
			}
			else
			{
				rocketTrail.time = Mathf.Lerp(rocketTrail.time, 0f, 0.05f);
			}
			if (isHedron)
			{
				hedronTrail.time = Mathf.Lerp(hedronTrail.time, 1f, 0.05f);
			}
			else
			{
				hedronTrail.time = Mathf.Lerp(hedronTrail.time, 0f, 0.05f);
			}
			if (isUfo)
			{
				ufoTrail.time = Mathf.Lerp(ufoTrail.time, 0.5f, 0.05f);
			}
			else
			{
				ufoTrail.time = Mathf.Lerp(ufoTrail.time, 0f, 0.05f);
			}

			if (!isCube) cubeTrail.emitting = false;
		}
	}

	private void Update()
	{
		gfx.transform.localScale = new Vector3(1f, 0f - Mathf.Sign(grav), 1f);
		particles.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		if (Mathf.Sign(grav) > 0f)
		{
			particles.transform.localEulerAngles = new Vector3(180f, 0f, 0f);
		}
		bool allowJumping = !PauseMenuManager.paused 
                  && !PauseMenuManager.dontJumpOnPause;
				  
		jumpInputPressed = (jumpInputPressed || Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow)) && allowJumping;
		jumpInput = (Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.UpArrow) || jumpInputPressed) && allowJumping;
		if (Application.platform == RuntimePlatform.Android)
		{
			Touch[] touches = Input.touches;
			for (int i = 0; i < touches.Length; i++)
			{
				Touch touch = touches[i];
				if (Camera.main.ScreenToViewportPoint(touch.position).x > 2f)
				{
					if (touch.phase == TouchPhase.Began)
					{
						jumpInputPressed = true;
					}
					jumpInput = true;
				}
			}
			RenderSettings.fog = false;
		}
		if (PauseMenuManager.paused)
		{
			jumpInputPressed = false;
			jumpInput = false;
		}
		ManagePracticeMode();
		if (Input.GetKey(KeyCode.Backspace) && !MegahackManager.panelOpen && !PauseMenuManager.paused)
		{
			Die(deathOverride: true);
		}
	}

	public float velocityForHeight(float height, float gravMultiplier = 1f)
	{
		float num = height;
		if (isSmall)
		{
			num *= 0.69f;
		}
		return Mathf.Sqrt(2f * num * Mathf.Abs(grav * gravMultiplier)) * (0f - Mathf.Sign(grav));
	}

	public virtual void SetCubeShape(int shapeIndex)
	{
		int cubeShape = GetCubeShape();
		DisableAllShapes();
		shapes[shapeIndex].SetActive(value: true);
		gfx.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		if (shapeIndex != 4 || !jumpInput)
		{
			return;
		}
		switch (cubeShape)
		{
		case 0:
			if (!canHitOrb)
			{
				break;
			}
			goto case 1;
		case 1:
		case 2:
			jumpInputPressed = true;
			break;
		}
	}

	public int GetCubeShape()
	{
		if (isCube)
		{
			return 0;
		}
		if (isRocket)
		{
			return 1;
		}
		if (isWave)
		{
			return 2;
		}
		if (isHedron)
		{
			return 3;
		}
		if (isUfo)
		{
			return 4;
		}
		return 0;
	}

	private void DisableAllShapes()
	{
		for (int i = 0; i < shapes.Length; i++)
		{
			shapes[i].SetActive(value: false);
		}
	}

	public IEnumerator EnableTrailDelay(int frames = 1)
	{
		for (int i = 0; i < frames; i++)
		{
			yield return null;
		}

		cubeTrail.emitting = true;
	}

	private void UpdateCubeRotation()
	{
		if (onGround)
		{
			float z;
			float a = (z = gfx.transform.localEulerAngles.z);
			z /= 90f;
			z = Mathf.Round(z);
			z *= 90f;
			float z2 = Mathf.Lerp(a, Mathf.Lerp(a, z, 0.35f), 0.35f);
			gfx.transform.localEulerAngles = new Vector3(0f, 0f, z2);
		}
		else
		{
			float num = 418.60464f * cubeGravRotMod;
			float z3 = gfx.transform.localEulerAngles.z + num * Time.fixedDeltaTime;
			gfx.transform.localEulerAngles = new Vector3(0f, 0f, z3);
		}
	}

	private void UpdateRocketRotation()
	{
		float b = (0f - Mathf.Atan2(vsp, speed)) * 57.29578f;
		float num = gfx.transform.localEulerAngles.z;
		if (num > 180f)
		{
			num -= 360f;
		}
		float t = 0.21f;
		if (isWave)
		{
			t = 0.29f;
		}
		float z = Mathf.Lerp(num, Mathf.Lerp(num, b, t), t);
		gfx.transform.localEulerAngles = new Vector3(0f, 0f, z);
	}

	private void UpdateHedronRotation()
	{
		gfx.transform.Rotate(new Vector3(120f, 130f, 150f) * Time.fixedDeltaTime * 2f);
	}

	private void UpdateUfoRotation()
	{
		float num = vsp;
		if (Mathf.Sign(grav) == Mathf.Sign(vsp))
		{
			num /= 2f;
		}
		float num2 = gfx.transform.localEulerAngles.z;
		if (num2 > 180f)
		{
			num2 -= 360f;
		}
		float t = 0.15f;
		float z = Mathf.Lerp(num2, num, t);
		gfx.transform.localEulerAngles = new Vector3(0f, 0f, z);
	}

	private void OnCollisionEnter(Collision other)
	{
		GameObject gameObject = other.gameObject;
		if (gameObject.tag.ToString() == "Wall")
		{
			float num = 0.25f;
			num = gameObject.GetComponent<BoxCollider>().size.y * gameObject.transform.localScale.y / 2f;
			if (isHedron)
			{
				return;
			}
			Vector3 localPosition = base.transform.localPosition;
			Vector3 vector = base.transform.parent.transform.InverseTransformPoint(gameObject.transform.position);
			float y = localPosition.y;
			float y2 = vector.y;
			if (!(y > y2 + num) && !(y < y2 - num))
			{
				Die();
			}
		}
		if (gameObject.tag == "Hazard")
		{
			Die();
		}
	}

	void UpdateNoclipColliders()
	{
		if (CubeCollider != null)
		{
			if (MegahackManager.noclipEnabled)
			{
				CubeCollider.isTrigger = true;
			}
			else
			{
				CubeCollider.isTrigger = false;
			}
		}
	}

	public void Die(bool deathOverride = false)
	{
		if (!dead && (!noDeath || deathOverride))
		{
			dead = true;
			base.transform.parent.transform.parent.gameObject.SetActive(value: false);
			Object.Instantiate(DeathFX, base.transform.position, base.transform.rotation);
			Object.Instantiate(cam, cam.transform.position, cam.transform.rotation);
			GameObject.FindGameObjectWithTag("Music").SetActive(value: false);
		}
	}

	public void Win()
	{
		if (!dead && !noDeath)
		{
			dead = true;
			base.transform.parent.gameObject.SetActive(value: false);
			Object.Instantiate(WinFX, base.transform.position, base.transform.rotation);
			Object.Instantiate(cam, cam.transform.position, cam.transform.rotation);
		}
	}

	void OnDrawGizmos()
	{
		Gizmos.color = Color.red;

   	 	Matrix4x4 oldMatrix = Gizmos.matrix;

    	Vector3 cubeSize = new Vector3(0.996f, 0.02f, 0.996f) * base.transform.localScale.y;

    	Gizmos.matrix = Matrix4x4.TRS(transform.position - (transform.up * CubeCollider.bounds.extents.y), base.transform.rotation, Vector3.one);

    	Gizmos.DrawCube(Vector3.zero, cubeSize);
		Gizmos.DrawCube(Vector3.zero, cubeSize);

		Ray r = new Ray(transform.localPosition / 3f, (Vector3.down * -Mathf.Sign(grav) * CubeCollider.bounds.extents.y));

		Gizmos.DrawRay(r);

    	Gizmos.matrix = oldMatrix;
	}
}
