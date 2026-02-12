using UnityEngine;

public class EnemyWeapon : MonoBehaviour
{
    public int damage;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            var player = other.GetComponent<PlayerCombat>();
            if(player != null)
            {
                player.TakeDamage(damage);
            }
        }
    }

}
