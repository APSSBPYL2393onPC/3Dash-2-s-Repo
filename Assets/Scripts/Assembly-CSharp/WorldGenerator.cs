using UnityEngine;
using UnityEngine.SceneManagement;

public class WorldGenerator : MonoBehaviour
{
	public GameObject[] itemPrefabs;

	public LevelManager lvlManager;

	public int[,] myarrays;

	public float renderDistance = 3f;

	public PathFollower pathFollower;

	public int arrayIndex;

	public TextAsset[] levelFiles;

	private void Awake()
	{
		myarrays = LoadSaveFile();
		lvlManager.LastIndexObjArray();
	}

	private void Update()
	{
		while (true)
		{
			float num = PathFollower.distanceTravelled + renderDistance;
			if (myarrays.GetLength(0) == 0)
			{
				break;
			}
			float num2 = myarrays[arrayIndex, 1];
			if (num > num2)
			{
				int num3 = myarrays[arrayIndex, 0];
				float num4 = myarrays[arrayIndex, 1];
				float num5 = myarrays[arrayIndex, 2];
				float num6 = myarrays[arrayIndex, 3];
				float num7 = myarrays[arrayIndex, 4];
				GameObject original = itemPrefabs[num3];
				Vector3 pointAtDistance = pathFollower.pathCreator.path.GetPointAtDistance(num4, pathFollower.endOfPathInstruction);
				Quaternion rotationAtDistance = pathFollower.pathCreator.path.GetRotationAtDistance(num4, pathFollower.endOfPathInstruction);
				rotationAtDistance = Quaternion.Euler(rotationAtDistance.eulerAngles.x, rotationAtDistance.eulerAngles.y, rotationAtDistance.eulerAngles.z + 90f);
				GameObject gameObject = Object.Instantiate(original, pointAtDistance, rotationAtDistance);
				gameObject.transform.position += gameObject.transform.up * num5;
				gameObject.transform.position += gameObject.transform.right * num6;
				gameObject.transform.Rotate(new Vector3(0f - num7, 0f, 0f), Space.Self);
				if (num3 == 31)
				{
					ColorChanger component = gameObject.GetComponent<ColorChanger>();
					component.myColor = Color.HSVToRGB(Mathf.Abs(num7 / 360f), 0.7f, num5 / 18f);
					component.myDistance = num4;
				}
				if (num3 == 25 || num3 == 26 || num3 == 27)
				{
					gameObject.GetComponentsInChildren<PortalScript>()[0].myDist = num4;
				}
				if (num3 == 10)
				{
					gameObject.GetComponentInChildren<PadScript>().myAngle = num7;
				}
				gameObject.transform.position += new Vector3(0f, 1f, 0f) * (num4 % 100f) / 10000f;
				gameObject.GetComponent<ItemScript>().xPos = num4;
				arrayIndex++;
				continue;
			}
			break;
		}
	}

	public int[,] LoadSaveFile()
	{
		string text = SceneManager.GetActiveScene().name;
		int[,] result = new int[0, 0];
		if (text == "Delightful Dance")
		{
			result = Save1.GetData();
		}
		if (text == "Overworld")
		{
			result = Save2.GetData();
		}
		if (text == "Blip Stream")
		{
			result = Save3.GetData();
		}
		if (text == "Aircraft")
		{
			result = Save4.GetData();
		}
		if (text == "Electrobrawl")
		{
			result = Save5.GetData();
		}
		if (text == "Shadow Siege")
		{
			result = Save6.GetData();
		}
		if (text == "Sus Confusion")
		{
			result = Save7.GetData();
		}
		if (text == "Amp It Up")
		{
			result = Save8.GetData();
		}
		if (text == "Moon Raiders")
		{
			result = Save9.GetData();
		}
		if (text == "Cosmic Growl")
		{
			result = Save0.GetData();
		}
		return result;
	}
}
