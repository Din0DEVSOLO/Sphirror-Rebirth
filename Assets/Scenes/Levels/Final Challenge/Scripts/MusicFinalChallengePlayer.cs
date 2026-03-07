using UnityEngine;

public class MusicFinalChallengePlayer : MonoBehaviour
{
    public AudioSource audioSource;       // Ссылка на AudioSource
    public AudioClip[] tracks;            // Массив треков
    private int currentTrackIndex = 0;    // Индекс текущего трека

    void Start()
    {
        if (tracks.Length > 0)
        {
            PlayTrack(currentTrackIndex);
        }
    }

    void Update()
    {
        // Проверяем, закончился ли трек
        if (!audioSource.isPlaying)
        {
            NextTrack();
        }
    }

    void PlayTrack(int index)
    {
        audioSource.clip = tracks[index];
        audioSource.Play();
    }

    void NextTrack()
    {
        currentTrackIndex++;
        if (currentTrackIndex >= tracks.Length)
        {
            currentTrackIndex = 0; // Зацикливаем список
        }
        PlayTrack(currentTrackIndex);
    }
}

