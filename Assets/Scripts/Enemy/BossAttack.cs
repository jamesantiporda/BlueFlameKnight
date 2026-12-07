using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Boss/Attack")]
public class BossAttack : ScriptableObject
{
    public int attackNo;
    public float cooldown = 4f;
    public float restTime = 0f;
    public float baseWeight = 1f;

    public bool hasFollowUp;
    public int followUpId;

    [Range(0.0f, 1.0f)] public float followUpChance = 1f;

    [SerializeReference] public List<AttackCondition> conditions = new List<AttackCondition>();
    [SerializeReference] public List<WeightModifier> modifiers = new List<WeightModifier>();
}