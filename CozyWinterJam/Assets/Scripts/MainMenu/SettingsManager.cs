using UnityEngine;
using UnityEngine.Audio;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class SettingsManager : MonoBehaviour
{

    public AudioMixer audioMixer;
    public Slider volumeSlider;
    public TMP_Dropdown resolutionDropdown;

    private List<Resolution> resolutions = new List<Resolution>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BuildResolutionDropdown();
        LoadSetting();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void LoadSetting()
    {
        float volume = PlayerPrefs.GetFloat("Volume", 0f);
        SetVolume(volume);

        if (resolutions.Count == 0) return;

        int resolutionIndex = PlayerPrefs.GetInt(
            "resolution", resolutions.Count - 1);

        resolutionIndex = Mathf.Clamp(
            resolutionIndex, 0, resolutions.Count - 1);

        SetResolution(resolutionIndex);
    }

    public void SetVolume(float value)
    {
        audioMixer.SetFloat("Volume", value);

        volumeSlider.SetValueWithoutNotify(value);

        PlayerPrefs.SetFloat("Volume", value);
        PlayerPrefs.Save();
    }

    void BuildResolutionDropdown()
    {
        resolutions.Clear();

        List<string> options = new List<string>();

        foreach (Resolution res in Screen.resolutions)
        {
            if (resolutions.Exists(r => r.width == res.width
                && r.height == res.height)) continue;

            resolutions.Add(res);
            options.Add(res.width + " x " + res.height);
        }

        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);
    }

    public void SetResolution(int index)
    {
        Debug.Log("Index sélectionné : " + index);

        Resolution res = resolutions[index];

        Debug.Log("Résolution demandée : " + res.width + " x " + res.height);

        Screen.SetResolution(res.width, res.height, FullScreenMode.Windowed);

        resolutionDropdown.value = index;
        PlayerPrefs.SetInt("resolution", index);
    }
}
