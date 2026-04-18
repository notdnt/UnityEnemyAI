using UnityEngine;

public class ChaseState : State
{
    private Transform target;
    protected override string AnimBoolName => "IsRunning";
    public ChaseState(Enemy enemy) : base(enemy) { }

    public override void FixedUpdate()
    {
        //1. Check for a target
        target = senses.GetChaseTarger();

        if(!target)
        {
            stateMachine.ChangeState(new PatrolState(enemy));
            return;
        }

        enemy.FaceTarget(target);

        //2. Check if we can attack
        if(senses.IsInMeleeRange(target) && combat.CanMelleAttack())
        {
            stateMachine.ChangeState(new MeleeAttackState(enemy));
            return;
        }
        //3. Check if we have reached our target
        float distance = Mathf.Abs(target.position.x - enemy.transform.position.x);
        if(distance <= config.turnThreshhold)
        {
            stateMachine.ChangeState(new IdleState(enemy));
            return;
        }

        //4. Check for obstacles
        if(senses.IsAtCliff() || senses.IsHittingWall())
        {
            stateMachine.ChangeState(new IdleState(enemy));
            return;
        }

        //5. Move toward the target
        rb.linearVelocity = new Vector2(config.chaseSpeed * enemy.FacingDirection, rb.linearVelocity.y);
    }

    public override void Exit()
    {
        base.Exit();
        rb.linearVelocity = Vector2.zero;
    }
}
