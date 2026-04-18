using UnityEngine;
// этот класс - базовый шаблон всех состояний врага. Он сам не является состоянием, он инструкция
public abstract class State
{
    protected Rigidbody2D rb; // protected - видит этот класс + наследники

    protected EnemyConfig config;

    protected Animator anim;

    protected virtual string AnimBoolName => null;

    protected Enemy_Senses senses;

    protected Enemy_Combat combat;

    protected StateMachine stateMachine;

    protected Enemy enemy;
    protected State(Enemy enemy)  // конструктор
    {
        rb = enemy.RB;
        anim = enemy.Anim;
        config = enemy.Config;
        senses = enemy.Senses;
        combat = enemy.Combat;
        stateMachine = enemy.StateMachine;
        this.enemy = enemy;
    }
    public virtual void Enter() 
    {
        if (!string.IsNullOrEmpty(AnimBoolName))
        {
            anim.SetBool(AnimBoolName, true);
        }
    }

    public virtual void Update() { }

    public virtual void FixedUpdate() { }

    public virtual void OnAnimationFinished() { }

    public virtual void Exit() 
    {
        if (!string.IsNullOrEmpty(AnimBoolName))
        {
            anim.SetBool(AnimBoolName, false);
        }
    }
}
