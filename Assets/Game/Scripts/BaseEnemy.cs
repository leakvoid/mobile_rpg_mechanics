using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseEnemy : Character
{
    protected bool attackMode = false;

    override protected void Start()
    {
        base.Start();

        currentTarget = Player.Instance;
    }

    public bool MoveToCombat()
    {
        if (transform.position.x > Globals.TargetEnemyPosition)
        {
            transform.Translate(Globals.WorldTravelSpeed * Time.deltaTime * -1f, 0, 0);
            return false;
        }

        return true;
    }

    protected override void HandleDeath()
    {
        Player.Instance.CurrencyValue++;

        Renderer[] allRenderers = GetComponentsInChildren<Renderer>(true);
        foreach (Renderer r in allRenderers)
        {
            r.enabled = false;
        }
        foreach (var canvas in GetComponentsInChildren<Canvas>(true))
        {
            canvas.enabled = false;
        }

        Destroy(gameObject, 2f);
        /*SpriteRenderer[] allSprites = GetComponentsInChildren<SpriteRenderer>(true);
        foreach (SpriteRenderer sprite in allSprites)
        {
            sprite.enabled = false;
        }*/
        //gameObject.SetActive(false);
    }

    abstract public void MoveOrAttack();
}