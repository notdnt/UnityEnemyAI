using UnityEngine;

public class Enemy_Senses : MonoBehaviour
{
    //[SerializeField] - атрибут, который позволяет отображать приватные переменные скрипта в инспекторе
    [SerializeField] private Enemy enemy; // скрипт получает информацию к кому он относиться

    [SerializeField] private EnemyConfig config; // получает характеристики(скорость патрулирования, дистанцию обнаружения препятствий и тд)

    [SerializeField] private Transform groundCheck; // где земля

    [SerializeField] private Transform wallCheck; // где препятствие

    [SerializeField] private Transform attackPoint;

    /*проверка на то,есть ли земля впереди
     
     => - короткая запись метода(вместо {})

     Raycast - невидимый луч. Unity выпускает линию и проверяет:"Во что я попал?"
     Визуально:
   Enemy
     ? groundCheck
     ?
     ?  (луч)
    ??????????  ? земля

    символ '!' ставиться для того, чтобы Raycast нашёл НЕ землю

    Vector2.down - (0, -1)
     */
    public bool IsAtCliff() => !Physics2D.Raycast(groundCheck.position, Vector2.down, config.groundCheckDistance, config.groundLayer);
    // проверка на то,есть ли препятствие впереди 
    public bool IsHittingWall() => Physics2D.Raycast(wallCheck.position, Vector2.right * enemy.FacingDirection, config.wallCheckDistance, config.wallLayer);

    public Transform GetChaseTarger()
    {
        Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, config.chaseRange, config.targetLayer);

        if (!hit)
            return null;
        return hit.transform;

    }

    public bool IsInMeleeRange(Transform target)
    {
        if(!target)
            return false;
        float distance = Vector2.Distance(target.position, attackPoint.position);
        return distance <= config.meleeRange;

    }
    private void OnDrawGizmosSelected()
    {
        //Gizmoz - откладочная графика Unity, видна только в Scene View
        //Ground Check
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(groundCheck.position, groundCheck.position + Vector3.down * config.groundCheckDistance);

        //Wall Check
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(wallCheck.position, wallCheck.position + Vector3.right * enemy.FacingDirection * config.wallCheckDistance);

        //Chase Check
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, config.chaseRange);

        //Melle Check
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(attackPoint.position, config.meleeRange);
    }
}
