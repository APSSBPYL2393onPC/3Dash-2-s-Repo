using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class FlatEditor : MonoBehaviour
{
	public Camera cam;

	public GameObject cursorObject;

	public Color[] zColors;

	public TextMeshProUGUI itemDescription;

	public TextMeshProUGUI objectLimitText;

	public int objectLimit;

	private int currentIndex;

	private int numberOfItems;

	private Vector3 mousePos = Vector3.zero;

	private Vector3 mousePosPrev = Vector3.zero;

	private Vector3 mousePosFirstHeld = Vector3.zero;

	private Vector3 mousePosWorld = Vector3.zero;

	private Vector3 mousePosWorldInt = Vector3.zero;

	private Vector3 mousePosWorldIntPrev = Vector3.zero;

	private int currentAngle;

	private float displayAngle;

	private int currentZ;

	private int lastX;

	private bool canPlace;

	private bool overUI;

	public List<GameObject>[][] levelData = new List<GameObject>[9][];

	private LevelEditor editor;

	private void Start()
	{
		PathFollower.distanceTravelled = 0f;
		editor = Object.FindObjectOfType<LevelEditor>();
		numberOfItems = editor.items.Length;
		UpdateCursorObject();
		if (LevelEditor.levelData != null)
		{
			levelData = LevelEditor.EditorDataToFlatData(LevelEditor.levelData);
			Camera.main.gameObject.GetComponent<FlatCamera>().ClampPosition();
			RefreshObjects();
			return;
		}
		for (int i = 0; i < levelData.Length; i++)
		{
			levelData[i] = new List<GameObject>[2000];
			for (int j = 0; j < levelData[i].Length; j++)
			{
				levelData[i][j] = new List<GameObject>();
			}
		}
	}

	private void FixedUpdate()
	{
		RotateCursorObject();
	}

	private void Update()
	{
		NullifyIfOverUI();
		mousePos = Input.mousePosition;
		mousePosWorld = cam.ScreenToWorldPoint(mousePos);
		mousePosWorld = Utils.ChangeZ(mousePosWorld, 0f);
		mousePosWorldInt = GetIntWorldCoords(mousePosWorld);
		if (Input.GetKey(KeyCode.LeftControl))
		{
			if (Input.mouseScrollDelta.y < 0f)
			{
				cam.orthographicSize += 1f;
				RefreshObjects();
			}
			if (Input.mouseScrollDelta.y > 0f)
			{
				cam.orthographicSize -= 1f;
				RefreshObjects();
			}
			cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, 5f, 15f);
		}
		else
		{
			if (Input.mouseScrollDelta.y < 0f)
			{
				currentIndex++;
				currentIndex = Mathf.Clamp(currentIndex, 0, numberOfItems - 1);
				UpdateCursorObject();
			}
			if (Input.mouseScrollDelta.y > 0f)
			{
				currentIndex--;
				currentIndex = Mathf.Clamp(currentIndex, 0, numberOfItems - 1);
				UpdateCursorObject();
			}
		}
		if (Input.GetMouseButtonDown(2))
		{
			mousePosFirstHeld = mousePos;
		}
		if (Input.GetMouseButtonUp(2) && Vector3.Distance(mousePosFirstHeld, mousePos) < 16f)
		{
			List<GameObject> list = levelData[currentZ + 4][(int)mousePosWorldInt.x];
			for (int i = 0; i < list.Count; i++)
			{
				GameObject gameObject = list[i];
				if (gameObject.transform.position.y == mousePosWorldInt.y)
				{
					currentIndex = gameObject.GetComponent<FlatItem>().index;
					currentAngle = gameObject.GetComponent<FlatItem>().angle;
					UpdateCursorObject();
					break;
				}
			}
		}
		UpdateUI();
		RepositionCursorObject();
		UpdateBackground();
		if (canPlace && !overUI)
		{
			if (Input.GetMouseButton(0))
			{
				canPlace = false;
				bool num = mousePosWorldInt.x >= 0f && mousePosWorldInt.x < 2000f && mousePosWorldInt.y >= -10f && mousePosWorldInt.y < 30f;
				bool flag = GetTotalItems() >= objectLimit;
				if (num && !flag)
				{
					List<GameObject> list2 = levelData[currentZ + 4][(int)mousePosWorldInt.x];
					for (int j = 0; j < list2.Count; j++)
					{
						GameObject gameObject2 = list2[j];
						FlatItem component = gameObject2.GetComponent<FlatItem>();
						if (component.y == (int)mousePosWorldInt.y && (Input.GetKey(KeyCode.LeftControl) || (component.index == currentIndex && component.angle == currentAngle)))
						{
							gameObject2.GetComponentInChildren<ItemScript>().dead = true;
							list2.RemoveAt(j);
							j--;
						}
					}
					GameObject gameObject3 = Object.Instantiate(editor.items[currentIndex], new Vector3(mousePosWorldInt.x, mousePosWorldInt.y, 0f), Quaternion.identity);
					gameObject3.transform.forward = Vector3.right;
					gameObject3.transform.Rotate(new Vector3(-currentAngle, 0f, 0f));
					levelData[currentZ + 4][(int)mousePosWorldInt.x].Add(gameObject3);
					gameObject3.AddComponent<FlatItem>();
					gameObject3.GetComponent<FlatItem>().index = currentIndex;
					gameObject3.GetComponent<FlatItem>().x = (int)mousePosWorldInt.x;
					gameObject3.GetComponent<FlatItem>().y = (int)mousePosWorldInt.y;
					gameObject3.GetComponent<FlatItem>().z = (int)mousePosWorldInt.z;
					gameObject3.GetComponent<FlatItem>().angle = currentAngle;
				}
			}
		}
		else
		{
			if (!Input.GetMouseButton(0))
			{
				canPlace = true;
			}
			if (mousePosWorldInt != mousePosWorldIntPrev)
			{
				canPlace = true;
			}
		}
		if (Input.GetMouseButton(1))
		{
			int num2 = (int)mousePosWorldInt.x;
			if (num2 >= 0 && num2 <= 1999)
			{
				List<GameObject> list3 = levelData[currentZ + 4][num2];
				for (int k = 0; k < list3.Count; k++)
				{
					GameObject gameObject4 = list3[k];
					if (gameObject4.transform.position.y == mousePosWorldInt.y)
					{
						gameObject4.GetComponentInChildren<ItemScript>().dead = true;
						list3.RemoveAt(k);
						k--;
					}
				}
			}
		}
		if (Input.GetKey(KeyCode.LeftShift))
		{
			if (Input.GetKeyDown(KeyCode.Q))
			{
				currentAngle += 5;
			}
			if (Input.GetKeyDown(KeyCode.E))
			{
				currentAngle -= 5;
			}
		}
		else
		{
			if (Input.GetKeyDown(KeyCode.Q))
			{
				currentAngle += 45;
			}
			if (Input.GetKeyDown(KeyCode.E))
			{
				currentAngle -= 45;
			}
		}
		if (currentAngle < 0)
		{
			currentAngle += 360;
			displayAngle += 360f;
		}
		else if (currentAngle >= 360)
		{
			currentAngle -= 360;
			displayAngle -= 360f;
		}
		if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Z))
		{
			currentZ--;
			currentZ = Mathf.Clamp(currentZ, -4, 4);
			RefreshObjects();
		}
		if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.C))
		{
			currentZ++;
			currentZ = Mathf.Clamp(currentZ, -4, 4);
			RefreshObjects();
		}
		mousePosPrev = mousePos;
		mousePosWorldIntPrev = mousePosWorldInt;
		int num3 = lastX;
		lastX = (int)Mathf.Round(Camera.main.gameObject.transform.position.x);
		if (lastX != num3 && num3 != 0)
		{
			UpdateRendering(num3);
		}
	}

	private void UpdateRendering(int prevX)
	{
		if (lastX > prevX)
		{
			for (int i = Mathf.Max(0, LeftRenderBound() - (lastX - prevX)); i < LeftRenderBound() + 1; i++)
			{
				List<GameObject> list = levelData[currentZ + 4][i];
				for (int j = 0; j < list.Count; j++)
				{
					list[j].SetActive(value: false);
				}
			}
			for (int k = RightRenderBound() - (lastX - prevX); k <= Mathf.Min(1999, RightRenderBound()); k++)
			{
				List<GameObject> list2 = levelData[currentZ + 4][k];
				for (int l = 0; l < list2.Count; l++)
				{
					list2[l].SetActive(value: true);
				}
			}
			return;
		}
		for (int m = Mathf.Max(0, LeftRenderBound()); m < LeftRenderBound() + (prevX - lastX) + 1; m++)
		{
			List<GameObject> list3 = levelData[currentZ + 4][m];
			for (int n = 0; n < list3.Count; n++)
			{
				list3[n].SetActive(value: true);
			}
		}
		for (int num = RightRenderBound(); num < Mathf.Min(2000, RightRenderBound() + (prevX - lastX) + 1); num++)
		{
			List<GameObject> list4 = levelData[currentZ + 4][num];
			for (int num2 = 0; num2 < list4.Count; num2++)
			{
				list4[num2].SetActive(value: false);
			}
		}
	}

	private Vector3 GetIntWorldCoords(Vector3 vec)
	{
		int num = Mathf.RoundToInt(vec.x);
		int num2 = Mathf.RoundToInt(vec.y);
		int num3 = currentZ;
		return new Vector3(num, num2, num3);
	}

	private void UpdateBackground()
	{
		Camera.main.backgroundColor = zColors[currentZ + 4];
	}

	private void RefreshObjects()
	{
		DeactivateAll();
		for (int i = LeftRenderBound(); i <= RightRenderBound(); i++)
		{
			List<GameObject> list = levelData[currentZ + 4][i];
			for (int j = 0; j < list.Count; j++)
			{
				list[j].SetActive(value: true);
			}
		}
	}

	private void DeactivateAll()
	{
		for (int i = 0; i < levelData.Length; i++)
		{
			for (int j = 0; j < levelData[i].Length; j++)
			{
				List<GameObject> list = levelData[i][j];
				for (int k = 0; k < list.Count; k++)
				{
					list[k].SetActive(value: false);
				}
			}
		}
	}

	private void ActivateAll()
	{
		for (int i = 0; i < levelData.Length; i++)
		{
			for (int j = 0; j < levelData[i].Length; j++)
			{
				List<GameObject> list = levelData[i][j];
				for (int k = 0; k < list.Count; k++)
				{
					list[k].SetActive(value: true);
				}
			}
		}
	}

	private void UpdateUI()
	{
		itemDescription.text = editor.itemNames[currentIndex] + "\n";
		TextMeshProUGUI textMeshProUGUI = itemDescription;
		textMeshProUGUI.text = textMeshProUGUI.text + "(" + mousePosWorldInt.x + ", " + mousePosWorldInt.y + ", " + mousePosWorldInt.z + ")\n";
		TextMeshProUGUI textMeshProUGUI2 = itemDescription;
		textMeshProUGUI2.text = textMeshProUGUI2.text + currentAngle + " degrees";
		objectLimitText.text = "Objects: " + GetTotalItems() + "/" + objectLimit;
	}

	private void RepositionCursorObject()
	{
		cursorObject.transform.position = mousePosWorld;
		cursorObject.transform.position = Utils.ChangeZ(cursorObject.transform.position, -2f);
		if (currentIndex == 31)
		{
			cursorObject.GetComponent<ColorChangerEditor>().myColor = cursorObject.GetComponent<ColorChangerEditor>().GetColorAtValues(cursorObject.transform.position.y, displayAngle);
		}
	}

	private void RotateCursorObject()
	{
		displayAngle = Mathf.Lerp(displayAngle, currentAngle, 0.1f);
		cursorObject.transform.rotation = Quaternion.AngleAxis(displayAngle, Vector3.forward);
		cursorObject.transform.Rotate(new Vector3(0f, 90f, 0f));
	}

	private void NullifyIfOverUI()
	{
		if (EventSystem.current.IsPointerOverGameObject() && Input.GetMouseButtonDown(0))
		{
			overUI = true;
		}
		else if (!Input.GetMouseButton(0))
		{
			overUI = false;
		}
	}

	private void UpdateCursorObject()
	{
		if ((bool)cursorObject)
		{
			Object.Destroy(cursorObject);
		}
		cursorObject = Object.Instantiate(editor.items[currentIndex], mousePosWorld, Quaternion.identity);
		cursorObject.transform.SetParent(base.transform);
		cursorObject.transform.forward = Vector3.right;
	}

	private int GetTotalItems()
	{
		int num = 0;
		for (int i = 0; i < levelData.Length; i++)
		{
			for (int j = 0; j < levelData[i].Length; j++)
			{
				List<GameObject> list = levelData[i][j];
				for (int k = 0; k < list.Count; k++)
				{
					num++;
				}
			}
		}
		return num;
	}

	private int LeftRenderBound()
	{
		int num = (int)Mathf.Round(Camera.main.gameObject.GetComponent<FlatCamera>().leftSide) - 10;
		if (num >= 0)
		{
			return num;
		}
		return 0;
	}

	private int RightRenderBound()
	{
		int num = (int)Mathf.Round(Camera.main.gameObject.GetComponent<FlatCamera>().rightSide) + 10;
		if (num < 2000)
		{
			return num;
		}
		return 1999;
	}

	public void SaveAndQuit()
	{
		LevelEditor.levelData = LevelEditor.FlatDataToEditorData(levelData, GetTotalItems());
		SceneManager.LoadScene("HUB");
	}
}
