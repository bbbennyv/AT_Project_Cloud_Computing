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

            if (listener != null)
                listenerPoint = listener.transform;
            else
                listenerPoint = transform;
        }
    }

    private void Update()
    {
        checkTimer += Time.deltaTime;

        if(checkTimer >= checkInterval)
        {
            checkTimer = 0;
            CheckNearbyVoices();
        }
    }

    private void CheckNearbyVoices()
    {
        Vector3 origin = listenerPoint.position;

        foreach (VoiceOcculsionTarget target in VoiceOcculsionTarget.ActiveTargets)
        {
            if (target == null)
                continue;

            if (target.IsLocalPlayer)
                continue;

            Vector3 destination = target.raycastPoint.position;
            Vector3 direction = destination - origin;

            float distance = direction.magnitude;

            if (distance <= 0f)
                continue;

            bool blocked = Physics.Raycast(
                origin,
                direction.normalized,
                distance,
                occlusionLayer,
                QueryTriggerInteraction.Ignore
            );

            target.SetOcculded(blocked);

            Debug.DrawLine(
                origin,
                destination,
                blocked ? Color.red : Color.green,
                checkInterval
            );
        }
    }
}
