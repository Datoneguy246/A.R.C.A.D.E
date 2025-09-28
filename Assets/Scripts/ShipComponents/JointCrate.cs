using UnityEngine;

[RequireComponent(typeof(FixedJoint2D))]
public class JointCrate : Crate
{
    public Crate DEBUG_CommandCrate;
    private FixedJoint2D joint;

    void OnEnable()
    {
        joint = GetComponent<FixedJoint2D>();
        if (DEBUG_CommandCrate != null)
            SetParentCrate(DEBUG_CommandCrate);
    }

    // The crate this crate will be jointed to
    public void SetParentCrate(Crate p)
    {
        joint.connectedBody = p.GetRigidbody2D();
        AddConnectedComponent(p);
        p.AddConnectedComponent(this);
    }
}
