using UnityEngine;

public class EternalMusic : MonoBehaviour
{
	private AudioSource _audioSource;

	private void Awake()
	{
		Object.DontDestroyOnLoad(base.transform.gameObject);
		_audioSource = GetComponent<AudioSource>();
	}

	private void Update()
	{
	}

	public void PlayMusic()
	{
		if (!_audioSource.isPlaying)
		{
			_audioSource.Play();
		}
	}

	public void StopMusic()
	{
		_audioSource.Stop();
	}
}
