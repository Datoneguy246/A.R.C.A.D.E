using UnityEngine;

[CreateAssetMenu(fileName = "ComponentData", menuName = "SO/ComponentData")]
public class ComponentData : ScriptableObject
{
    public GameObject prefab;
    public float price;

    [Header("Potential Connections")]
    public bool top;
    public bool bottom;
    public bool left;
    public bool right;
}
