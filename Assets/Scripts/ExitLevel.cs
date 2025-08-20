using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Teleports player back to the spawn point as a bigger size 
/// </summary>
public class ExitLevel : MonoBehaviour
{
    [Header("Must be assigned")]
    public GameObject xrOrigin;       // The XR Origin prefab, player body
    public Transform platform;       // Platform to spawn on
    public GameObject exitUI;
    public Button exitButton;
    
    void Start()
    {
        if (xrOrigin == null || platform == null)
        {
            Debug.LogError("Missing XR Origin prefab or platform reference.");
            return;
        }
        
        // add listener to ensure sfx playing and exiting the level when clicked
        exitButton.onClick.AddListener(() => {
            AudioManager.Instance.PlayClick();
            PlaceAndScaleXROrigin();
        });
    }

    // place the player body back to the spawn by scaling their body up
    public void PlaceAndScaleXROrigin()
    {
        xrOrigin.transform.position = platform.position;
        
        xrOrigin.transform.localScale = new Vector3(.7f, .7f, .7f);
        CharacterController cc = xrOrigin.GetComponent<CharacterController>();
        cc.stepOffset = 0.3f;
        
        // disable exitUI because it is no longer needed
        exitUI.SetActive(false);
    }
}
