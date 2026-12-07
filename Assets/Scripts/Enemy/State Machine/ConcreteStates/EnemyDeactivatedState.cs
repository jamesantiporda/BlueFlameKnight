using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDeactivatedState : EnemyState
{
    public EnemyDeactivatedState(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {

    }

    public override void AnimationTriggerEvent(Enemy.AnimationTriggerType triggerType)
    {
        base.AnimationTriggerEvent(triggerType);
    }

    public override void EnterState()
    {
        base.EnterState();

        if (enemy.logStateTransitions)
            Debug.Log("Deactivated State");
    }

    public override void ExitState()
    {
        base.ExitState();
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();

        if (enemy.isActivated)
        {
            if (enemy.hasOpeningAttack)
            {
                enemy.CurrentAttack = enemy.AttackSelector.ReturnAttackAtIndex(enemy.openingAttackIndex);
                enemy.StateMachine.ChangeState(enemy.AttackState);
            }
            else
                enemy.StateMachine.ChangeState(enemy.IdleState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
