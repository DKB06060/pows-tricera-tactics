using UnityEngine;

[CreateAssetMenu(fileName = "Move", menuName = "Pow/Create New Move")]
public class MoveBase : ScriptableObject
{
    [SerializeField] string name;
    [TextArea][SerializeField] string description;
    [SerializeField] PowType type;
    [SerializeField] int power;
    [SerializeField] int accuracy;
    [SerializeField] int pp;

    public string Name { get { return name; } }
    public string Description { get { return description; } }
    public PowType Type { get { return type; } }
    public int Power { get { return power; } }
    public int Accuracy { get { return accuracy; } }
    public int PP { get { return pp; } }
}