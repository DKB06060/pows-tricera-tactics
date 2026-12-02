using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

[CreateAssetMenu(fileName = "Pow", menuName = "Pow/Create New Pow")]
public class PowBase : ScriptableObject
{
    [Header("Basic Attributes")]
    [SerializeField] string powName;
    [TextArea][SerializeField] string description;
    [Header("Sprites")]
    [SerializeField] Sprite frontSprite;
    [SerializeField] Sprite backSprite;
    [Header("Types")]
    [SerializeField] PowType type;
    [Header("Stats")]
    [SerializeField] int maxHp;
    [SerializeField] int attack;
    [SerializeField] int defence;
    [SerializeField] int speed;
    [Header("Moves")]
    [SerializeField] List<LearnableMoves> learnableMoves;

    public string Name { get { return powName; } }
    public string Description { get { return description; } }
    public Sprite FrontSprite { get { return frontSprite; } }
    public Sprite BackSprite { get { return backSprite; } }
    public PowType Type { get { return type; } }
    public int MaxHp { get { return maxHp; } }
    public int Attack { get { return attack; } }
    public int Defence { get { return defence; } }
    public int Speed { get { return speed; } }
    public List<LearnableMoves> LearnableMoves { get { return learnableMoves; } }
}

[System.Serializable]
public class LearnableMoves
{
    [SerializeField] MoveBase moveBase;
    [SerializeField] int level;

    public MoveBase Base { get { return moveBase; } }
    public int Level { get { return level; } }
}

public enum PowType
{
    None,
    Normal,
    Fire,
    Water,
    Electric,
    Grass,
    Ice,
    Ground,
    Ghost,
    Dragon,
    Fairy
}

public class TypeChart
{
    // Columns: Normal, Fire, Water, Electric, Grass, Ice, Ground, Ghost, Dragon, Fairy
    static float[][] chart =
    {
        /*Normal*/   new float[] { 1f,   1f,   1f,   1f,   1f,   1f,   1f,   0f,   1f,   1f },
        /*Fire*/     new float[] { 1f,   0.5f, 0.5f, 1f,   2f,   2f,   1f,   1f,   0.5f, 1f },
        /*Water*/    new float[] { 1f,   2f,   0.5f, 1f,   0.5f, 1f,   2f,   1f,   0.5f, 1f },
        /*Electric*/ new float[] { 1f,   1f,   2f,   0.5f, 0.5f, 1f,   0f,   1f,   0.5f, 1f },
        /*Grass*/    new float[] { 1f,   0.5f, 2f,   1f,   0.5f, 1f,   2f,   1f,   0.5f, 1f },
        /*Ice*/      new float[] { 1f,   0.5f, 0.5f, 1f,   2f,   0.5f, 2f,   1f,   2f,   1f },
        /*Ground*/   new float[] { 1f,   2f,   1f,   2f,   0.5f, 1f,   1f,   1f,   1f,   1f },
        /*Ghost*/    new float[] { 0f,   1f,   1f,   1f,   1f,   1f,   1f,   2f,   1f,   1f },
        /*Dragon*/   new float[] { 1f,   1f,   1f,   1f,   1f,   1f,   1f,   1f,   2f,   0f },
        /*Fairy*/    new float[] { 1f,   0.5f, 1f,   1f,   1f,   1f,   1f,   1f,   2f,   1f }
    };

    public static float GetEffectivity(PowType attackType, PowType defenceType)
    {
        if (attackType == PowType.None || defenceType == PowType.None)
        {
            return 1f;
        }

        int row = (int)attackType - 1;
        int col = (int)defenceType - 1;

        if (row < 0 || row >= chart.Length || col < 0 || col >= chart[row].Length)
        {
            Debug.LogWarning($"TypeChart index out of range for {attackType} vs {defenceType}");
            return 1f;
        }

        return chart[row][col];
    }
}