using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private AudioSource music;

    private bool musicFadeOut;

    public float musicFadeRate = 0.1f;

    private double musicStartTime;

    public bool hasSecondaryLoop = false;
    public AudioSource secondaryLoop;
    public float initialLoopLength;

    private float elapsedTime;

    private AudioSource currentAudioSource;

    // Start is called before the first frame update
    void Start()
    {
        musicFadeOut = false;
        music = GetComponent<AudioSource>();

        elapsedTime = 0f;
        currentAudioSource = music;

        musicStartTime = AudioSettings.dspTime;

        // Preload the secondary clip.
        if (secondaryLoop != null && secondaryLoop.clip != null)
        {
            secondaryLoop.clip.LoadAudioData();

            double transitionTime = musicStartTime + initialLoopLength;

            secondaryLoop.PlayScheduled(transitionTime);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (musicFadeOut)
        {
            if (currentAudioSource.volume > 0)
            {
                currentAudioSource.volume -= musicFadeRate * Time.deltaTime;

                currentAudioSource.volume = Mathf.Max(0, currentAudioSource.volume);
            }
        }
    }

    public void FadeOut()
    {
        musicFadeOut = true;
    }
}
