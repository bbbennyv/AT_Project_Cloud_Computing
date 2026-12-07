using System.Collections.Generic;
using UnityEngine;

public class VoiceEffectManager : MonoBehaviour
{
    public static readonly List<VoiceEffectManager> ActiveTargets = new();

    private readonly List<VoiceEffect> effects = new();

    private void Awake()
    {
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

    public void SetEffect<T>(bool active) where T : VoiceEffect
    {
        foreach (VoiceEffect effect in effects)
        {
            if (effect is T)
                effect.SetActive(active);
        }
    }
}
