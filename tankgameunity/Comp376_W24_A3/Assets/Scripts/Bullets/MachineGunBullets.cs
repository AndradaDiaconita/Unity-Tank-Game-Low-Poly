using UnityEngine;

public class MachineGunBullets : MonoBehaviour
{
    public float dmg = 10f; // dmg dealt by the machine gun bullet
    private ParticleEffectController effectController;



    private void Start()
    {
        effectController = FindObjectOfType<ParticleEffectController>();
    }



    private void OnCollisionEnter(Collision collision)
    {

        if (effectController != null && collision.contacts.Length > 0)
        {
            effectController.TriggerHitEffect(collision.contacts[0].point);
        }

        // Destroy the bullet if it hits the ground
        if (collision.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }

        // Destroy the bullet if it hits the player
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }



        // Check if the collided object is a tower and apply dmg
        TowerBehavior tower = collision.gameObject.GetComponent<TowerBehavior>();
        if (tower != null)
        {
            tower.TakeDamage(dmg); // Apply dmg to the tower
            Destroy(gameObject); // Destroy the bullet
            return; 
        }

        // Check if the collided object is an enemy tank and apply dmg
        EnemyTank enemyTank = collision.gameObject.GetComponent<EnemyTank>();
        if (enemyTank != null)
        {
            enemyTank.TakeDamage(dmg); 
            Destroy(gameObject); 
            return; 
        }

        // Check if the collided object is a mortar and apply dmg
        Mortar mortar = collision.gameObject.GetComponent<Mortar>();
        if (mortar != null)
        {
            mortar.TakeDamage(dmg); 
            Destroy(gameObject); 
        }


    }
}
