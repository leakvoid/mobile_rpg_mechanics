using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Player : Character
{
    private int _currencyValue = 0;
    public int CurrencyValue
    {
        get => _currencyValue;
        set
        {
            _currencyValue = value;
            CurrencyText.text = " Gold: " + _currencyValue.ToString();
        }
    }
    [SerializeField] TextMeshProUGUI CurrencyText;

    public static Player Instance;
    void Awake()
    {
        Instance = this;
    }

    public void StartCombat()
    {
        currentTarget = GameController.Instance.enemies[0];

        animator.SetTrigger("TalkTrigger");
    }

    public void ProgressAttack()
    {
        if (currentTarget == null || currentTarget.isDead)
        {
            TargetNewEnemy();
        }

        AttackProgression += Time.deltaTime;
        if (AttackProgression >= GetAttackInterval())
        {
            animator.SetTrigger("AttackTrigger");

            ShootProjectile();
        }
    }

    void TargetNewEnemy()
    {
        foreach (var enemy in GameController.Instance.enemies)
        {
            if (!enemy.isDead)
            {
                currentTarget = enemy;
                return;
            }
        }

        GameController.Instance.WaveCleared();
    }

    protected override void HandleDeath()
    {
        gameObject.SetActive(false);
        GameController.Instance.GameOver();
    }
}
