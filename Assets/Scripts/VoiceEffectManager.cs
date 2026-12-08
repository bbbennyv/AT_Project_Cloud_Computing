using FMODUnity;
using Fusion;
using Photon.Voice.Unity.FMOD;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class VoiceEffectManager : MonoBehaviour
{

    [SerializeField] private Transform voicePoint;

    public static readonly List<VoiceEffectManager> ActiveTargets = new();

    private static readonly FieldInfo VoiceInstanceField =
        typeof(SpeakerFMOD).GetField("voiceInstance", BindingFlags.NonPublic | BindingFlags.Instance);

    private readonly List<VoiceEffect> effects = new();
    private NetworkObject networkObject;
    private SpeakerFMOD speakerFMOD;
    private global::FMOD.Studio.EventInstance cachedInstance;

    public Transform VoicePoint => voicePoint;
    public bool IsLocalPlayer =>
        networkObject != null && networkObject.HasStateAuthority;

    private void Awake()
    {
        networkObject = GetComponentInParent<NetworkObject>();
        speakerFMOD = GetComponentInChildren<SpeakerFMOD>();
        GetComponents(effects);

        if (VoiceInstanceField == null)
            Debug.LogWarning("SpeakerFMOD.voiceInstance not found. Photon may have renamed it in this version.");
    }

    private void OnEnable()
    {
        if (!ActiveTargets.Contains(this)) ActiveTargets.Add(this);
    }

    private void OnDisable() => ActiveTargets.Remove(this);

    public void SetEffect<T>(bool active) where T : VoiceEffect
    {
        foreach (VoiceEffect effect in effects)
            if (effect is T) effect.SetActive(active);
    }

    public void SetParameter(string parameterName, float value)
    {
        if (speakerFMOD == null || VoiceInstanceField == null) return;
        var instance = (global::FMOD.Studio.EventInstance)VoiceInstanceField.GetValue(speakerFMOD);
        if (instance.isValid())
            instance.setParameterByName(parameterName, value);
    }

}
