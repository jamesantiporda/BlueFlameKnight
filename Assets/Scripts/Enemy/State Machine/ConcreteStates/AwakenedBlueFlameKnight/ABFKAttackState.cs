using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ABFKAttackState : EnemyAttackState
{
    private float _attackTimer;
    private Transform _playerTransform;
    private float _movementSpeed = 1.75f;

    private bool openerUsed = false;

    public ABFKAttackState(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        _playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    public override void AnimationTriggerEvent(Enemy.AnimationTriggerType triggerType)
    {
        base.AnimationTriggerEvent(triggerType);
    }

    public override void EnterState()
    {
        base.EnterState();

        _attackTimer = 0.0f;
        enemy.MoveEnemy(Vector3.zero);

        if(enemy.CurrentAttack == null)
        {
            Debug.LogError(enemy.name + " has no current attack. Returning to Ready State");
            enemy.StateMachine.ChangeState(enemy.ReadyState);
            return;
        }

        if(enemy.logStateTransitions)
            Debug.Log($"Chose: {(enemy.CurrentAttack == null ? "NOTHING" : enemy.CurrentAttack.name)}");

        enemy.ResetAnimationTriggers();

        enemy.SetAnimationInt("AttackNo", enemy.CurrentAttack.attackNo);
        enemy.SetAnimationTrigger("Attack");
        enemy.IsAttacking = true;
    }

    public override void ExitState()
    {
        if (enemy.CurrentAttack != null)
        {
            enemy.AttackSelector.RegisterUsed(enemy.CurrentAttack);
            enemy.RestTime = enemy.CurrentAttack.restTime;
            enemy.CurrentAttack = null;
        }

        enemy.SetAnimationInt("AttackNo", 0);

        base.ExitState();
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();

        _attackTimer += Time.deltaTime;

        Vector3 targetPosition = new Vector3(_playerTransform.position.x, 0f, _playerTransform.position.z);
        Vector3 moveDirection = (targetPosition - enemy.transform.position).normalized;

        // Running attack
        if (enemy.IsMovingWhileAttacking)
        {
            enemy.MoveEnemy(moveDirection * _movementSpeed / 2 * enemy.SprintSpeed);
        }
        else
        {
            enemy.MoveEnemy(Vector3.zero);
        }

        // Rotate towards player while attacking
        if (enemy.IsTracking)
        {
            enemy.RotateEnemy(moveDirection, enemy.TrackingSpeed);
        }

        if (!enemy.IsAttacking)
        {
            enemy.ResetAttackType();

            if(enemy.CurrentAttack.hasFollowUp)
            {
                enemy.AttackSelector.RegisterUsed(enemy.CurrentAttack);

                float random = Random.Range(0.0f, 1.0f);

                if(random <= enemy.CurrentAttack.followUpChance)
                {
                    enemy.CurrentAttack = enemy.AttackSelector.ReturnAttackAtIndex(enemy.CurrentAttack.followUpId);
                    EnterState();
                }
                else
                {
                    enemy.StateMachine.ChangeState(enemy.RecoveryState);
                }
            }
            else
            {
                enemy.StateMachine.ChangeState(enemy.RecoveryState);
            }
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}