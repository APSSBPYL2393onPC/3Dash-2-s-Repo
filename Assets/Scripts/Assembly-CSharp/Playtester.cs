using UnityEngine;

public class Playtester : MonoBehaviour
{
	public GameObject boomArm;

	public AudioSource musicSource;

	private void Start()
	{
		musicSource.clip = LevelEditor.song;
		musicSource.time = (float)LevelEditor.songStartTime / 1000f;
	}

	private void Update()
	{
	}
}
