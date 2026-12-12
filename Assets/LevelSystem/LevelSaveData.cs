
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LevelSaveData
{
    public string levelName;

    public List<PlacedObjectData> objects =
        new List<PlacedObjectData>();
}
[Serializable]
public class PlacedObjectData
{
    public string prefabPath;

    public Vector3 position;
    public Vector3 rotation;

    public int width;
    public int depth;
}
