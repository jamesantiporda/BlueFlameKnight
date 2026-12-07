using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DamageCounterCondition : AttackCondition
{
    public int damageCountThreshold = 0;

    public override bool IsMet(AttackContext ctx) => ctx.damageCount >= damageCountThreshold;
}
