using UnityEngine;
using Fusion;
public class Push : NetworkBehaviour
{
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (!HasStateAuthority) return;
        var box = hit.collider.gameObject.GetComponent<Pushable>();
        if (box == null) return;

        if (!box.Object.HasStateAuthority)
        {
            box.RequestControl();
            return;
        }

        if(hit.rigidbody != null)
        {
            hit.rigidbody.AddForce(hit.moveDirection * 5f, ForceMode.Impulse);
        }


    }

}
