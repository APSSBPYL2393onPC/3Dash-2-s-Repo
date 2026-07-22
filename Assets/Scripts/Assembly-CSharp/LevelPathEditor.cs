using System.Collections.Generic;
using PathCreation;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelPathEditor : MonoBehaviour
{
	private PathCreator pathCreator;

	public List<GameObject> anchorObjects;

	public GameObject anchor;

	public LayerMask groundMask;

	public LayerMask anchorMask;

	public GameObject selectedAnchor;

	public TextMeshProUGUI itemDescription;

	public TextMeshProUGUI objectLimitText;

	public bool pathIs3d;

	public int anchorLimit = 500;

	public Material selectedColor;

	public Material normalColor;

	private Vector3 mousePos;

	private Vector3 mousePosPrev;

	public Image toggleImage;

	public Sprite offSprite;

	public Sprite onSprite;

	public GameObject arrow;

	public GameObject helpMenu;

	private Camera cam;

	private void Start()
	{
		PathFollower.distanceTravelled = 0f;
		cam = Object.FindObjectOfType<Camera>();
		pathCreator = Object.FindObjectOfType<PathCreator>();
		if (LevelEditor.pathData != null && LevelEditor.pathData.GetLength(0) > 0)
		{
			for (int i = 0; i < anchorObjects.Count; i++)
			{
				Object.Destroy(anchorObjects[i]);
			}
			anchorObjects = LevelEditor.EditorDataToPathData(LevelEditor.pathData, anchor);
		}
		UpdatePath();
	}

	private void Update()
	{
		if (helpMenu.activeSelf)
		{
			return;
		}
		mousePos = Input.mousePosition;
		Ray ray = cam.ScreenPointToRay(Input.mousePosition);
		bool flag = anchorObjects.Count >= anchorLimit;
		UpdateUI();
		RaycastHit hitInfo;
		if (Input.GetMouseButtonDown(0))
		{
			bool flag2 = true;
			if (Input.GetKey(KeyCode.LeftShift) && !flag)
			{
				if (Physics.Raycast(ray, out hitInfo, 1000f, anchorMask))
				{
					if (anchorObjects.Count < anchorLimit - 1)
					{
						GameObject gameObject = hitInfo.collider.gameObject;
						int num = anchorObjects.IndexOf(gameObject);
						if (num > 0 && num < anchorObjects.Count - 1)
						{
							Vector3 position = anchorObjects[num - 1].transform.position;
							Vector3 position2 = gameObject.transform.position;
							Vector3 position3 = anchorObjects[num + 1].transform.position;
							float closestTimeOnPath = pathCreator.path.GetClosestTimeOnPath(position);
							float closestTimeOnPath2 = pathCreator.path.GetClosestTimeOnPath(position2);
							float closestTimeOnPath3 = pathCreator.path.GetClosestTimeOnPath(position3);
							float t = closestTimeOnPath2 + (closestTimeOnPath - closestTimeOnPath2) / 2f;
							float t2 = closestTimeOnPath2 + (closestTimeOnPath3 - closestTimeOnPath2) / 2f;
							Vector3 pointAtTime = pathCreator.path.GetPointAtTime(t);
							Vector3 pointAtTime2 = pathCreator.path.GetPointAtTime(t2);
							GameObject gameObject2 = Object.Instantiate(anchor, pointAtTime, Quaternion.identity);
							GameObject gameObject3 = Object.Instantiate(anchor, pointAtTime2, Quaternion.identity);
							gameObject2.GetComponent<AnchorScript>().Snap();
							gameObject3.GetComponent<AnchorScript>().Snap();
							anchorObjects.Insert(num + 1, gameObject3);
							anchorObjects.Insert(num, gameObject2);
							UpdatePath();
						}
						flag2 = false;
					}
				}
				else if (pathIs3d)
				{
					float z = cam.WorldToScreenPoint(anchorObjects[anchorObjects.Count - 1].transform.position).z;
					Vector3 position4 = new Vector3(Input.mousePosition.x, Input.mousePosition.y, z);
					Vector3 position5 = cam.ScreenToWorldPoint(position4);
					GameObject gameObject4 = Object.Instantiate(anchor, position5, Quaternion.identity);
					gameObject4.GetComponent<AnchorScript>().Snap();
					anchorObjects.Add(gameObject4);
					UpdatePath();
				}
				else if (Physics.Raycast(ray, out hitInfo, 1000f, groundMask))
				{
					GameObject gameObject5 = Object.Instantiate(position: new Vector3(hitInfo.point.x, 0f, hitInfo.point.z), original: anchor, rotation: Quaternion.identity);
					gameObject5.GetComponent<AnchorScript>().Snap();
					anchorObjects.Add(gameObject5);
					UpdatePath();
				}
			}
			else if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.LeftMeta))
			{
				if (Physics.Raycast(ray, out hitInfo, 1000f, anchorMask) && anchorObjects.Count > 2)
				{
					GameObject gameObject6 = hitInfo.collider.gameObject;
					anchorObjects.Remove(gameObject6);
					Object.Destroy(gameObject6);
					UpdatePath();
				}
				flag2 = false;
			}
			if (Physics.Raycast(ray, out hitInfo, 1000f, anchorMask) && flag2)
			{
				if (selectedAnchor != null)
				{
					selectedAnchor.GetComponent<Renderer>().material = normalColor;
				}
				selectedAnchor = hitInfo.collider.gameObject;
				selectedAnchor.GetComponent<Renderer>().material = selectedColor;
			}
			else if (selectedAnchor != null)
			{
				selectedAnchor.GetComponent<Renderer>().material = normalColor;
				selectedAnchor = null;
			}
		}
		if (Input.GetMouseButton(0) && selectedAnchor != null && mousePos != mousePosPrev)
		{
			if (pathIs3d)
			{
				float z2 = cam.WorldToScreenPoint(selectedAnchor.transform.position).z;
				Vector3 position6 = new Vector3(Input.mousePosition.x, Input.mousePosition.y, z2);
				Vector3 position7 = cam.ScreenToWorldPoint(position6);
				selectedAnchor.transform.position = position7;
				selectedAnchor.GetComponent<AnchorScript>().Snap();
				UpdatePath();
			}
			else if (Physics.Raycast(ray, out hitInfo, 1000f, groundMask))
			{
				Vector3 position8 = new Vector3(hitInfo.point.x, 0f, hitInfo.point.z);
				selectedAnchor.transform.position = position8;
				selectedAnchor.GetComponent<AnchorScript>().Snap();
				UpdatePath();
			}
		}
		arrow.SetActive(selectedAnchor != null && pathIs3d);
		if (arrow.activeSelf)
		{
			anchorObjects.IndexOf(selectedAnchor);
			arrow.transform.position = selectedAnchor.transform.position;
			float closestDistanceAlongPath = pathCreator.path.GetClosestDistanceAlongPath(selectedAnchor.transform.position);
			arrow.transform.rotation = pathCreator.path.GetRotationAtDistance(closestDistanceAlongPath);
		}
		if (!Input.GetMouseButton(1) && selectedAnchor != null)
		{
			float num2 = 0.1f;
			int num3 = 10;
			if (Input.GetKey(KeyCode.LeftShift))
			{
				num2 = 0.01f;
				num3 = 1;
			}
			if (Input.GetKey(KeyCode.LeftControl))
			{
				num2 = 1f;
				num3 = 45;
			}
			Vector3 zero = Vector3.zero;
			if (Input.GetKeyDown(KeyCode.W))
			{
				zero += new Vector3(0f, 0f, 1f);
			}
			if (Input.GetKeyDown(KeyCode.A))
			{
				zero += new Vector3(-1f, 0f, 0f);
			}
			if (Input.GetKeyDown(KeyCode.S))
			{
				zero += new Vector3(0f, 0f, -1f);
			}
			if (Input.GetKeyDown(KeyCode.D))
			{
				zero += new Vector3(1f, 0f, 0f);
			}
			if (pathIs3d)
			{
				if (Input.GetKeyDown(KeyCode.Q))
				{
					zero += new Vector3(0f, -1f, 0f);
				}
				if (Input.GetKeyDown(KeyCode.E))
				{
					zero += new Vector3(0f, 1f, 0f);
				}
			}
			if (!object.Equals(zero, Vector3.zero))
			{
				selectedAnchor.transform.position += zero * num2;
				UpdatePath();
			}
			if (pathIs3d)
			{
				int num4 = 0;
				if (Input.GetKeyDown(KeyCode.Z))
				{
					num4++;
				}
				if (Input.GetKeyDown(KeyCode.C))
				{
					num4--;
				}
				if (num4 != 0)
				{
					AnchorScript component = selectedAnchor.GetComponent<AnchorScript>();
					component.angle += num4 * num3;
					if (component.angle >= 360)
					{
						component.angle -= 360;
					}
					if (component.angle < 0)
					{
						component.angle += 360;
					}
					UpdatePath();
				}
			}
		}
		mousePosPrev = mousePos;
	}

	private void UpdateUI()
	{
		objectLimitText.text = "Points: " + anchorObjects.Count + "/" + anchorLimit;
		itemDescription.gameObject.SetActive(selectedAnchor != null);
		if (itemDescription.gameObject.activeSelf)
		{
			itemDescription.text = "Selected Point\n";
			itemDescription.text += selectedAnchor.transform.position.ToString();
			if (pathIs3d)
			{
				TextMeshProUGUI textMeshProUGUI = itemDescription;
				textMeshProUGUI.text = textMeshProUGUI.text + "\n" + selectedAnchor.GetComponent<AnchorScript>().angle + " degrees";
			}
		}
	}

	private void UpdatePath()
	{
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < anchorObjects.Count; i++)
		{
			list.Add(anchorObjects[i].transform.position);
		}
		Vector3 vector = list[list.Count - 1];
		Vector3 vector2 = list[list.Count - 2];
		Vector3 vector3 = (vector - vector2).normalized * 2000f;
		list.Add(vector3 + vector);
		pathCreator.bezierPath = new BezierPath(list);
		pathCreator.bezierPath.ControlPointMode = BezierPath.ControlMode.Aligned;
		pathCreator.bezierPath.ControlPointMode = BezierPath.ControlMode.Automatic;
		for (int j = 0; j < anchorObjects.Count; j++)
		{
			pathCreator.bezierPath.SetAnchorNormalAngle(j, anchorObjects[j].GetComponent<AnchorScript>().angle);
		}
		Object.FindObjectOfType<PathWorldViewer>().UpdatePath();
	}

	public void SaveAndQuit()
	{
		LevelEditor.pathData = LevelEditor.PathDataToEditorData(anchorObjects);
		SceneManager.LoadScene("HUB");
	}

	public void ModeToggle()
	{
		if (pathIs3d)
		{
			pathIs3d = false;
			toggleImage.sprite = offSprite;
		}
		else
		{
			pathIs3d = true;
			toggleImage.sprite = onSprite;
		}
	}
}
