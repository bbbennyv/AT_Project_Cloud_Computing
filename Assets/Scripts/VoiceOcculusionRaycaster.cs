using UnityEngine;

public class VoiceOcculusionRaycaster : MonoBehaviour
{
    [Header("Listener")]
    [SerializeField] private Transform listenerPoint;

    [Header("Raycasting")]
    [SerializeField] private LayerMask occlusionLayer;
    [SerializeField] private float checkInterval = 0.1f;

    private float checkTimer;

    private void Awake()
    {
        if (listenerPoint == null)
        {
            AudioListener listener = GetComponent<AudioListener>();

            listenerPoint = listener != null
                ? listener.transform
                : transform;
        }
    }

    private void Update()
    {
        checkTimer += Time.deltaTime;

        if (checkTimer < checkInterval)
            return;

        checkTimer = 0f;

        CheckNearbyVoices();
    }

    private void CheckNearbyVoices()
    {
        Vector3 origin = listenerPoint.position;

        foreach (VoiceEffectManager target in
                 VoiceEffectManager.ActiveTargets)
        {
            if (target == null || target.IsLocalPlayer)
                continue;

            Vector3 destination = target.VoicePoint.position;
            Vector3 direction = destination - origin;

            float distance = direction.magnitude;

            if (distance <= 0f)
                continue;

            bool blocked = Physics.Raycast(
                origin,
                direction / distance,
                distance,
                occlusionLayer,
                QueryTriggerInteraction.Ignore
            );

            target.SetEffect<LowPassMuffleEffect>(this, blocked);
            target.SetEffect<VolumeEffect>(this, blocked);

        }
    }
}
