using UnityEngine;

// Plays the background music and the city sounds. It is kept when the scene changes so the music does not restart.
public class Music : MonoBehaviour
{
    public static Music instance;

    public AudioSource musicSource;
    public AudioSource citySource;
    public AudioClip alleyMusic;      // menu and alley levels
    public AudioClip rooftopMusic;

    void Awake()
    {
        // Every scene has a Music object, so only keep the first one
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        citySource.Play();
    }

    public void PlayMusic(bool rooftop)
    {
        AudioClip clip = rooftop ? rooftopMusic : alleyMusic;

        // Already playing, so let it continue
        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }
}
