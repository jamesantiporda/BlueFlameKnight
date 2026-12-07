using itsSALT.FinalCharacterController;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ABFKReadyState : EnemyReadyState
{
    private float _restTimer;
    private float _chaseTimer;
    private float _decisionTimer;
    private Transform _playerTransform;
    private int _decision;
    private PlayerController _playerController;

    private float _speed = 0.75f;

    public ABFKReadyState(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        _playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        _playerController = _playerTransform.GetComponent<PlayerController>();
    }

    public override void AnimationTriggerEvent(Enemy.AnimationTriggerType triggerType)
    {
        base.AnimationTriggerEvent(triggerType);
    }

    public override void EnterState()
    {
        base.EnterState();

        enemy.MoveEnemy(Vector3.zero);

        _decisionTimer = 0.0f;
        _decision = -1;
        _restTimer = enemy.RestTime;

        enemy.SetAnimationTrigger("Idle");
    }

    public override void ExitState()
    {
        base.ExitState();
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();

        if(_restTimer > 0.0f)
        {
            _restTimer -= Time.deltaTime;
        }

        Vector3 targetPosition = new Vector3(_playerTransform.position.x, 0f, _playerTransform.position.z);

        Vector3 targetDirection = (targetPosition - enemy.transform.position).normalized;

        enemy.RotateEnemy(targetDirection, 5f);

        if (_decisionTimer < 0.0f)
        {
            if (_restTimer <= 0.0f)
            {
                // Pick attack

                if (enemy.AttackSelector == null)
                {
                    Debug.LogError("AttackSelector is null on " + enemy.name, enemy);
                    return;
                }

                var ctx = AttackContext.Build(enemy, _playerTransform);

                enemy.CurrentAttack = enemy.AttackSelector.Choose(ctx);

                if (enemy.CurrentAttack == null)
                {
                    // Nothing valid right now: reposition instead of forcing an attack

                    if(enemy.logStateTransitions)
                        Debug.Log("No valid attack, continuing ReadyState");
                }
                else
                {
                    enemy.StateMachine.ChangeState(enemy.AttackState);
                    return;
                }
            }

            enemy.MoveEnemy(Vector3.zero);

            // RETREAT DECISION

            float sqr_distance = (enemy.transform.position - targetPosition).sqrMagnitude;

            if (enemy.damageCounter >= enemy.damageThreshold )
            {
                int retreat_random = Random.Range(0, 4);

                if (retreat_random == 0)
                {
                    enemy.StateMachine.ChangeState(enemy.RetreatState);

                    return;
                }
            }

            _decision = Random.Range(0, 5);

            _decisionTimer = Random.Range(1.0f, 2f);


            // Force walk backwards if player is too close
            if (_decision == 2 && Vector3.Distance(enemy.transform.position, _playerTransform.transform.position) < 1.0f)
            {
                _decision = 3;
            }

            switch (_decision)
            {
                case 0:
                    enemy.SetAnimationTrigger("WalkRight");
                    break;
                case 1:
                    enemy.SetAnimationTrigger("WalkLeft");
                    break;
                case 2:
                    enemy.SetAnimationTrigger("WalkForward");
                    break;
                case 3:
                    enemy.SetAnimationTrigger("WalkBackward");
                    break;
                case 4:
                    enemy.StateMachine.ChangeState(enemy.AttackState);
                    break;
                default:
                    break;
            }
        }
        else
        {
            _decisionTimer -= Time.deltaTime;
        }

        //Debug.Log(_decisionTimer);

        if(!enemy.UsesCharacterController)
        {
            switch (_decision)
            {
                case 0:
                    enemy.MoveEnemy(enemy.transform.right * _speed * enemy.SprintSpeed);
                    break;
                case 1:
                    enemy.MoveEnemy(-enemy.transform.right * _speed * enemy.SprintSpeed);
                    break;
                case 2:
                    enemy.MoveEnemy(enemy.transform.forward * _speed * enemy.SprintSpeed);
                    break;
                case 3:
                    enemy.MoveEnemy(-enemy.transform.forward * _speed * enemy.SprintSpeed);
                    break;
                default:
                    break;
            }
        }

        if (!enemy.IsWithinStrikingDistance)
        {
            _chaseTimer -= Time.deltaTime;

            if (_chaseTimer < 0)
            {
                enemy.ResetAnimationTriggers();
                enemy.StateMachine.ChangeState(enemy.ChaseState);
            }
        }
        else
        {
            _chaseTimer = 0.8f;
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
