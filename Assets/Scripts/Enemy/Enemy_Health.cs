using UnityEngine;

public class Enemy_Health : Entity_Health
{
    //every time you try to use this variable you will get the component, as opposed to getting it once in Start or Awake
    private Enemy enemy => GetComponent<Enemy>();

    public override void TakeDamage(float damage, Transform damageDealer)
    {
        base.TakeDamage(damage, damageDealer);

        if (isDead)
            return;

        if (damageDealer.GetComponent<Player>() != null)
            enemy.TryEnterBattleState(damageDealer);

    }
}
