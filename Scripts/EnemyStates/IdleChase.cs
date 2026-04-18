using UnityEngine;

public class IdleState : State
{
    private Transform target;
    protected override string AnimBoolName => "IsIdling";
    public IdleState(Enemy enemy) : base(enemy) { }

    public override void Enter()
    {
        base.Enter();
        rb.linearVelocity = Vector2.zero;
    }

    public override void FixedUpdate()
    {
        //1.  Check for target
        target = senses.GetChaseTarger();

        if (!target)
        {
            stateMachine.ChangeState(new PatrolState(enemy));
            return;
        }

        enemy.FaceTarget(target);

        //2. Check if we can attack
        if (senses.IsInMeleeRange(target) && combat.CanMelleAttack())
        {
            stateMachine.ChangeState(new MeleeAttackState(enemy));
            return;
        }

        //3. Check if we have reached out target
        float distance = Mathf.Abs(target.position.x - enemy.transform.position.x);
        if (distance <= config.turnThreshhold)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        //4. Check for obstacles
        if (senses.IsAtCliff() || senses.IsHittingWall())
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        //5. We HAVE a target, we have NOT reached if, there are NO obstacles
        stateMachine.ChangeState(new ChaseState(enemy));
    }

}
