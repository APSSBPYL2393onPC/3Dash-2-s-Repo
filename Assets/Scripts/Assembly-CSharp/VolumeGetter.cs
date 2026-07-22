using UnityEngine;

public class VolumeGetter : MonoBehaviour
{
	public float updateStep = 0.0002f;

	public int sampleDataLength = 128;

	private float currentUpdateTime;

	private float clipLoudness;

	private float[] clipSampleData;

	public GameObject music;

	private AudioSource audioSource;

	public float volume;

	private void Awake()
	{
		audioSource = music.GetComponent<AudioSource>();
		clipSampleData = new float[sampleDataLength];
	}

	private void Update()
	{
		volume = GetVolume();
		base.transform.localScale = Vector3.one * volume;
	}

	public float GetVolume()
	{
		currentUpdateTime += Time.deltaTime;
		_ = currentUpdateTime;
		_ = updateStep;
		currentUpdateTime = 0f;
		audioSource.clip.GetData(clipSampleData, audioSource.timeSamples);
		clipLoudness = 0f;
		float[] array = clipSampleData;
		foreach (float f in array)
		{
			clipLoudness += Mathf.Abs(f);
		}
		clipLoudness /= sampleDataLength;
		return clipLoudness;
	}
}
