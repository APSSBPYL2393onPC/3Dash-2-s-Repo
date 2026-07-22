using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MegahackManager : MonoBehaviour
{
    public bool tryDontDestroyOnLoad = true;

    public static float speedhack = 1f;
    public Slider speedhackSlider;
    public TMP_InputField tpsBypField;
    public TextMeshProUGUI speedhackLabel;
    public Toggle showHitboxToggle;
    public GameObject floatingIcon;
    public GameObject megahackPanel;
    public static bool panelOpen;
    public static bool speedHackEnabled;
    public static int tpsBypass = 240;
    public static bool tpsBypEnabled;
    public Toggle speedHackToggle;
    public Toggle tpsBypToggle;
    public static bool syncWithAudio_SpeedHack = true;
    public static bool showHitboxes;
    public static bool isSafeMode = true;
    public static bool cheatsWasEnabled;
    public static bool noclipEnabled;
    public Toggle syncWithAudio_SpeedHackToggle;
    public Toggle noclipToggle;
    public Image cheatIndicatorImage;
    public TextMeshProUGUI popUpTitle;
    public TextMeshProUGUI popUpDesc;

    void Start()
    {
        if (!(GameObject.FindObjectOfType<MegahackManager>() != gameObject.GetComponent<MegahackManager>()))
        {
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        LoadHack();
    }

    void Update()
    {
        speedhack = speedhackSlider.value;
        speedHackEnabled = speedHackToggle.isOn;
        syncWithAudio_SpeedHack = syncWithAudio_SpeedHackToggle.isOn;
        showHitboxes = showHitboxToggle.isOn;
        noclipEnabled = noclipToggle.isOn;
        
        if (int.TryParse(tpsBypField.text, out int parz))
        {
            tpsBypass = Mathf.Clamp(parz, 1, 2400);

            if (parz > 2400)
            {
                parz = 2400;
                tpsBypField.text = "2400";
            }
            else if (parz < 1)
            {
                parz = 1;
                tpsBypField.text = "1";
            }
        }
        else
        {
            tpsBypass = 240;
            tpsBypField.text = "240";
        }

        if (!tpsBypEnabled)
        {
            tpsBypass = 240;
        }

        tpsBypEnabled = tpsBypToggle.isOn;

        speedhackLabel.text = "SpeedHack (" + speedhack.ToString("F1") + ")";
        
        if (SceneManager.GetActiveScene().name != "Menu")
        {
            floatingIcon.SetActive(PauseMenuManager.paused);
        }
        else
        {
            floatingIcon.SetActive(true);
        }

        isSafeMode = !(speedHackEnabled || tpsBypEnabled || showHitboxes);

        string activeScene = SceneManager.GetActiveScene().name;

        if (!isSafeMode && activeScene != "Menu")
        {
            cheatsWasEnabled = true;
        }
        else if (activeScene == "Menu")
        {
            cheatsWasEnabled = false;
        }

        cheatIndicatorImage.color = !cheatsWasEnabled ? Color.green : Color.red;

        SyncSpeedhackAudios();
    }

    void SyncSpeedhackAudios()
    {
        AudioSource[] array = Object.FindObjectsOfType<AudioSource>();

		if (array == null) return;

		foreach (AudioSource audioSource in array)
		{
			if ((bool)audioSource)
			{
				if (syncWithAudio_SpeedHack && speedHackEnabled)
                {
                    audioSource.pitch = speedhack;
                }
                else if ((syncWithAudio_SpeedHack && !speedHackEnabled) || !syncWithAudio_SpeedHack)
                {
                    audioSource.pitch = 1f;
                }
			}
		}
    }

    public void SetSpeedHackValue(float value)
    {
        speedhackSlider.value = value;
    }

    public void SetPopUpTitle(string t)
    {
        popUpTitle.text = t;
    }

    public void SetPopUpDesc(string d)
    {
        popUpDesc.text = d;
    }

    public static void SaveHack()
    {
        string path = Application.persistentDataPath + "/MegaHack/yourhacks1.json";

        if (!Directory.Exists(Application.persistentDataPath + "/MegaHack"))
        {
            Directory.CreateDirectory(Application.persistentDataPath + "/MegaHack");
        }

        MegahackData data = new MegahackData();

        data.speedHackEnabled = speedHackEnabled;
        data.tpsBypEnabled = tpsBypEnabled;
        data.speedHack = speedhack;
        data.tpsBypass = tpsBypass;
        data.speedHackWithAudio = syncWithAudio_SpeedHack;
        data.showHitboxes = showHitboxes;
        data.noClip = noclipEnabled;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }

    void LoadHack()
    {
        string path = Application.persistentDataPath + "/MegaHack/yourhacks1.json";

        if (!Directory.Exists(Application.persistentDataPath + "/MegaHack"))
        {
            Directory.CreateDirectory(Application.persistentDataPath + "/MegaHack");
        }

        if (!File.Exists(path))
        {
            File.WriteAllText(path, "{}");
        }
        else
        {
            string json = File.ReadAllText(path);

            if (!string.IsNullOrEmpty(json))
            {
                MegahackData data = JsonUtility.FromJson<MegahackData>(json);

                speedHackToggle.isOn = data.speedHackEnabled;
                tpsBypToggle.isOn = data.tpsBypEnabled;
                speedhackSlider.value = data.speedHack;
                tpsBypField.text = data.tpsBypass.ToString();
                syncWithAudio_SpeedHackToggle.isOn = data.speedHackWithAudio;
                showHitboxToggle.isOn = data.showHitboxes;
                noclipToggle.isOn = data.noClip;
            }
        }
    }
}

[System.Serializable]
public class MegahackData
{
    public bool speedHackEnabled;
    public bool tpsBypEnabled;
    public float speedHack = 1f;
    public int tpsBypass = 240;
    public bool speedHackWithAudio = true;
    public bool showHitboxes;
    public bool noClip;
}
