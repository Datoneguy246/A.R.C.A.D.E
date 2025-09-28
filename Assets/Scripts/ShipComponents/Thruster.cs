using UnityEngine;
using UnityEngine.InputSystem;

public class Thruster : BaseShipComponent
{
    public enum ThrusterSide
    {
        UNDEFINED, // Nah fam
        TOP, // on top of crate, downwards force with S
        BOTTOM, // on bottom of crate, upwards force with W
        LEFT, // on left of crate, right force with D
        RIGHT // on right of crate, left force with A
    }
    private ThrusterSide side = ThrusterSide.UNDEFINED;
    private Joint2D joint;

    [Header("Physics")]
    [SerializeField] private float thrustForce = 10f;
    private bool applyingForce = false;

    [Header("Graphics")]
    [SerializeField] private Sprite off;
    [SerializeField] private Sprite on;
    [SerializeField] private Sprite off_d;
    [SerializeField] private Sprite on_d;
    private SpriteRenderer spr;
    private ParticleSystem particles;
    private AudioSource sfx;

    public void SetSide(ThrusterSide s)
    {
        side = s;
    }

    private Vector2 NormalizedSideVector()
    {
        switch (side)
        {
            case ThrusterSide.TOP:
                return Vector2.down;
            case ThrusterSide.BOTTOM:
                return Vector2.up;
            case ThrusterSide.LEFT:
                return Vector2.right;
            case ThrusterSide.RIGHT:
                return Vector2.left;
            case ThrusterSide.UNDEFINED:
                Debug.LogError(gameObject.name + ": Thruster has undefined side!");
                break;
        }
        return Vector2.zero;
    }

    void Start()
    {
        SetPhysicsType(ComponentPhysicsType.NAILED);
        spr = GetComponent<SpriteRenderer>();
        spr.sprite = off;
        particles = GetComponentInChildren<ParticleSystem>();
        sfx = GetComponent<AudioSource>();
    }

    public void InitJoint()
    {
        // Setup joint. There should only be one connection on this body
        joint = gameObject.AddComponent<RelativeJoint2D>();
        // joint.dampingRatio = 1;
        // joint.frequency = 0;
        joint.connectedBody = GetConnectedComponents()[0].GetRigidbody2D();
        // rb.freezeRotation = true;
    }

    void FixedUpdate()
    {
        spr.sprite = applyingForce ? (health == 2 ? on : on_d) : (health == 2 ? off : off_d);
        if (applyingForce)
        {
            if (!sfx.isPlaying) sfx.Play();
            particles.Play();
            Vector2 dir = (transform.position - joint.connectedBody.transform.position).normalized;
            rb.AddForce(-dir * thrustForce, ForceMode2D.Force);
        }
        else
        {
            if (sfx.isPlaying) sfx.Stop();
            particles.Stop();
        }
    }

    // Input handler
    void OnMove(InputValue val)
    {
        if (!isConnectedToCommand(new System.Collections.Generic.Stack<BaseShipComponent>()))
            return;
            
        // Extract input
        Vector2 input = val.Get<Vector2>();

        // Check if this thruster should be used
        bool b = input == NormalizedSideVector();
        applyingForce = b;
    }
}
