using System.Collections.Generic;
using UnityEngine;

public abstract class VoiceEffect : MonoBehaviour
{
    private readonly HashSet<object> activeSources = new();

    public bool IsActive => activeSources.Count > 0;

    public void SetActive(object source, bool active)
    {
        if (source == null)
            return;

        bool wasActive = IsActive;

        if (active)
            activeSources.Add(source);
        else
            activeSources.Remove(source);

        if (wasActive != IsActive)
            OnActivationChanged(IsActive);
    }

    protected abstract void OnActivationChanged(bool active);

}
