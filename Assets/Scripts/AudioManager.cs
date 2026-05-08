using UnityEngine;
using UnityEngine.UI;
public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public AudioSource musicSource;
    public Slider volumeSlider;

    public AudioSource sfxSource;
    private AudioClip backgroungMusic;
    public AudioClip deathSound;
    public AudioClip collectSound;
    public AudioClip winSound;
//    public AudioClip gameOver;


   // public AudioClip bgMusic;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        instance = this;
    }
    
    
    void Start()
    { 

        //PlaySFX(collectSound);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void BackGroundMusic()
    {
        musicSource.clip = backgroungMusic;
        musicSource.loop = true;
        musicSource.Play();
    }


    public void PlayOneShot()
    {
        sfxSource.PlayOneShot(collectSound);
    }


    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }


    public void StopMusic(int delay)
    {
        Invoke(nameof(StopMusicImmediate), delay);
    }


    public void StopMusicImmediate()
    {
        musicSource.Stop();
    }

}
