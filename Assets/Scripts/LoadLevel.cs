using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine.UI;

/// <summary>
/// Allow user to load the level from PersistentDataPath, spawn all the objects in the correct place with VR grab features included.
/// Must include all the used resourcesFolders so all objects saved can spawn
/// </summary>
public class LoadLevel : MonoBehaviour
{
    [Header("Folders of prefabs to load")]
    public List<string> resourcesFolders = new List<string> {};

    [Header("Save file name inside Application.persistentDataPath")]
    public string fileName = "saved_levels.json";

    [Header("Parent for spawned objects")]
    public Transform parentForSpawned;
    
    [Header("Control Buttons")] 
    public Button loadButton;
    
    // dictionary used to find correct prefabs with name
    private Dictionary<string, GameObject> prefabByName;
    
    // build the dictionary right after the instance is loaded, then set up the listener for loading level and sfx
    void Awake()
    {
        BuildPrefabDictionary();
        loadButton.onClick.AddListener(() => {
            AudioManager.Instance.PlayClick();
            Debug.Log("load Level Button clicked");
            LoadLevelFromJson();
        });
    }

    // building the dictionary by going through all the folders specified in inspector
    // name as the key and prefab as the value, two debug.log for debugging purposes
    private void BuildPrefabDictionary()
    {
        prefabByName = new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);

        foreach (var folder in resourcesFolders)
        {
            if (string.IsNullOrWhiteSpace(folder)) continue;

            var loaded = Resources.LoadAll<GameObject>(folder);
            foreach (var p in loaded)
            {
                if (!p) continue;
                prefabByName.TryAdd(p.name, p);
            }

            Debug.Log($"[RuntimeLevelLoader] Loaded {loaded.Length} prefabs from Resources/{folder}");
        }

        Debug.Log($"[RuntimeLevelLoader] Dictionary contains {prefabByName.Count} prefabs total.");
    }

    // spawn all the objects from the json file onto the table after loading 
    private void LoadLevelFromJson()
    {
        // check for last saved file and warn if there is none
        var path = Path.Combine(Application.persistentDataPath, fileName);
        if (!File.Exists(path))
        {
            Debug.LogWarning($"[RuntimeLevelLoader] Save file not found: {path}");
            return;
        }
        
        // check for empty JSON
        string json = File.ReadAllText(path);
        var data = JsonUtility.FromJson<LevelData>(json);
        if (data?.objects == null)
        {
            Debug.LogWarning("[RuntimeLevelLoader] Malformed or empty JSON.");
            return;
        }

        // two variables used for debugging purposes
        int spawned = 0, missing = 0;

        foreach (var o in data.objects)
        {
            // skip the prefab that can't be located
            if (o == null || string.IsNullOrWhiteSpace(o.prefabName)) { missing++; continue; }
            if (!prefabByName.TryGetValue(o.prefabName, out var prefab) || prefab == null)
            {
                Debug.LogWarning($"[RuntimeLevelLoader] Prefab not found in dictionary: '{o.prefabName}'");
                missing++;
                continue;
            }

            // record the position, rotation and scale data 
            Vector3 pos = new Vector3(o.position.x, o.position.y, o.position.z);
            Vector3 eul = new Vector3(o.rotation.x, o.rotation.y, o.rotation.z);
            Vector3 scl = new Vector3(o.scale.x, o.scale.y, o.scale.z);
            
            // instantiate the prefab and put them in the right place with grab feature added for VR
            var go = Instantiate(prefab, pos, Quaternion.Euler(eul), parentForSpawned ? parentForSpawned : null);
            go.transform.localScale = scl;
            go.tag = "SavableObject";
            AddGrabInteraction(go);
            spawned++;
        }

        // debug the loading process
        Debug.Log($"[RuntimeLevelLoader] Loaded level. Spawned {spawned}, missing {missing}. From: {path}");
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
}
