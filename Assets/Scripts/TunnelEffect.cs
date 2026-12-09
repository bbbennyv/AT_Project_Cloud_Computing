using UnityEngine;

[RequireComponent(typeof(AudioEchoFilter))]
[RequireComponent(typeof(AudioReverbFilter))]
public class TunnelEffect : VoiceEffect
{
    [Header("Echo Settings")]
    [SerializeField] private float echoDelay = 250f;
    [SerializeField, Range(0f, 1f)] private float echoDecay = 0.55f;
    [SerializeField, Range(0f, 1f)] private float echoWetMix = 0.65f;
    [SerializeField, Range(0f, 1f)] private float echoDryMix = 1f;

    [Header("Reverb Settings")]
    [SerializeField] private float room = -1000f;
    [SerializeField] private float roomHF = -500f;
    [SerializeField] private float roomLF = 0f;

    [SerializeField] private float reverbDecay = 2.5f;
    [SerializeField] private float decayHFRatio = 0.7f;

    [SerializeField] private float reflectionsLevel = -100f;
    [SerializeField] private float reflectionsDelay = 0.05f;

    [SerializeField] private float reverbLevel = 700f;
    [SerializeField] private float reverbDelay = 0.04f;

    [SerializeField, Range(0f, 100f)] private float diffusion = 90f;
    [SerializeField, Range(0f, 100f)] private float density = 90f;

    [Header("Fade Settings")]
    [SerializeField, Min(0.1f)] private float fadeDuration = 1.5f;

    private AudioEchoFilter echo;
    private AudioReverbFilter reverb;

    private float currentIntensity;
    private float targetIntensity;

    private void Awake()
    {
        echo = GetComponent<AudioEchoFilter>();
        reverb = GetComponent<AudioReverbFilter>();

        echo.enabled = true;
        reverb.enabled = true;

        echo.delay = echoDelay;
        echo.decayRatio = echoDecay;
        echo.dryMix = echoDryMix;
        echo.wetMix = 0f;

        reverb.reverbPreset = AudioReverbPreset.User;

        reverb.room = room;
        reverb.roomHF = roomHF;
        reverb.roomLF = roomLF;

        reverb.decayTime = reverbDecay;
        reverb.decayHFRatio = decayHFRatio;

        reverb.reflectionsLevel = reflectionsLevel;
        reverb.reflectionsDelay = reflectionsDelay;

        reverb.reverbLevel = -10000f;
        reverb.reverbDelay = reverbDelay;

        reverb.diffusion = diffusion;
        reverb.density = density;
    }

    protected override void OnActivationChanged(bool active)
    {
        targetIntensity = active ? 1f : 0f;
    }

    private void Update()
    {
        currentIntensity = Mathf.MoveTowards(
            currentIntensity,
            targetIntensity,
            Time.deltaTime / fadeDuration
        );

        echo.wetMix = Mathf.Lerp(
            0f,
            echoWetMix,
            currentIntensity
        );

        reverb.reverbLevel = Mathf.Lerp(
            -10000f,
            reverbLevel,
            currentIntensity
        );
    }
}
