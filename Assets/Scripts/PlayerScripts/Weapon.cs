using UnityEngine;

public class Weapon : MonoBehaviour
{
    public int damage;

    BoxCollider weaponTrigger;

    private void Start()
    {
        weaponTrigger = GetComponent<BoxCollider>();   
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            var enemyAi = other.GetComponent<EnemyAI>();
            if(enemyAi != null)
            {
                enemyAi.TakeDamage(damage);
            }
        }
    }
    public void EnableWeapon()
    {
        weaponTrigger.enabled = true;
    }
    public void DisableWeapon()
    {
        weaponTrigger.enabled = false;
    }
}
