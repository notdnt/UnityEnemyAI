using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    //Variables(переменные)

    /* get - геттер, можно получать информацию в любом скрипте
       private set - сеттер, можно изменять информацию, НО только в скрипте Enemy
     */
    public int FacingDirection { get; private set; } = 1;

    //Components
    public Rigidbody2D RB { get; private set; }
    public Animator Anim {  get; private set; }

    public EnemyConfig Config;
    public Enemy_Senses Senses { get; private set; }
    public Enemy_Combat Combat { get; private set; }
    public StateMachine StateMachine{ get; private set; }

    // Awake - специальный метод Unity. Запускается до метода Start
    // Здесь происходит инициализация всего врага
    private void Awake()
    {
        RB = GetComponent<Rigidbody2D>();
        Anim = GetComponent<Animator>();
        StateMachine = new StateMachine();
        Senses = GetComponent<Enemy_Senses>();
        Combat = GetComponent<Enemy_Combat>();
    }
    public void Start()
    {
        StateMachine.Initialize(new PatrolState(this));
    }
    private void Update() => StateMachine.CurrentState?.Update(); // StateMachine - объект, который управляет состоянием врага. Методу Update необходимо менять то состояние врага, в котором он находиться

    private void FixedUpdate() => StateMachine.CurrentState?.FixedUpdate();

    public void OnAnimationFinished() => StateMachine.CurrentState?.OnAnimationFinished();
    public void FaceTarget(Transform target)
    {
        float offset = target.position.x - transform.position.x;

        int direction = offset > 0 ? 1 : -1;
        if (direction != FacingDirection)
            Flip();
    }
    public void Flip()
    {
        FacingDirection *= -1;

        Vector3 scale = transform.localScale;
        scale.x = FacingDirection;
        transform.localScale = scale;
    }
}
