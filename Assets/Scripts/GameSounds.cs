using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class GameSounds : MonoBehaviour
{
    public AudioClip packagePickup;
    public AudioClip crash;
    public AudioClip oilSkid;
    public AudioClip levelComplete;
    public AudioClip gameOver;

    [Range(0f, 1f)] public float packagePickupVolume = 0.7f;
    [Range(0f, 1f)] public float crashVolume = 0.5f;
    [Range(0f, 1f)] public float oilSkidVolume = 0.4f;
    [Range(0f, 1f)] public float levelCompleteVolume = 0.6f;
    [Range(0f, 1f)] public float gameOverVolume = 0.6f;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    public void PlayPackagePickup() => Play(packagePickup, packagePickupVolume);
    public void PlayCrash() => Play(crash, crashVolume);
    public void PlayOilSkid() => Play(oilSkid, oilSkidVolume);
    public void PlayLevelComplete() => Play(levelComplete, levelCompleteVolume);
    public void PlayGameOver() => Play(gameOver, gameOverVolume);

    private void Play(AudioClip clip, float volume)
    {
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip, volume);
    }
}
