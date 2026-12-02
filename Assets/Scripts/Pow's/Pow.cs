using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Pow
{
    public PowBase Base {  get; set; }
    public int Level {  get; set; }
    public int HP {  get; set; }
    public List<Move> Moves {  get; set; }

    public Pow(PowBase pBase, int pLevel)
    {
        Base = pBase;
        Level = pLevel;
        HP = MaxHP;

        Moves = new List<Move>();
        foreach (var move in Base.LearnableMoves)
        {
            if (move.Level <= Level)
            {
                Moves.Add(new Move(move.Base));
            }

            if (Moves.Count >= 4)
            {
                break;
            }
        }
    }

    public int MaxHP
    {
        get
        {
            return Mathf.FloorToInt((Base.MaxHp * Level / 100f) + 10);
        }
    }

    public int Attack
    {
        get
        {
            return Mathf.FloorToInt((Base.Attack * Level / 100f) + 5);
        }
    }

    public int Defence
    {
        get
        {
            return Mathf.FloorToInt((Base.Defence * Level / 100f) + 5);
        }
    }

    public int Speed
    {
        get
        {
            return Mathf.FloorToInt((Base.Speed * Level / 100f) + 5);
        }
    }

    public DamageDetails TakeDamage(Move move, Pow attacker)
    {
        float critical = 1;
        if (Random.value * 100f <= 6.25)
        {
            critical = 2;
        }

        float type = TypeChart.GetEffectivity(move.Base.Type, this.Base.Type);

        var damageDetails = new DamageDetails()
        {
            TypeEffectiveness = type,
            Critical = critical,
            Fainted = false
        };

        float modifiers = Random.Range(0.5f, 1f) * type * critical;
        float a = (2 * attacker.Level + 10) / 250f;
        float d = a * move.Base.Power * ((float)attacker.Attack / Defence) + 2;
        int damage = Mathf.FloorToInt(d * modifiers);

        HP -= damage;
        if (HP <= 0)
        {
            HP = 0;
            damageDetails.Fainted = true;
        }

        return damageDetails;
    }

    public Move GetRandomMove()
    {
        int r = Random.Range(0, Moves.Count);
        return Moves[r];
    }
}

public class DamageDetails
{
    public bool Fainted { get; set; }
    public float Critical { get; set; }
    public float TypeEffectiveness { get; set; }
}