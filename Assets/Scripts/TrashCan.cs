using UnityEngine;

/// <summary>
/// Allows savableObject tagged objects to be trashed when touching the trash can
/// </summary>
public class TrashCan : MonoBehaviour
{
    public string destroyTag = "SavableObject";

    // play sfx and destroy the object
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(destroyTag))
        {
            AudioManager.Instance.PlayDelete();
            Destroy(other.gameObject);
            return;
        }
        
    }
}