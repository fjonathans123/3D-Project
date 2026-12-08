using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicSource : MonoBehaviour
{

    public static MusicSource instance;
    [SerializeField] private AudioClip mainMenuMusic, gameplayMusic;
    [SerializeField] private AudioSource asr;
    // Start is called before the first frame update

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        asr = GetComponent<AudioSource>();
        SceneManager.sceneLoaded += onSceneLoaded;
    }

    private void onDestroy()
    {
        SceneManager.sceneLoaded -= onSceneLoaded;
    }
   
    private void onSceneLoaded(Scene scene, LoadSceneMode load)
    {
        if(scene.name == "gametitle")
        {
            PlayMusic(mainMenuMusic);
        }
        else
        {
            PlayMusic(gameplayMusic);
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        if (asr.clip == clip) return;
        asr.clip = clip;
        asr.Play();
    }
}
