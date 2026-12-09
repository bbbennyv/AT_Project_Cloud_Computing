using UnityEngine;

public class TunnelTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        VoiceEffectManager manager = other.GetComponent<VoiceEffectManager>();
        if (manager == null || manager.IsLocalPlayer)
            return;

        manager.SetEffect<TunnelEffect>(this, true);

    }


    private void OnTriggerExit(Collider other)
    {
        VoiceEffectManager manager = other.GetComponent<VoiceEffectManager>();
        if (manager == null || manager.IsLocalPlayer)
            return;

        manager.SetEffect<TunnelEffect>(this, false);
    }
}
