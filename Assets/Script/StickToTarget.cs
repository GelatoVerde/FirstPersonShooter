using UnityEngine;

public class StickToTarget : MonoBehaviour
{
    private Transform target;
    private Vector3 offsetPos;
    private Quaternion offsetRot;

    public void AttachTo(Transform newTarget)
    {
        target = newTarget;
        
        // Calcola la distanza e la rotazione iniziale rispetto al nemico
        offsetPos = target.InverseTransformPoint(transform.position);
        offsetRot = Quaternion.Inverse(target.rotation) * transform.rotation;
    }

    void LateUpdate()
    {
        if (target != null)
        {
            // Segue il bersaglio copiando SOLO posizione e rotazione, ignorando la scala!
            transform.position = target.TransformPoint(offsetPos);
            transform.rotation = target.rotation * offsetRot;
        }
        else
        {
            // Se il nemico muore e viene distrutto, distruggiamo anche l'impatto
            Destroy(gameObject);
        }
    }
}