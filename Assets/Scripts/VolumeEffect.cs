using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
public class VolumeEffect : VoiceEffect
{
    [Header("Settings")]
    [SerializeField, Range(0f, 1f)]
    private float targetVolume = 0.5f;

    [SerializeField, Min(0f)]
    private float transitionSpeed = 2f;

    private AudioSource audioSource;

    private float originalVolume;
    private float currentTarget;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        originalVolume = audioSource.volume;
        currentTarget = originalVolume;
    }

    protected override void OnActivationChanged(bool active)
    {
        currentTarget = active
            ? originalVolume * targetVolume
            : originalVolume;
    }

    private void Update()
    {
        audioSource.volume = Mathf.MoveTowards(
            audioSource.volume,
            currentTarget,
            transitionSpeed * Time.deltaTime
        );
    }
}
