using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyArcher : BaseEnemy
{
    public override void MoveOrAttack()
    {
        AttackProgression += Time.deltaTime;
        
        if (AttackProgression >= GetAttackInterval())
        {
            animator.SetTrigger("AttackTrigger");

            ShootProjectile();
        }
    }
}
