using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class StagesMusicPlayer : MonoBehaviour
{
    [Header("Track List")]
    [SerializeField] AudioClip[] tracks;

    private AudioSource audioSource;
    private AudioClip[] shuffledTracks;
    private int currentTrackIndex = 0;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (tracks == null || tracks.Length == 0)
        {
            Debug.LogWarning("Track array is empty!");
            return;
        }

        shuffledTracks = (AudioClip[])tracks.Clone();
        Shuffle(shuffledTracks);
        PlayNextTrack();
    }

    void Update()
    {
        if (!audioSource.isPlaying && audioSource.clip != null)
        {
            PlayNextTrack();
        }
    }

    void PlayNextTrack()
    {
        if (currentTrackIndex >= shuffledTracks.Length)
        {
            Shuffle(shuffledTracks);
            currentTrackIndex = 0;
        }

        audioSource.clip = shuffledTracks[currentTrackIndex];
        audioSource.Play();
        currentTrackIndex++;
    }

    void Shuffle(AudioClip[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            int randIndex = Random.Range(i, array.Length);
            (array[i], array[randIndex]) = (array[randIndex], array[i]);
        }
    }
}


