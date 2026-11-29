using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

// On the volume slider. Set the slider's Min Value to 0.0001 and Max Value to 1.
public class MusicVolumeSlider : MonoBehaviour
{
    [SerializeField] AudioMixer mixer;
    [SerializeField] Slider slider;

    void Start()
    {
        slider.SetValueWithoutNotify(Save.MusicVolume);
        slider.onValueChanged.AddListener(Apply);
    }

    void OnDestroy() => slider.onValueChanged.RemoveListener(Apply);

    void Apply(float v)
    {
        mixer.SetFloat("MusicVolume", Save.ToDecibels(v));
        Save.MusicVolume = v;
    }

    void OnDisable() => PlayerPrefs.Save();
}
