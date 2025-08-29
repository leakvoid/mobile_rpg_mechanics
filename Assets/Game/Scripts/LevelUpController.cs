using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelUpController : MonoBehaviour
{
    public void PickAttackDamage()
    {
        Player.Instance.CurrencyValue -= 3;
        Player.Instance.AttackDamage += 5;

        GameController.Instance.StartTravelMode();
        gameObject.SetActive(false);
    }

    public void PickAttackSpeed()
    {
        Player.Instance.CurrencyValue -= 2;
        Player.Instance.AttackSpeed += 20;

        GameController.Instance.StartTravelMode();
        gameObject.SetActive(false);
    }

    public void PickBonusHealth()
    {
        Player.Instance.CurrencyValue -= 1;
        Player.Instance.MaxHealth += 200;
        Player.Instance.CurrentHealth += 200;

        GameController.Instance.StartTravelMode();
        gameObject.SetActive(false);
    }
}
