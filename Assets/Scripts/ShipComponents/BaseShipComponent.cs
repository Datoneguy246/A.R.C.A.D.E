using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public abstract class BaseShipComponent : MonoBehaviour
{
    [SerializeField] private ComponentData data;
    protected int health = 2;
    [SerializeField] private Sprite damagedVariant;
    [SerializeField] private GameObject destroyDecal;

    // There are two types of components when looking at the physics
    public enum ComponentPhysicsType
    {
        UNDEFINED,
        NAILED, // directly attached to a component
        STRING // attached by a spring joint. affects rotational torque
    }
    private ComponentPhysicsType thisPhysicsType = ComponentPhysicsType.UNDEFINED;

    protected void SetPhysicsType(ComponentPhysicsType t)
    {
        thisPhysicsType = t;
    }

    public ComponentPhysicsType GetPhysicsType()
    {
        return thisPhysicsType;
    }

    // Components on this gameObject
    protected Rigidbody2D rb;
    private ConnectorSlot cs;

    // Get components
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        GetComponent<SpriteRenderer>().material = new Material(Resources.Load<Material>("ShipComponentMat"));
    }

    public Rigidbody2D GetRigidbody2D()
    {
        return rb;
    }

    // Attached Components
    private List<BaseShipComponent> connections = new List<BaseShipComponent>();

    public void AddConnectedComponent(BaseShipComponent c)
    {
        connections.Add(c);
    }

    public void RemoveConnectedComponent(BaseShipComponent c)
    {
        connections.Remove(c);
    }

    public List<BaseShipComponent> GetConnectedComponents()
    {
        return new List<BaseShipComponent>(connections);
    }

    public void AssignConnectorSlot(ConnectorSlot cs)
    {
        this.cs = cs;
    }

    void OnDrawGizmosSelected()
    {
        // Show all connections
        Gizmos.color = Color.red;
        foreach (BaseShipComponent c in connections)
        {
            Gizmos.DrawLine(transform.position, c.transform.position);
            Gizmos.DrawSphere(c.transform.position, 0.15f);
        }
    }

    protected bool IsMouseOver()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
        return hit.collider != null && hit.collider.gameObject == gameObject;
    }

    void OnClick()
    {
        if (!IsMouseOver() || gameObject.CompareTag("CommandCrate"))
            return;

        if (GameManager.GetGameState() == GameManager.GameState.BUILDING && !GameManager.isCreating())
        {
            GameManager.AlterFunds(data.price);

            // Delete this
            if (cs != null)
            {
                cs.DeleteObject();
                cs = null;
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }

    bool canBeDamaged = true;
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle") && canBeDamaged)
        {
            // Take damage
            health--;
            AudioManager.Play("Damage_Dealt", 1, 1, false);
            if (damagedVariant != null)
                GetComponent<SpriteRenderer>().sprite = damagedVariant;

            if (health <= 0)
            {
                if (gameObject.CompareTag("CommandCrate"))
                {
                    AudioManager.Play("Player_Death", 1, 1, false);
                    GameManager.EndRun();
                }
                    
                DestroyThisComponent();
            }
            else
            {               
                StartCoroutine(IFrames()); 
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Coin")
        {
            Destroy(collision.gameObject);
            GameManager.AddCoin();
        }
    }

    void DestroyThisComponent()
    {
        // Destroy this part
        if (destroyDecal != null)
            Instantiate(destroyDecal, transform.position, Quaternion.identity);
        foreach (BaseShipComponent connection in connections)
        {
            connection.RemoveConnectedComponent(this);
            if (gameObject.CompareTag("CommandCrate"))
                connection.DestroyThisComponent();
        }
        Destroy(gameObject);
    }

    public bool isConnectedToCommand(Stack<BaseShipComponent> searched)
    {
        searched.Push(this);
        if (gameObject.CompareTag("CommandCrate"))
            return true;

        foreach (BaseShipComponent connection in connections)
        {
            if (connection == null)
            {
                RemoveConnectedComponent(connection);
                continue;
            }

            if (searched.Contains(connection))
                continue;

            if (connection.isConnectedToCommand(searched))
                return true;
        }

        return false;
    }

    IEnumerator IFrames()
    {
        Physics2D.IgnoreLayerCollision(0, 6, true);
        canBeDamaged = false;
        for (int i = 0; i < 10; i++)
        {
            GetComponent<SpriteRenderer>().material.SetInt("_Flash", i % 2);
            yield return new WaitForSeconds(0.2f);
        }
        GetComponent<SpriteRenderer>().material.SetInt("_Flash", 0);
        canBeDamaged = true;
        Physics2D.IgnoreLayerCollision(0, 6, false);
    }
}
