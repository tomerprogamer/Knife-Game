using UnityEngine;

public class audioScript : MonoBehaviour
{
    
    public AudioSource audioSource;
    public AudioSource AudioSource2;
    public AudioClip backgroundMusic;

    public  GameObject instance;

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

    public void playAudio(AudioClip takeClip) //function that will take an audio clip and play it, will be used by other objects by them finding the one with audio tag
    {
        AudioSource2.clip = takeClip;
        AudioSource2.Play();
    }

}
