using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Data format for a single object
/// Used for saving/loading level state.
/// </summary>
[System.Serializable]
public class ObjectData {
    public string prefabName;
    public Vector3 position;
    public Vector3 rotation;
    public Vector3 scale;
}

/// <summary>
/// Stores all saved objects and metadata
/// </summary>
[System.Serializable]
public class LevelData {
    public string lastSavedTimeStamp;
    public List<ObjectData> objects = new();
}


