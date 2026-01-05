using UnityEngine;
using UnityEngine.UI;

public class Mortar : MonoBehaviour
{
    public Transform firePoint;
    public GameObject bulletPrefab;
    private Transform playerTransform;

    public float fireRate = 4.5f; // Time interval between shots
    public float attackRange = 28f; // Maximum range for attacks
    public float delayBeforeFiring = 1.3f; // Delay before firing
    public float projArcHeight = 9f; // Height of proj arc

    public int baseDamage = 10; // Base damage dealt
    private int updatedDamageBoost = 0; // Tracks additional damage

    public bool IsBoosted { get; set; } = false; // Boost flag
    private float whenFire = 0f; // Time for the next shot

    public float maxHealth = 100f;
    public Slider healthManager;
    private float health;






    void Start()
    {
        health = maxHealth;
        if (healthManager != null)
        {
            healthManager.maxValue = maxHealth;
            healthManager.value = health;
        }

        // Find player object
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }




    void Update()
    {
        if (playerTransform == null) return;

        float distance = Vector3.Distance(transform.position, playerTransform.position);
        if (distance <= attackRange && Time.time > whenFire)
        {
            whenFire = Time.time + fireRate;
            Invoke(nameof(FireMortarProjectile), delayBeforeFiring); // Delayed fire

            if (health <= 0)
            {
                DestroyMortar();
            }
        }
    }





    void FireMortarProjectile()
    {
        if (playerTransform == null) return;

        GameObject proj = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Rigidbody rb = proj.GetComponent<Rigidbody>();

        // Calculate launch trajectory
        Vector3 target = playerTransform.position;
        Vector3 direction = target - firePoint.position;
        float distanceX = new Vector3(direction.x, 0, direction.z).magnitude;

        float timeToTarget = Mathf.Sqrt(2 * projArcHeight / Mathf.Abs(Physics.gravity.y)) +
                             Mathf.Sqrt(2 * (projArcHeight + direction.y) / Mathf.Abs(Physics.gravity.y));

        Vector3 velocityX = new Vector3(direction.x, 0, direction.z).normalized * (distanceX / timeToTarget);
        float velocityY = Mathf.Sqrt(2 * Mathf.Abs(Physics.gravity.y) * projArcHeight);
        Vector3 launchVelocity = velocityX;
        launchVelocity.y = velocityY;

        rb.velocity = launchVelocity;

        // Set projectile damage
        SetupProjectile(proj, baseDamage + updatedDamageBoost);
    }




    void SetupProjectile(GameObject proj, int damage)
    {
        // Add collider if missing
        if (proj.GetComponent<Collider>() == null)
        {
            proj.AddComponent<SphereCollider>().isTrigger = false;
        }

        // Set damage
        ProjectileHandler handler = proj.AddComponent<ProjectileHandler>();
        handler.SetDamage(damage);
    }




    public void ApplyDamageBoost(int amount)
    {
        updatedDamageBoost += amount; // Increase damage boost
    }




    public void TakeDamage(float damage)
    {
        health -= damage;
        if (healthManager != null)
        {
            healthManager.value = health;
        }
    }




    void DestroyMortar()
    {
        Score score = FindObjectOfType<Score>();
        if (score != null)
        {
            score.AddPoints(15); // Award points for destroying
        }
        Destroy(gameObject);
    }
}



public class ProjectileHandler : MonoBehaviour
{
    private int damage;
    private bool hasDealtDamage = false; // Prevent multiple damage applications

    public void SetDamage(int damageAmount)
    {
        damage = damageAmount;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasDealtDamage) return;

        TakeDmg playerHealth = collision.gameObject.GetComponent<TakeDmg>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
            hasDealtDamage = true;
        }

        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject); // Destroy on impact
        }
    }
}
