using Fusion;
using UnityEngine;

public class Pushable : NetworkBehaviour
{
    public void RequestControl()
    {
        if (!Object.HasStateAuthority)
            Object.RequestStateAuthority();
    }
}
