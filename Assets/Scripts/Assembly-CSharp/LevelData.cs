using System;

[Serializable]
public struct LevelData
{
	public int songId;

	public int songStartTime;

	public int floorId;

	public int backgroundId;

	public int[] startingColor;

	public int[] levelData;

	public int[] pathData;

	public int[] cameraData;
}
