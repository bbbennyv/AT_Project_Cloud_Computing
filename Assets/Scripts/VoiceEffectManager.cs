using Fusion;
using System.Collections.Generic;
using UnityEngine;

public class VoiceEffectManager : MonoBehaviour
{

    [SerializeField] private Transform voicePoint;

    public static readonly List<VoiceEffectManager> ActiveTargets = new();

    private readonly List<VoiceEffect> effects = new();

    private NetworkObject networkObject;

    public Transform VoicePoint => voicePoint;

    public bool IsLocalPlayer =>
        networkObject != null && networkObject.HasStateAuthority;

    private void Awake()
    {
        networkObject = GetComponentInParent<NetworkObject>();
        GetComponents(effects);
    }

    private void OnEnable()
    {
        if (!ActiveTargets.Contains(this))
            ActiveTargets.Add(this);
    }

    private void OnDisable()
    {
        ActiveTargets.Remove(this);
    }

    public void SetEffect<T>(object source, bool active)
        where T : VoiceEffect
    {
        foreach (VoiceEffect effect in effects)
        {
            if (effect is T)
                effect.SetActive(source, active);
        }
    }
}
