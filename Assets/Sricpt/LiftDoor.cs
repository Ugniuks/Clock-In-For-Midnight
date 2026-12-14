using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class LiftDoor : MonoBehaviour
{
    public XRSimpleInteractable handle;
    public Vector3 axis = Vector3.up;   // hinge axis, flip to -up if it opens the wrong way
    public float maxAngle = 90f;

    Transform hand;
    Vector3 restDir;

    void Awake()
    {
        restDir = Flat(handle.transform.position);
        handle.selectEntered.AddListener(args => hand = args.interactorObject.transform);
        handle.selectExited.AddListener(args => hand = null);
    }

    void Update()
    {
        if (hand == null) return;
        float angle = Vector3.SignedAngle(restDir, Flat(hand.position), axis);
        transform.localRotation = Quaternion.AngleAxis(Mathf.Clamp(angle, 0f, maxAngle), axis);
    }

    // direction from the hinge to a point, in the parent's space, flattened onto the swing plane
    Vector3 Flat(Vector3 worldPoint)
    {
        Vector3 local = transform.parent.InverseTransformPoint(worldPoint) - transform.localPosition;
        return Vector3.ProjectOnPlane(local, axis);
    }
}