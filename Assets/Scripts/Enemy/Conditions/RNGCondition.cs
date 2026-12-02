using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RNGCondition : AttackCondition
{
    [SerializeField, Range(0.0f, 1.0f)]
    public float percentage = 0.5f;

    public override bool IsMet(AttackContext ctx)
    {
        float random_float = UnityEngine.Random.Range(0.0f, 1.0f);

        return random_float <= percentage;
    }
}
