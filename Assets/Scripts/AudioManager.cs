using UnityEngine;
using UnityEngine.SceneManagement;

// Creates itself when the game starts, so no scene setup is needed.
public class AudioManager : MonoBehaviour
{
    private const float MusicVolume = 0.35f;
    private const float SfxVolume = 0.9f;

    private static AudioManager instance;
    private AudioSource music;
    private AudioSource sfx;
    private AudioClip coinClip;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        GameObject go = new GameObject("AudioManager");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<AudioManager>();
    }

    private void Awake()
    {
        music = gameObject.AddComponent<AudioSource>();
        music.loop = true;
        music.volume = MusicVolume;

        sfx = gameObject.AddComponent<AudioSource>();
        coinClip = Resources.Load<AudioClip>("Audio/coin");

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Level1 -> music_level1, and so on. Menus have no clip, so they are silent.
        AudioClip clip = Resources.Load<AudioClip>("Audio/music_" + scene.name.ToLower());

        if (clip == music.clip) return;

        music.Stop();
        music.clip = clip;
        if (clip != null) music.Play();
    }

    public static void PlayCoin()
    {
        if (instance != null && instance.coinClip != null)
        {
            instance.sfx.PlayOneShot(instance.coinClip, SfxVolume);
        }
    }
}
