using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Allow user to spawn an object on the menu when they click spawn
/// The object on display will fit inside the displayBubble
/// The spawned object will initially be in spawnBubble
/// </summary>
public class ObjectSpawner : MonoBehaviour
{
    // all the prefabs to load for this spawner menu
    [Header("Folder Name in Resources")] 
    public string prefabFolder = "";  // path inside Resources
    private GameObject[] prefabs;

    [Header("Display and Spawn Containers")] 
    public GameObject displayBubble;
    public GameObject spawnBubble;
    public GameObject newParent; 

    [Header("Control Buttons")] 
    public Button nextButton;
    public Button prevButton;
    public Button spawnButton;

    // used to keep track of which prefab to display
    private int currentIndex = 0;
    private GameObject currentDisplay;

    void Start()
    {
        // Load all prefabs in the specified folder
        prefabs = Resources.LoadAll<GameObject>(prefabFolder);

        if (prefabs.Length == 0)
        {
            Debug.LogWarning("No prefabs found in Resources/" + prefabFolder);
            return;
        }

        // Add sfx and corresponding events for the buttons
        nextButton.onClick.AddListener(() => {
            AudioManager.Instance.PlayClick();
            Next();
        });

        prevButton.onClick.AddListener(() => {
            AudioManager.Instance.PlayClick();
            Previous();
        });

        spawnButton.onClick.AddListener(() => {
            AudioManager.Instance.PlayClick();
            Spawn();
        });

        // called once at the start to display the first object in list
        UpdateDisplay();
    }

    // switch to the next prefab in list for display
    public void Next()
    {
        if (prefabs.Length == 0) return;

        currentIndex = (currentIndex + 1) % prefabs.Length;
        UpdateDisplay();
    }

    // switch to the previous prefab in list for display
    public void Previous()
    {
        if (prefabs.Length == 0) return;

        currentIndex = (currentIndex - 1 + prefabs.Length) % prefabs.Length;
        UpdateDisplay();
    }
    
    // spawn the current object on display, setting its size, position, parent, tag and VR grab interaction feature
    public void Spawn()
    {
        if (prefabs.Length == 0) return;

        GameObject spawned = Instantiate(prefabs[currentIndex], spawnBubble.transform);
        spawned.tag = "SavableObject";
        spawned.transform.SetParent(newParent.transform);
        NormalizeAndCenter(spawned.transform, spawnBubble);
        AddGrabInteraction(spawned);
    }
    
    // used to add VR grab feature for the object
    private void AddGrabInteraction(GameObject obj)
    {
        // Add grab interactable
        var grab = obj.AddComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        
        // Create a child emptyObject as attach point so the object faces the user when grabbed
        GameObject attachPoint = new GameObject("AttachPoint");
        attachPoint.transform.SetParent(obj.transform, false); 
        attachPoint.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); 

        // Set attach transform
        grab.attachTransform = attachPoint.transform;
        
        // Add or edit rigidbody
        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb == null) rb = obj.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
    }
    
    // update the object on display by removing the current one and add the new one
    private void UpdateDisplay()
    {
        // Clear previous display
        if (currentDisplay != null)
            Destroy(currentDisplay);

        // Spawn the object as a child of the display bubble
        currentDisplay = Instantiate(prefabs[currentIndex], displayBubble.transform);

        // Resize and center it inside the bubble
        NormalizeAndCenter(currentDisplay.transform, displayBubble);
    }

    // resizes and centers an object so that it fits perfectly inside a parent object.
    private void NormalizeAndCenter(Transform obj, GameObject parentObject)
    {
        // Collect all Renderers (meshes, visuals) under the object
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return;

        // Start with the first renderer's bounding box
        Bounds totalBounds = renderers[0].bounds;
        // Expand the bounding box to include all child renderers
        foreach (Renderer r in renderers)
            totalBounds.Encapsulate(r.bounds);

        // Get the maximum size of the bubble
        Renderer bubbleRenderer = parentObject.GetComponent<Renderer>();
        if (bubbleRenderer == null) return;

        // Get the smallest side of the parent bubble so the object fits inside it
        float maxBubbleSize = Mathf.Min(
            bubbleRenderer.bounds.size.x,
            bubbleRenderer.bounds.size.y,
            bubbleRenderer.bounds.size.z
        );
        
        // Get the largest side of the object
        float largestObjectDimension = Mathf.Max(totalBounds.size.x, totalBounds.size.y, totalBounds.size.z);
        if (largestObjectDimension == 0) return; // no division by zero

        // Scale the object so its largest side is the same as the bubble's smallest side
        float scaleFactor = maxBubbleSize / largestObjectDimension;
        obj.localScale *= scaleFactor;

        // Recalculate bounds after scaling
        totalBounds = renderers[0].bounds;
        foreach (Renderer r in renderers)
            totalBounds.Encapsulate(r.bounds);

        // Find the object's center and the bubble's center
        Vector3 objectCenter = totalBounds.center;
        Vector3 bubbleCenter = bubbleRenderer.bounds.center;
        Vector3 worldOffset = bubbleCenter - objectCenter;

        // Move the object by the offset to center is properly inside the bubble
        obj.position += worldOffset;
    }
}
