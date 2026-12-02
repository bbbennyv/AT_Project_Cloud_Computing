using Fusion;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioLowPassFilter))]
public class VoiceOcculsionTarget : MonoBehaviour
{
    public static readonly List<VoiceOcculsionTarget> ActiveTargets = new();

    [Header("Voice Source")]
    public Transform raycastPoint;

    [Header("Muffling")]
    public AudioLowPassFilter LP_filter;
    [SerializeField] private float clearCutoff = 22000f;
    [SerializeField] private float muffledCutoff = 1200f;
    [SerializeField] private float transitionSpeed = 5000f;

    private NetworkObject networkObject;
    private bool isOccluded;
    private float targetCutoff;

    public bool IsLocalPlayer => networkObject != null && networkObject.HasStateAuthority;

    private void Awake()
    {
        if (raycastPoint == null)
            raycastPoint = transform;

        if(LP_filter == null)
            LP_filter = GetComponent<AudioLowPassFilter>();

        networkObject = GetComponentInParent<NetworkObject>();

        targetCutoff = clearCutoff;
        LP_filter.cutoffFrequency = clearCutoff;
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

    private void Update()
    {
        targetCutoff = isOccluded ? muffledCutoff : clearCutoff;

        LP_filter.cutoffFrequency = Mathf.MoveTowards(
            LP_filter.cutoffFrequency,
            targetCutoff,
            transitionSpeed * Time.deltaTime
        );
    }

    public void SetOcculded(bool occ)
    {
        isOccluded = occ;
    }

}
