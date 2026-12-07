using UnityEngine;

[RequireComponent (typeof(AudioLowPassFilter))]
public class LowPassMuffleEffect : VoiceEffect
{
    [Header("Low Pass Settings")]
    [SerializeField] private float clearCutoff = 22000f;
    [SerializeField] private float muffledCutoff = 1200f;

    [Header("Transition")]
    [SerializeField] private float transitionSpeed = 30000f;

    private AudioLowPassFilter lowPassFilter;
    private float targetCutoff;

    private void Awake()
    {
        lowPassFilter = GetComponent<AudioLowPassFilter>();

        targetCutoff = clearCutoff;
        lowPassFilter.cutoffFrequency = clearCutoff;
    }

    public override void SetActive(bool active)
    {
        targetCutoff = active
            ? muffledCutoff
            : clearCutoff;
    }

    private void Update()
    {
        lowPassFilter.cutoffFrequency = Mathf.MoveTowards(
            lowPassFilter.cutoffFrequency,
            targetCutoff,
            transitionSpeed * Time.deltaTime
        );
    }




}
