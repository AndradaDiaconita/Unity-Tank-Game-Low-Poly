using System.Collections;
using UnityEngine;

public class Shake : MonoBehaviour
{
    private Coroutine shakeEvent; // Reference to the current shake coroutine
    private Vector3 offset = Vector3.zero; // Offset applied for shaking



    // Starts the shake coroutine with specified duration and strength
    public void StartShake(float length, float strength)
    {
        if (shakeEvent != null)
        {
            StopCoroutine(shakeEvent); 
        }
        shakeEvent = StartCoroutine(Shake1(length, strength));
    }

    // Coroutine to apply shaking effect
    public IEnumerator Shake1(float length, float strength)
    {
        float timePassed = 0.0f;

        while (timePassed < length)
        {
            // Generate random shake offsets
            float x = Random.Range(-1f, 1f) * strength;
            float y = Random.Range(-1f, 1f) * strength;

            offset = new Vector3(x, y, 0); // Apply offset
            timePassed += Time.deltaTime;

            yield return null; 
        }

        offset = Vector3.zero; // Reset shake offset
    }

    // Retrieve the current shake offset
    public Vector3 GetShakeOffset()
    {
        return offset;
    }

    // Stops any ongoing shake
    public void StopShake()
    {
        if (shakeEvent != null)
        {
            StopCoroutine(shakeEvent);
            offset = Vector3.zero; // Reset shake offset
        }
    }
}
