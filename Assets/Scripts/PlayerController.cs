using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float attack1Damage;
    public float attack2Damage;

    public Animator animator;

    public EnemyController enemy;
    public Transform AttackVFXPosition;

    public void OnAttack1ButtonClicked()
    {
        animator.Play("Attack1");
    }
    public void OnAttack2ButtonClicked()
    {
        animator.Play("Attack2");
    }
    public void ReturnToIdle()
    {
        animator.Play("Idle");
    }
    public void DamageEnemy(float damage)
    {
        enemy.Hurt(damage);
    }
    public void SpawnVFX(GameObject VFX)
    {
        Instantiate(VFX, AttackVFXPosition.position, Quaternion.identity);
    }
    public IEnumerator HitStop()
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(0.1f);
        Time.timeScale = 1f;
    }
}
