using UnityEngine;

public class WorldGeneratorEditor : MonoBehaviour
{
	public int[,] myarrays;

	public float renderDistance = 3f;

	public PathFollower pathFollower;

	public int arrayIndex;

	public TextAsset[] levelFiles;

	public LevelEditor editor;

	private void Awake()
	{
		myarrays = LevelEditor.levelData;
		editor = Object.FindObjectOfType<LevelEditor>();
	}

	private void Update()
	{
		while (true)
		{
			float num = PathFollower.distanceTravelled + renderDistance;
			if (myarrays == null || myarrays.GetLength(0) == 0 || arrayIndex >= myarrays.GetLength(0))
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
				GameObject original = editor.items[num3];
				Vector3 pointAtDistance = pathFollower.pathCreator.path.GetPointAtDistance(num4, pathFollower.endOfPathInstruction);
				Quaternion rotationAtDistance = pathFollower.pathCreator.path.GetRotationAtDistance(num4, pathFollower.endOfPathInstruction);
				rotationAtDistance = Quaternion.Euler(rotationAtDistance.eulerAngles.x, rotationAtDistance.eulerAngles.y, rotationAtDistance.eulerAngles.z + 90f);
				GameObject gameObject = Object.Instantiate(original, pointAtDistance, rotationAtDistance);
				gameObject.transform.position += gameObject.transform.up * num5;
				gameObject.transform.position += gameObject.transform.right * num6;
				gameObject.transform.Rotate(new Vector3(0f - num7, 0f, 0f), Space.Self);
				if (num3 == 31)
				{
					ColorChangerEditor component = gameObject.GetComponent<ColorChangerEditor>();
					component.myColor = Color.HSVToRGB(num7 / 360f % 1f, 0.7f, Mathf.Min(1f, (num5 + 10f) / 10f) * 0.9f);
					component.myDistance = num4;
					component.myY = num5;
				}
				if (num3 == 27 || num3 == 28 || num3 == 29)
				{
					gameObject.GetComponentsInChildren<PortalScript>()[0].myDist = num4;
				}
				if (num3 == 11)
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
}
