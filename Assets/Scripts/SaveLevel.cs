using UnityEngine;
using System.IO;
using UnityEngine.UI;
using System.Text.RegularExpressions;

/// <summary>
/// Record all the objects on the table and convert all relevant data into a json file and save it with PersistentDataPath 
/// </summary>
public class SaveLevel : MonoBehaviour {

    [Header("Save Area")] 
    public Collider tableSaveCollider;
    
    [Header("Control Button")] 
    public Button saveButton;

    private string savePath => Application.persistentDataPath + "/saved_level.json";
    
    // ensure sfx and save level data as json when button is clicked
    private void Start()
    {
        saveButton.onClick.AddListener(() => {
            AudioManager.Instance.PlayClick();
            SaveLevelToJson();
        });
    }
    

    // Returns the cleaned prefab name, stripping "(Clone)" and "(1)", "(2)" suffixes.
    private static string GetCleanName(GameObject obj)
    {
        // Remove "(Clone)"
        string name = obj.name.Replace("(Clone)", "");

        // Remove "(1), (2)" suffixes
        name = Regex.Replace(name, @"\s\(\d+\)$", "");

        return name.Trim();
    }

    // convert all the objects on the table into json data
    // called when the player clicks on save button
    public void SaveLevelToJson() {

        LevelData newLevel = new() {
            lastSavedTimeStamp = System.DateTime.UtcNow.ToString("o"),
        };

        // Scan all objects inside the table collider, one time query
        Collider[] hits = Physics.OverlapBox(
            tableSaveCollider.bounds.center,
            tableSaveCollider.bounds.extents,
            tableSaveCollider.transform.rotation
        );

        foreach (Collider hit in hits) {
            GameObject obj = hit.gameObject;

            // only save object with the correct tag
            if (hit.gameObject.CompareTag("SavableObject"))
            {
                // data format from levelData
                newLevel.objects.Add(new ObjectData
                {
                    prefabName = GetCleanName(obj),
                    position = obj.transform.position,
                    rotation = obj.transform.eulerAngles,
                    scale = obj.transform.localScale
                });
            }
        }
        
        // use JsonUtility to properly parse leveldata object into Json and save it
        string json = JsonUtility.ToJson(newLevel, true);
        File.WriteAllText(savePath, json);
        Debug.Log($"Saved Level with {newLevel.objects.Count} objects in {savePath}");
    }
}