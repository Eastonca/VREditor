using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Teleport player to the spawn point on the table and resize them to allow them to locomote in the level
/// </summary>
public class LocomoteLevel : MonoBehaviour
{
    [Header("Must be assigned")]
    public GameObject xrOrigin;       // The XR Origin or player body
    public Transform platform;       // Platform to spawn on
    public GameObject exitLevelUI;
    public Button locomoteButton;
    
    void Start()
    {
        if (xrOrigin == null || platform == null)
        {
            Debug.LogError("Missing XR Origin prefab or platform reference.");
            return;
        }
        
        // add sfx and proper function to the click event
        locomoteButton.onClick.AddListener(() => {
            AudioManager.Instance.PlayClick();
            PlaceAndScaleXROrigin();
        });
    }

    // make player small, move them to the table platform and display the exit UI
    // called when player clicks on the locomote button
    public void PlaceAndScaleXROrigin()
    {
        xrOrigin.transform.position = platform.position;
        
        xrOrigin.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
        CharacterController cc = xrOrigin.GetComponent<CharacterController>();
        cc.stepOffset = 0.2f;
        exitLevelUI.SetActive(true);
    }
}
