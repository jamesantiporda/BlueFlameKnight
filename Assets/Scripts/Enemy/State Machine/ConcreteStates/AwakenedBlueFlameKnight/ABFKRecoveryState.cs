using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ABFKRecoveryState : EnemyRecoveryState
{
    private const float ROTATION_THRESHOLD = 10f;

    private Transform _playerTransform;
    private Vector3 _direction;
    private float _lookSpeed;
    private BossAttack _backswingAttack;

    public ABFKRecoveryState(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        _playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        _backswingAttack = enemy.AttackSelector.ReturnAttackAtIndex(enemy.backswingAttackIndex);
    }

    public override void AnimationTriggerEvent(Enemy.AnimationTriggerType triggerType)
    {
        base.AnimationTriggerEvent(triggerType);
    }

    public override void EnterState()
    {
        base.EnterState();

        enemy.MoveEnemy(Vector3.zero);

        Vector3 targetPosition = new Vector3(_playerTransform.position.x, 0f, _playerTransform.position.z);

        Vector3 moveDirection = (targetPosition - enemy.transform.position);

        moveDirection = new Vector3(moveDirection.x, 0.0f, moveDirection.z);

        float dotProduct = Vector3.Dot(enemy.transform.forward, moveDirection);

        float angleToPlayer = Vector3.SignedAngle(enemy.transform.forward, moveDirection, Vector3.up);

        if (angleToPlayer > ROTATION_THRESHOLD)
        {
            // Target is to the right (head rotates clockwise when viewed from above).
            enemy.SetAnimationTrigger("TurnRight");
        }
        else if (angleToPlayer < ROTATION_THRESHOLD)
        {
            // Target is to the left (lead rotates counter-clockwise when viewed from above).
            enemy.SetAnimationTrigger("TurnLeft");
        }

        // Backswing check
        if (_backswingAttack != null && dotProduct < 0f)
        {
            var ctx = AttackContext.Build(enemy, _playerTransform);

            bool valid = true;
            foreach (var condition in _backswingAttack.conditions)
            {
                if (condition == null) continue;
                if (!condition.IsMet(ctx)) { valid = false; break; }
            }

            if (valid)
            {
                enemy.ResetAnimationTriggers();

                enemy.animator.CrossFade("Idle", 0f, 0, 0f);

                enemy.CurrentAttack = enemy.AttackSelector.ReturnAttackAtIndex(enemy.backswingAttackIndex);
                enemy.StateMachine.ChangeState(enemy.AttackState);
            }
        }

        //enemy.RotateEnemy(moveDirection, 5f);

    }

    public override void ExitState()
    {
        base.ExitState();
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();

        Vector3 targetPosition = new Vector3(_playerTransform.position.x, 0f, _playerTransform.position.z);

        Vector3 moveDirection = (targetPosition - enemy.transform.position).normalized;

        float dotProduct = Vector3.Dot(enemy.transform.forward, moveDirection);

        enemy.RotateEnemy(moveDirection, 4f);

        if (dotProduct >= 0.75f)
        {
            // Target is straight ahead.
            enemy.StateMachine.ChangeState(enemy.ReadyState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
