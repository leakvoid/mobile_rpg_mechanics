using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMelee : BaseEnemy
{
    [SerializeField] float MovementSpeed = 1.2f;

    public override void MoveOrAttack()
    {
        // Move into melee range
        if (transform.position.x > Globals.MeleeAttackPosition)
        {
            transform.Translate(MovementSpeed * Time.deltaTime * -1f, 0, 0);
            return;
        }

        // Attack progression
        AttackProgression += Time.deltaTime;
        if (AttackProgression >= GetAttackInterval())
        {
            animator.SetTrigger("AttackTrigger");

            AttackProgression = 0f;
            currentTarget.TakeDamage(AttackDamage);
        }
    }
}
