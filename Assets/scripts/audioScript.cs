using UnityEngine;

public class audioScript : MonoBehaviour
{
    
    public AudioSource audioSource;
    public AudioSource AudioSource2;
    public AudioClip backgroundMusic;


    private void Awake()
    {
        //make sure music persists
        DontDestroyOnLoad(gameObject);
    }
    void Start()
    {
        //play music 
        audioSource.clip = backgroundMusic;
        audioSource.Stop();
        audioSource.Play();
    }

    public void playAudio(AudioClip takeClip)
    {
        AudioSource2.clip = takeClip;
        AudioSource2.Play();
    }

}
