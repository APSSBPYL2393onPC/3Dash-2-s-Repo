using System.Collections.Generic;
using PathCreation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PathWorldViewer : MonoBehaviour
{
	public PathCreator pathCreator;

	public GameObject holder;

	public LevelEditor levelEditor;

	public int arrayIndex;

	public TMP_Dropdown dropdown;

	public float playerPos;

	public float spd = 10f;

	public int creationDistance = 14;

	public int deletionDistance = 50;

	public GameObject sectionMarker;

	public Slider slider;

	private int[,] data;

	private List<GameObject> items = new List<GameObject>();

	private const float minSpacing = 0.1f;

	private int furthestBlockX;

	private void Start()
	{
		data = LevelEditor.levelData;
		if (data != null && data.GetLength(0) > 0)
		{
			furthestBlockX = data[data.GetLength(0) - 1, 1];
		}
	}

	private void Update()
	{
		slider.gameObject.SetActive(dropdown.value == 1);
		if (dropdown.value == 1)
		{
			float num = 1f;
			if (Input.GetKey(KeyCode.LeftShift))
			{
				num = 10f;
			}
			float num2 = 0f;
			if (Input.GetKey(KeyCode.LeftArrow))
			{
				num2 -= 1f;
			}
			if (Input.GetKey(KeyCode.RightArrow))
			{
				num2 += 1f;
			}
			if (num2 != 0f)
			{
				playerPos += spd * num * num2 * Time.deltaTime;
				playerPos = Mathf.Clamp(playerPos, 0f, furthestBlockX);
				UpdateSlider();
				UpdatePath();
			}
		}
	}

	private void GenerateFull()
	{
		if (pathCreator == null || holder == null || data == null)
		{
			return;
		}
		if (items.Count != data.GetLength(0))
		{
			DestroyObjects();
			items = new List<GameObject>();
			for (arrayIndex = 0; arrayIndex < data.GetLength(0); arrayIndex++)
			{
				items.Add(CreateObject(arrayIndex));
			}
		}
		else
		{
			for (arrayIndex = 0; arrayIndex < data.GetLength(0); arrayIndex++)
			{
				MoveObject(arrayIndex);
			}
		}
	}

	private void GeneratePart()
	{
		GameObject obj = Object.Instantiate(sectionMarker);
		obj.transform.position = pathCreator.path.GetPointAtDistance(playerPos);
		obj.transform.rotation = pathCreator.path.GetRotationAtDistance(playerPos);
		obj.transform.parent = base.transform;
		float num = playerPos - (float)deletionDistance;
		float num2 = playerPos + (float)creationDistance;
		int i = 0;
		while (true)
		{
			if (i >= data.GetLength(0))
			{
				return;
			}
			if ((float)data[i, 1] > num)
			{
				break;
			}
			i++;
		}
		for (; i < data.GetLength(0) && (float)data[i, 1] < num2; i++)
		{
			CreateObject(i);
		}
	}

	private GameObject CreateObject(int ind)
	{
		int num = data[ind, 0];
		float num2 = data[ind, 1];
		float num3 = data[ind, 2];
		float num4 = data[ind, 3];
		float num5 = data[ind, 4];
		GameObject original = levelEditor.items[num];
		Vector3 pointAtDistance = pathCreator.path.GetPointAtDistance(num2);
		Quaternion rotationAtDistance = pathCreator.path.GetRotationAtDistance(num2);
		rotationAtDistance = Quaternion.Euler(rotationAtDistance.eulerAngles.x, rotationAtDistance.eulerAngles.y, rotationAtDistance.eulerAngles.z + 90f);
		GameObject gameObject = Object.Instantiate(original, pointAtDistance, rotationAtDistance, base.transform);
		gameObject.transform.position += gameObject.transform.up * num3;
		gameObject.transform.position += gameObject.transform.right * num4;
		gameObject.transform.Rotate(new Vector3(0f - num5, 0f, 0f), Space.Self);
		if (num == 31)
		{
			ColorChangerEditor component = gameObject.GetComponent<ColorChangerEditor>();
			component.myColor = Color.HSVToRGB(num5 / 360f % 1f, 0.7f, Mathf.Min(1f, (num3 + 10f) / 10f) * 0.9f);
			component.myDistance = num2;
		}
		if (num == 25 || num == 26 || num == 27)
		{
			gameObject.GetComponentsInChildren<PortalScript>()[0].myDist = num2;
		}
		gameObject.transform.position += new Vector3(0f, 1f, 0f) * (num2 % 100f) / 10000f;
		gameObject.GetComponent<ItemScript>().xPos = num2;
		gameObject.GetComponent<ItemScript>().startSmall = false;
		return gameObject;
	}

	private void MoveObject(int ind)
	{
		_ = data[ind, 0];
		float num = data[ind, 1];
		float num2 = data[ind, 2];
		float num3 = data[ind, 3];
		float num4 = data[ind, 4];
		Vector3 pointAtDistance = pathCreator.path.GetPointAtDistance(num);
		Quaternion rotationAtDistance = pathCreator.path.GetRotationAtDistance(num);
		rotationAtDistance = Quaternion.Euler(rotationAtDistance.eulerAngles.x, rotationAtDistance.eulerAngles.y, rotationAtDistance.eulerAngles.z + 90f);
		GameObject gameObject = items[ind];
		gameObject.transform.position = pointAtDistance;
		gameObject.transform.rotation = rotationAtDistance;
		gameObject.transform.position += gameObject.transform.up * num2;
		gameObject.transform.position += gameObject.transform.right * num3;
		gameObject.transform.Rotate(new Vector3(0f - num4, 0f, 0f), Space.Self);
		gameObject.transform.position += new Vector3(0f, 1f, 0f) * (num % 100f) / 10000f;
	}

	private void DestroyObjects()
	{
		for (int num = holder.transform.childCount - 1; num >= 0; num--)
		{
			Object.DestroyImmediate(holder.transform.GetChild(num).gameObject, allowDestroyingAssets: false);
		}
	}

	public void UpdatePath()
	{
		if (pathCreator != null && data != null)
		{
			switch (dropdown.value)
			{
			case 0:
				DestroyObjects();
				items = new List<GameObject>();
				break;
			case 1:
				DestroyObjects();
				items = new List<GameObject>();
				GeneratePart();
				break;
			case 2:
				GenerateFull();
				break;
			}
		}
	}

	public void SliderUpdated()
	{
		playerPos = slider.value * (float)furthestBlockX;
		UpdatePath();
	}

	private void UpdateSlider()
	{
		slider.value = playerPos / (float)furthestBlockX;
	}
}
