using System.Collections.Generic;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Data
{
    [System.Serializable]
    public class LevelObjectData
    {
        public string type;
        public Vector3 position;
        public Vector3 rotation;
        public Color color;
    }

    [System.Serializable]
    public class LevelDataJSON
    {
        public List<LevelObjectData> objects = new List<LevelObjectData>();
    }
}