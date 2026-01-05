using UnityEngine;

public class ParticleEffectController : MonoBehaviour
{
    public GameObject hitEffectPrefab; // Assign a particle effect prefab in the Inspector


    

    // Method to trigger the hit effect at a specific position
    public void TriggerHitEffect(Vector3 position)
    {
        if (hitEffectPrefab != null)
        {
            // Instantiate the hit effect at the specified position
            GameObject effectInstance = Instantiate(hitEffectPrefab, position, Quaternion.identity);

            // Optionally, destroy the effect after a certain duration
            Destroy(effectInstance, 2f); // Adjust the time as needed
        }
    }
}
