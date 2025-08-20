using UnityEngine;

/// <summary>
/// Used to turn on gravity for objects on the table and off when they leave the area
/// Attach this script to a collider
/// </summary>
public class EnableGravityOnTable : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        
        if (rb != null)
        {
            rb.useGravity = true;
            rb.isKinematic = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;

        if (rb != null)
        {
            rb.useGravity = false;
            rb.isKinematic = true;
        }
    }
}