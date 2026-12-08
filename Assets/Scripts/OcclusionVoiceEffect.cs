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

    private float targetValue;
    private float currentValue;
    private bool initialized;

    private void Awake()
    {
        targetValue = clearValue;
        currentValue = clearValue;
    }

    public override void SetActive(bool active)
    {
        targetValue = active ? occludedValue : clearValue;

        if (!initialized)
        {
            currentValue = targetValue;
            ApplyParameter(currentValue);
            initialized = true;
        }
    }

    private void Update()
    {
        if (Mathf.Approximately(currentValue, targetValue))
            return;

        currentValue = Mathf.MoveTowards(
            currentValue,
            targetValue,
            lerpSpeed * Time.deltaTime
        );

        ApplyParameter(currentValue);


        Debug.Log(currentValue);
    }

    private void ApplyParameter(float value)
    {
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("Occlusion", value);
    }
}
