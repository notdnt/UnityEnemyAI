using Unity.VisualScripting;
using UnityEngine;
/*Этой строчкой создаётся файл EnemyConfig.asset, который появляется по пути:
ПКМ в Project ?
Create ?
Enemy ?
EnemyConfig
В этом файле настраивается скорость патрулирования врага, минимальная дистанция обнаружения обрыва и минимальная дистанция обнаружения препятствия
*/
[CreateAssetMenu(menuName = "Enemy/EnemyConfig")]

/*ScriptableObject - объект данных, который сохраняется как файл, внутри проекта Unity вне сцены*/
public class EnemyConfig : ScriptableObject
{
    [Header("General")]

    public float turnThreshhold = .2f;


    [Header("Patrol")]

    public float patrolSpeed = 5;

    public float groundCheckDistance = .7f;

    public float wallCheckDistance = .5f;

    public LayerMask groundLayer;

    public LayerMask wallLayer;

    [Header("Chase")]

    public float chaseSpeed = 7;

    public float chaseRange = 5;

    public LayerMask targetLayer;

    [Header("Attack")]

    public float meleeRange = 1.2f;

    public int meleeDamage = 2;

    public float meleeCooldown = 1;

    [Header("Damaged")]

    public float knockbackDuration = .2f;

    public float knockbackForce = 30;

}
