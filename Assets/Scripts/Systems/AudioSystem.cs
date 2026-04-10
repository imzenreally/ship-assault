using UnityEngine;

/// <summary>
/// Audio system for sound effects management
/// </summary>
public class AudioSystem : MonoBehaviour
{
    public static AudioSystem Instance { get; private set; }

    [System.Serializable]
    public class Sound
    {
        public string name;
        public AudioClip clip;
        public float volume = 1f;
        public bool spatial = false;
    }

    public Sound[] sounds;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Auto-load sounds from Resources if available
        LoadSoundsFromResources();
    }

    private void LoadSoundsFromResources()
    {
        AudioClip[] clips = Resources.LoadAll<AudioClip>("Audio");
        foreach (AudioClip clip in clips)
        {
            if (!System.Array.Exists(sounds, s => s.name == clip.name))
            {
                Sound sound = new Sound
                {
                    name = clip.name,
                    clip = clip,
                    volume = 1f,
                    spatial = false
                };
                System.Array.Resize(ref sounds, sounds.Length + 1);
                sounds[sounds.Length - 1] = sound;
            }
        }
    }

    public void PlaySound(string name)
    {
        Sound sound = System.Array.Find(sounds, s => s.name == name);
        if (sound != null && sound.clip != null)
        {
            PlayClip(sound.clip, sound.volume);
        }
    }

    private void PlayClip(AudioClip clip, float volume)
    {
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
    }

    // Sound effect names
    public const string SHOTGUN_SHOOT = "shotgun_shoot";
    public const string PISTOL_SHOOT = "pistol_shoot";
    public const string RIFLE_SHOOT = "rifle_shoot";
    public const string WATER_CANNON_SHOOT = "water_cannon_shoot";
    public const string HIT = "hit";
    public const string RELOAD = "reload";
    public const string CAPTURE = "capture";
    public const string WIN = "win";
    public const string LOSE = "lose";
}
