using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using System.IO;
using UnityEngine.InputSystem;

public class VolumeControl : MonoBehaviour
{
    [SerializeField] AudioMixer _mixer;
    [SerializeField] string AmbientVol;
    [SerializeField] Slider _volumeSlider;

    VolumeData _volumeData = new VolumeData();

    void Start()
    {
        _volumeData = LoadVolume();
        _volumeSlider.value = _volumeData._ambientVolume;
    }

    public void SetAmbientVolume(float volume)
    {
        _mixer.SetFloat(AmbientVol, MathF.Log10(volume) * 20);
        _volumeData._ambientVolume = volume;
        SaveVolume(_volumeData);
    }

    [System.Serializable]
    public class VolumeData
    {
        public float _ambientVolume;
    }

    public void SaveVolume(VolumeData data)
    {
        string json = JsonUtility.ToJson(data, false);
        string path = Path.Combine(Application.persistentDataPath, $"{AmbientVol}.json");

        File.WriteAllText(path, json);
        Debug.Log("Data saved to: " + path);
    }

    public VolumeData LoadVolume()
    {
        string path = Path.Combine(Application.persistentDataPath, $"{AmbientVol}.json");
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            VolumeData data = JsonUtility.FromJson<VolumeData>(json);
            return data;
        }
        else
        {
            Debug.LogWarning("Save file not found");
            return new VolumeData();
        }
    }
}