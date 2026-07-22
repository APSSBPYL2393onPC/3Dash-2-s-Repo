using System;

[Serializable]
public class Level
{
	public string name = "default";

	public string author = "default";

	public int difficulty;

	public int songId;

	public int songStartTime;

	public int floorId;

	public int backgroundId;

	public int[] startingColor;

	public int[] levelData;

	public int[] pathData;

	public int[] cameraData;
}
