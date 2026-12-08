using FMODUnity;
using UnityEngine;

public class OcclusionVoiceEffect : VoiceEffect
{
    [Header("FMOD")]
    [SerializeField] private string parameterName = "Occlusion";

    [Header("Parameter Values")]
    [SerializeField] private float clearValue = 0f;
    [SerializeField] private float occludedValue = 1f;
    [SerializeField] private float lerpSpeed = 12f;

    private VoiceEffectManager manager;
    private float targetValue, currentValue;

    private void Awake()
    {
        manager = GetComponent<VoiceEffectManager>();
        targetValue = currentValue = clearValue;
    }

    public override void SetActive(bool active)
    {
        targetValue = active ? occludedValue : clearValue;
    }

    private void Update()
    {
        currentValue = Mathf.MoveTowards(currentValue, targetValue, lerpSpeed * Time.deltaTime);
        manager.SetParameter(parameterName, currentValue);
    }
}
