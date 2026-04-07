using UnityEngine;

public class StickToTarget : MonoBehaviour
{
    private Transform target;
    private Vector3 offsetPos;
    private Quaternion offsetRot;

    public void AttachTo(Transform newTarget)
    {
        target = newTarget;
        
        offsetPos = target.InverseTransformPoint(transform.position);
        offsetRot = Quaternion.Inverse(target.rotation) * transform.rotation;
    }

    void LateUpdate()
    {
        if (target != null)
        {
            transform.position = target.TransformPoint(offsetPos);
            transform.rotation = target.rotation * offsetRot;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}