using UnityEngine;
using UnityEngine.Audio;

// One music player, carried through every load and never doubled.
// Put it on a ROOT object in every scene so each scene can be tested alone.
// On its AudioSource: Loop on, Play On Awake OFF, Output = the Music mixer group.
[RequireComponent(typeof(AudioSource))]
public class PersistentMusic : MonoBehaviour
{
    static PersistentMusic instance;

    [SerializeField] AudioMixer mixer;                       // optional, but needed for the saved volume
    [SerializeField] string volumeParameter = "MusicVolume"; // the exposed parameter's name

    void Awake()
    {
        if (instance != null) { Destroy(gameObject); return; }
        instance = this;
        transform.SetParent(null);          // DontDestroyOnLoad needs a root object
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (instance != this) return;       // a duplicate that is about to be destroyed

        if (mixer != null)                  // apply the saved volume even if no slider is on screen
            mixer.SetFloat(volumeParameter, SaveData.ToDecibels(SaveData.MusicVolume));

        AudioSource source = GetComponent<AudioSource>();
        source.loop = true;
        if (!source.isPlaying) source.Play();
    }
}
