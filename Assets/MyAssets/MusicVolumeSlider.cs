using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

// On the volume slider. Set the slider's Min Value to 0.0001 and Max Value to 1.
// Put the slider on the Canvas, not on a hidden panel whose scripts don't start until it opens.
public class MusicVolumeSlider : MonoBehaviour
{
    [SerializeField] AudioMixer mixer;
    [SerializeField] Slider slider;
    [SerializeField] string volumeParameter = "MusicVolume";

    void Start()
    {
        slider.SetValueWithoutNotify(SaveData.MusicVolume);
        mixer.SetFloat(volumeParameter, SaveData.ToDecibels(SaveData.MusicVolume));
        slider.onValueChanged.AddListener(Apply);
    }

    void OnDestroy() => slider.onValueChanged.RemoveListener(Apply);

    void Apply(float v)
    {
        mixer.SetFloat(volumeParameter, SaveData.ToDecibels(v));
        SaveData.MusicVolume = v;
    }

    void OnDisable() => PlayerPrefs.Save();
}