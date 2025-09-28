using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class ConnectorSlot : MonoBehaviour
{
    public enum Direction
    {
        UP,
        DOWN,
        LEFT,
        RIGHT
    }
    [SerializeField] private Direction dir;

    [Header("Sprites")]
    [SerializeField] private Sprite active;
    [SerializeField] private Sprite inactive;

    private Crate thisComponent; // Only crate can have connectors
    private SpriteRenderer spr;
    private bool isActive;

    public bool hasRightToExist = true;

    private BaseShipComponent addedComponent;

    void Awake()
    {
        thisComponent = transform.parent.parent.GetComponent<Crate>();
        spr = GetComponent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<ConnectorSlot>() && collision.GetComponent<ConnectorSlot>().spr.enabled)
        {
            if (collision.GetComponent<ConnectorSlot>().dir > dir)
            {
                hasRightToExist = true;
            }
            else
            {
                hasRightToExist = false;
            }
            spr.enabled = hasRightToExist;
        }
        // else if (addedComponent == null)
        // {
        //     spr.enabled = false;
        // }
    }

    // void OnTriggerExit2D(Collider2D collision)
    // {
    //     if (collision.GetComponent<ConnectorSlot>())
    //         hasRightToExist = true;
        
    //     if (addedComponent == null)
    //         spr.enabled = hasRightToExist;
    // }

    private bool IsMouseOver()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
        return hit.collider != null && hit.collider.gameObject == gameObject;
    }

    void Update()
    {
        Vector3 p = transform.position;
        p.z = spr.enabled ? 0.1f : 0.2f;
        transform.position = p;
    }

    void OnClick()
    {
        if (IsMouseOver() && GameManager.isCreating())
        {
            CreateObject();
        }
    }

    void CreateObject()
    {
        ComponentData c = GameManager.GetSelectedComponent();
        if (!isActive || !spr.enabled || !GameManager.HasMoney(-c.price))
            return;

        GameObject newComponentGO = Instantiate(c.prefab, transform.parent.parent.parent);
        newComponentGO.transform.position = transform.position;
        newComponentGO.GetComponentInChildren<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        BaseShipComponent newComponent = newComponentGO.GetComponentInChildren<BaseShipComponent>();
        newComponent.AssignConnectorSlot(this);

        GameManager.AlterFunds(-c.price);

        // Check if this is a joint crate (special adding)
        if (newComponentGO.GetComponent<JointCrate>() != null)
        {
            newComponentGO.GetComponent<JointCrate>().SetParentCrate(thisComponent);

            // Add slots for crate
            Instantiate(Resources.Load<GameObject>("SLOTS"), newComponentGO.transform);
            Activate(isActive);
        }
        else if (newComponentGO.GetComponent<Thruster>() != null)
        {
            Thruster t = newComponentGO.GetComponent<Thruster>();
            Thruster.ThrusterSide side = Thruster.ThrusterSide.UNDEFINED;
            switch (dir)
            {
                case Direction.UP:
                    newComponentGO.transform.eulerAngles = Vector3.forward * 180f;
                    side = Thruster.ThrusterSide.TOP;
                    break;
                case Direction.DOWN:
                    side = Thruster.ThrusterSide.BOTTOM;
                    break;
                case Direction.LEFT:
                    newComponentGO.transform.eulerAngles = Vector3.forward * -90f;
                    side = Thruster.ThrusterSide.LEFT;
                    break;
                case Direction.RIGHT:
                    newComponentGO.transform.eulerAngles = Vector3.forward * 90f;
                    side = Thruster.ThrusterSide.RIGHT;
                    break;
            }
            t.SetSide(side);

            Vector2 direction = (thisComponent.transform.position - newComponentGO.transform.position).normalized;
            newComponentGO.transform.position += (Vector3)(direction * 0.25f);

            newComponent.AddConnectedComponent(thisComponent);
            thisComponent.AddConnectedComponent(newComponent);

            t.InitJoint();
            // newComponentGO.transform.parent = thisComponent.gameObject.transform;
        }
        else
        {
            newComponent.AddConnectedComponent(thisComponent);
            thisComponent.AddConnectedComponent(newComponent);
        }

        // Disable this
        addedComponent = newComponent;
        spr.enabled = false;
    }

    public void DeleteObject()
    {
        spr = GetComponent<SpriteRenderer>();
        spr.enabled = hasRightToExist;
        thisComponent.RemoveConnectedComponent(addedComponent);
        Destroy(addedComponent.gameObject);
    }

    public static void Activate(bool isActive)
    {
        foreach (ConnectorSlot s in FindObjectsByType<ConnectorSlot>(FindObjectsSortMode.None))
        {
            ComponentData c = GameManager.GetSelectedComponent();
            if (c == null)
            {
                s.isActive = false;
            }
            else if ((c.top && s.dir == Direction.UP) ||
                    (c.bottom && s.dir == Direction.DOWN) ||
                    (c.left && s.dir == Direction.LEFT) ||
                    (c.right && s.dir == Direction.RIGHT))
            {
                s.isActive = isActive;
            }
            else
            {
                s.isActive = false;
            }

            s.spr.sprite = s.isActive ? s.active : s.inactive;
        }
    }
}
