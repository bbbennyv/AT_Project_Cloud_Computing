using UnityEngine;

[RequireComponent(typeof(AudioEchoFilter))]
[RequireComponent(typeof(AudioReverbFilter))]
public class TunnelEffect : VoiceEffect
{
    [Header("Echo Settings")]
    [SerializeField] private float echoDelay = 350f;
    [SerializeField] private float echoDecay = 0.85f;
    [SerializeField] private float echoWetMix = 0.9f;

    [Header("Reverb Settings")]
    [SerializeField] private float reverbDecay = 5f;
    [SerializeField] private float reverbLevel = 1000f;

    private AudioEchoFilter echo;
    private AudioReverbFilter reverb;


    private void Awake()
    {
        echo = GetComponent<AudioEchoFilter>();
        reverb = GetComponent<AudioReverbFilter>();

        echo.enabled = false;
        reverb.enabled = false;

        echo.delay = echoDelay;
        echo.decayRatio = echoDecay;
        echo.wetMix = echoWetMix;
        echo.dryMix = 1f;

        reverb.reverbPreset = AudioReverbPreset.User;
        reverb.decayTime = reverbDecay;
        reverb.reverbLevel = reverbLevel;
    }

    protected override void OnActivationChanged(bool active)
    {
        echo.enabled = active;
        reverb.enabled = active;
    }
}
